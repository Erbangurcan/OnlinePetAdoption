using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;

namespace OnlinePetAdoption.Tests;

// K-09: two applicants apply for the same animal, staff approve one of them
// and the app restarts with the same data. Each receipt must show only that
// applicant's own events, in order and without duplicates (SR-11, SR-12, T6).
public sealed class ApplicationHistoryIsolationTests : IAsyncLifetime
{
    private const string StaffId = "staff-k09";
    private const string AccessCode = "k09-access-code";
    private const string ApplicantA = "k09-applicant-a";
    private const string ApplicantB = "k09-applicant-b";
    private const int AnimalId = 1;

    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("pet-adoption-k09-");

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
    public async Task TwoApplicantsForOneAnimal_AfterApprovalAndRestart_EachReceiptShowsOnlyItsOwnOrderedEvents()
    {
        var receiptA = await SubmitAsync(ApplicantA);
        var receiptB = await SubmitAsync(ApplicantB);
        Assert.NotEqual(receiptA, receiptB);

        using var signIn = await SignInAsync();
        Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);

        using var approval = await DecideAsync("Approve", IdFrom(receiptA));
        Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);

        // Restart with the same storage. The new client has no staff cookie,
        // so the receipts are read as an applicant would read them.
        await StopAsync();
        await StartAsync();

        var pageA = await client.GetStringAsync(receiptA);
        var pageB = await client.GetStringAsync(receiptB);

        Assert.Equal(["Submitted", "Approved"], HistoryStatuses(pageA));
        Assert.Equal(["Submitted", "Closed"], HistoryStatuses(pageB));

        AssertStrictlyOrdered(HistoryTimestamps(pageA));
        AssertStrictlyOrdered(HistoryTimestamps(pageB));

        // Neither receipt leaks the other case, any applicant ID or the reviewer.
        Assert.DoesNotContain("Closed", pageA);
        Assert.DoesNotContain("Approved", pageB);
        Assert.DoesNotContain(IdFrom(receiptB), pageA);
        Assert.DoesNotContain(IdFrom(receiptA), pageB);

        foreach (var page in new[] { pageA, pageB })
        {
            Assert.DoesNotContain(ApplicantA, page);
            Assert.DoesNotContain(ApplicantB, page);
            Assert.DoesNotContain(StaffId, page);
        }

        // A second restart must not duplicate or reorder anything.
        await StopAsync();
        await StartAsync();

        Assert.Equal(pageA, await client.GetStringAsync(receiptA));
        Assert.Equal(pageB, await client.GetStringAsync(receiptB));
        Assert.Equal(2, ApplicationCount());
    }

    private static void AssertStrictlyOrdered(DateTimeOffset[] timestamps)
    {
        Assert.Equal(2, timestamps.Length);
        Assert.True(
            timestamps[0] < timestamps[1],
            $"Expected {timestamps[0]:O} to be before {timestamps[1]:O}.");
    }

    private static string[] HistoryStatuses(string html) =>
        Regex.Matches(html, """<time datetime="[^"]+">[^<]+</time>\s*(\w+)""")
            .Select(match => match.Groups[1].Value)
            .ToArray();

    private static DateTimeOffset[] HistoryTimestamps(string html) =>
        Regex.Matches(html, """<time datetime="([^"]+)">""")
            .Select(match => DateTimeOffset.Parse(match.Groups[1].Value))
            .ToArray();

    private int ApplicationCount()
    {
        using var file = File.OpenRead(StoragePath);
        using var document = JsonDocument.Parse(file);
        return document.RootElement.GetArrayLength();
    }

    private static string IdFrom(Uri receiptPath) =>
        receiptPath.OriginalString.Split('/')[^1];

    private async Task<Uri> SubmitAsync(string applicantId)
    {
        using var response = await PostFormAsync(
            $"/animals/{AnimalId}/apply",
            $"/animals/{AnimalId}/apply",
            new() { ["ApplicantId"] = applicantId });

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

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
