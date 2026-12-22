using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;

namespace OnlinePetAdoption.Tests;

// K-15: NFR-03 says every saved application and decision stays unchanged after
// ten controlled restarts. One isolated store holds every supported outcome:
// Submitted, Approved, Rejected and Closed by placement. The application is
// stopped and started ten times on that store, and after each start the file,
// the receipts and the staff page must match what was saved before the first
// restart.
public sealed class ApplicationReliabilityTests : IAsyncLifetime
{
    private const int Restarts = 10;
    private const string StaffId = "staff-k15";
    private const string AccessCode = "k15-access-code";
    private const int Milo = 1;
    private const int Hazel = 3;
    private const string ClosedReason = "Closed because this animal was adopted.";

    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("pet-adoption-k15-");

    private WebApplication? app;
    private HttpClient client = null!;

    private string StoragePath =>
        Path.Combine(dataDirectory.FullName, "applications.json");

    public Task InitializeAsync() => StartAsync();

    public async Task DisposeAsync()
    {
        await StopAsync();
        dataDirectory.Delete(recursive: true);
    }

    [Fact]
    public async Task SavedApplicationsAndDecisions_AfterTenRestarts_StayUnchanged()
    {
        var approved = await SubmitAsync(Milo, "k15-applicant-approved");
        var closed = await SubmitAsync(Milo, "k15-applicant-closed");
        var rejected = await SubmitAsync(Hazel, "k15-applicant-rejected");
        var submitted = await SubmitAsync(Hazel, "k15-applicant-submitted");

        using (var signIn = await SignInAsync())
        {
            Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);
        }

        using (var approval = await DecideAsync("Approve", IdFrom(approved)))
        {
            Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);
        }

        using (var rejection = await DecideAsync("Reject", IdFrom(rejected)))
        {
            Assert.Equal(HttpStatusCode.Redirect, rejection.StatusCode);
        }

        // The baseline must hold every outcome before it is worth comparing.
        var saved = ReadStore();
        Assert.Equal(4, saved.Count);
        AssertRecord(saved[IdFrom(approved)], "Approved", ["Submitted", "Approved"], StaffId, null);
        AssertRecord(saved[IdFrom(closed)], "Closed", ["Submitted", "Closed"], StaffId, ClosedReason);
        AssertRecord(saved[IdFrom(rejected)], "Rejected", ["Submitted", "Rejected"], StaffId, null);
        AssertRecord(saved[IdFrom(submitted)], "Submitted", ["Submitted"], null, null);

        var receipts = new[] { approved, closed, rejected, submitted };
        var savedFile = await File.ReadAllBytesAsync(StoragePath);
        var savedReceipts = await ReadReceiptsAsync(receipts);
        var savedStaffPage = await ReadStaffPageAsync();

        for (var restart = 1; restart <= Restarts; restart++)
        {
            await StopAsync();
            await StartAsync();

            // The store is not rewritten or reordered by a start.
            var file = await File.ReadAllBytesAsync(StoragePath);
            Assert.True(
                savedFile.SequenceEqual(file),
                $"The stored file changed after restart {restart}.");

            Assert.Equal(savedReceipts, await ReadReceiptsAsync(receipts));

            // A new client has no staff cookie, so sign in again each time.
            using (var signIn = await SignInAsync())
            {
                Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);
            }

            Assert.Equal(savedStaffPage, await ReadStaffPageAsync());
        }

        // The placement still blocks Milo after the last restart.
        var countBefore = ReadStore().Count;
        using (var lateSubmission = await PostApplicationAsync(Milo, "k15-applicant-late"))
        {
            Assert.Equal(HttpStatusCode.Conflict, lateSubmission.StatusCode);
        }

        Assert.Equal(countBefore, ReadStore().Count);
    }

    private static void AssertRecord(
        JsonElement record,
        string status,
        string[] history,
        string? reviewerId,
        string? reason)
    {
        Assert.Equal(status, StatusName(record.GetProperty("Status")));

        var entries = record.GetProperty("History").EnumerateArray().ToArray();
        Assert.Equal(history, entries.Select(entry => StatusName(entry.GetProperty("Status"))));

        var times = entries.Select(entry => entry.GetProperty("Timestamp").GetDateTimeOffset()).ToArray();
        Assert.Equal(times.Order(), times);

        var last = entries[^1];
        Assert.Equal(reviewerId, OptionalString(last, "ReviewerId"));
        Assert.Equal(reason, OptionalString(last, "Reason"));
    }

    // Statuses are stored as numbers: Submitted, Approved, Rejected, Closed.
    private static string StatusName(JsonElement value) =>
        new[] { "Submitted", "Approved", "Rejected", "Closed" }[value.GetInt32()];

    private static string? OptionalString(JsonElement entry, string name) =>
        entry.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.String
            ? value.GetString()
            : null;

    private Dictionary<string, JsonElement> ReadStore()
    {
        using var file = File.OpenRead(StoragePath);
        using var document = JsonDocument.Parse(file);
        return document.RootElement.EnumerateArray().ToDictionary(
            record => record.GetProperty("Id").GetString()!,
            record => record.Clone());
    }

    private async Task<string[]> ReadReceiptsAsync(Uri[] receipts)
    {
        var pages = new string[receipts.Length];

        for (var index = 0; index < receipts.Length; index++)
        {
            pages[index] = await client.GetStringAsync(receipts[index]);
        }

        return pages;
    }

    // The staff page carries a new antiforgery token on every request.
    private async Task<string> ReadStaffPageAsync() =>
        Regex.Replace(
            await client.GetStringAsync("/staff"),
            """(name="__RequestVerificationToken"[^>]*value=")[^"]+""",
            "$1");

    private static string IdFrom(Uri receiptPath) =>
        receiptPath.OriginalString.Split('/')[^1];

    private async Task<Uri> SubmitAsync(int animalId, string applicantId)
    {
        using var response = await PostApplicationAsync(animalId, applicantId);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

    private Task<HttpResponseMessage> PostApplicationAsync(int animalId, string applicantId) =>
        PostFormAsync(
            "/animals/1/apply",
            $"/animals/{animalId}/apply",
            new() { ["ApplicantId"] = applicantId });

    private Task<HttpResponseMessage> SignInAsync() =>
        PostFormAsync("/staff/signin", "/staff/signin", new()
        {
            ["StaffId"] = StaffId,
            ["AccessCode"] = AccessCode
        });

    private Task<HttpResponseMessage> DecideAsync(string decision, string id) =>
        PostFormAsync("/staff", $"/staff?handler={decision}&id={id}", []);

    private async Task<HttpResponseMessage> PostFormAsync(
        string formPath, string path, Dictionary<string, string> fields)
    {
        var form = await client.GetStringAsync(formPath);
        var token = Regex.Match(form,
            """<input(?=[^>]*\bname="__RequestVerificationToken")(?=[^>]*\bvalue="([^"]+)")[^>]*>""");
        Assert.True(token.Success, "The form should include an antiforgery token.");

        fields["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value);
        using var data = new FormUrlEncodedContent(fields);

        return await client.PostAsync(path, data);
    }

    private async Task StartAsync()
    {
        app = Program.BuildApplication([
            "--urls", "http://127.0.0.1:0",
            "--Adoptions:StoragePath", StoragePath,
            $"--Staff:Accounts:{StaffId}", AccessCode,
            "--Logging:LogLevel:Default", "Warning"
        ]);

        await app.StartAsync();

        client = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false
        })
        {
            BaseAddress = new Uri(app.Urls.Single())
        };
    }

    private async Task StopAsync()
    {
        client?.Dispose();

        if (app is not null)
        {
            await app.StopAsync();
            await app.DisposeAsync();
            app = null;
        }
    }
}
