using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

public sealed class AdoptionWebFlowTests : IAsyncLifetime
{
    private const string StaffId = "staff001";
    private const string AccessCode = "test-access-code";
    private const string BlankCodeStaffId = "staff002";
    private const string ApplicantId = "applicant-web-test";
    private const string CompetingApplicantId = "applicant-web-competing";

    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("pet-adoption-test-");

    [Fact]
    public async Task Receipt_ForUnknownApplication_ReturnsNotFoundWithoutChangingData()
    {
        await SubmitAndGetReceiptPathAsync();
        var before = await File.ReadAllTextAsync(StoragePath);

        using var response = await client.GetAsync(
            $"/applications/{Guid.Empty}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(ApplicantId, body);
        Assert.DoesNotContain("Application history", body);

        var after = await File.ReadAllTextAsync(StoragePath);
        Assert.Equal(before, after);
    }

    private WebApplication? app;
    private HttpClient client = null!;

    private string StoragePath =>
        Path.Combine(dataDirectory.FullName, "applications.json");

    public Task InitializeAsync() => StartAsync();

    public async Task DisposeAsync()
    {
        await StopAsync();

        File.Delete(StoragePath);
        File.Delete(Path.Combine(dataDirectory.FullName, DataFormat.MarkerFileName));

        var keys = new DirectoryInfo(
            Path.Combine(dataDirectory.FullName, "DataProtection-Keys"));

        if (keys.Exists)
        {
            foreach (var key in keys.EnumerateFiles())
            {
                key.Delete();
            }

            keys.Delete();
        }

        dataDirectory.Delete();
    }

    [Fact]
    public async Task Catalog_ListsAnimalsAndLinksOnlyAvailableAnimalsToApplicationForms()
    {
        var catalog = await client.GetStringAsync("/");

        Assert.Contains("Milo", catalog);
        Assert.Contains("Luna", catalog);
        Assert.Contains("/animals/1/apply", catalog);
        Assert.DoesNotContain("/animals/2/apply", catalog);
    }

    [Fact]
    public async Task SubmitAvailableApplication_CanReadSubmittedReceiptAfterRestart()
    {
        using var response = await SubmitAsync(animalId: 1);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        var receiptPath =
            Assert.IsType<Uri>(response.Headers.Location);

        await StopAsync();
        await StartAsync();

        var receipt = await client.GetStringAsync(receiptPath);

        Assert.Contains("Milo", receipt);
        Assert.Contains("Submitted", receipt);
    }

    [Fact]
    public async Task ApplicationHistory_ShowsOneDatedSubmissionAfterRestart()
    {
        using var response = await SubmitAsync(animalId: 1);

        var path = Assert.IsType<Uri>(response.Headers.Location);
        var before = await client.GetStringAsync(path);

        await StopAsync();
        await StartAsync();

        var after = await client.GetStringAsync(path);

        Assert.Contains("Application history", after);

        var entry = Assert.Single(Regex.Matches(after,
            """<time datetime="([^"]+)">[^<]+</time>\s*Submitted""")
            .Cast<Match>());

        Assert.True(
            DateTimeOffset.TryParse(entry.Groups[1].Value, out _));

        Assert.Contains(entry.Value, before);
        Assert.DoesNotContain(ApplicantId, after);
    }

    [Fact]
    public async Task ApplicationHistory_DisplaysEventsInChronologicalOrderAfterRestart()
    {
        await StopAsync();

        var first = new DateTimeOffset(
            2026, 12, 17, 9, 0, 0, TimeSpan.Zero);

        var second = first.AddHours(1);
        var third = first.AddHours(2);

        // Synthetic entries deliberately stored out of order.
        var application = new AdoptionApplication(
            1,
            "applicant-history-test",
            ApplicationStatus.Submitted)
        {
            History =
            [
                new ApplicationHistoryEntry(
                    ApplicationStatus.Submitted, third),

                new ApplicationHistoryEntry(
                    ApplicationStatus.Submitted, first),

                new ApplicationHistoryEntry(
                    ApplicationStatus.Submitted, second)
            ]
        };

        await File.WriteAllTextAsync(
            StoragePath,
            JsonSerializer.Serialize(new[] { application }));

        await StartAsync();

        var receipt = await client.GetStringAsync(
            $"/applications/{application.Id}");

        Assert.Contains("Application history", receipt);

        var timestamps = Regex.Matches(
            receipt,
            """<time datetime="([^"]+)">""")
            .Cast<Match>()
            .Select(match =>
                DateTimeOffset.Parse(match.Groups[1].Value))
            .ToArray();

        Assert.Equal(3, timestamps.Length);
        Assert.Equal(first, timestamps[0]);
        Assert.Equal(second, timestamps[1]);
        Assert.Equal(third, timestamps[2]);

        Assert.DoesNotContain(
            "applicant-history-test", receipt);
    }

    [Fact]
    public async Task SubmitUnavailableApplication_RejectsWithoutSaving()
    {
        using var response = await SubmitAsync(animalId: 2);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.False(File.Exists(StoragePath));
    }

    [Theory]
    [InlineData("Approve")]
    [InlineData("Reject")]
    public async Task Decision_ByApplicant_IsRefusedWithoutDisclosingTheCase(string decision)
    {
        var receiptPath = await SubmitAndGetReceiptPathAsync();

        using var existing = await DecideAsync(decision, IdFrom(receiptPath), formPath: "/animals/1/apply");
        using var unknown = await DecideAsync(decision, Guid.NewGuid().ToString(), formPath: "/animals/1/apply");
        using var list = await client.GetAsync("/staff");

        foreach (var response in new[] { existing, unknown, list })
        {
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Equal("/staff/signin", response.Headers.Location!.AbsolutePath, ignoreCase: true);
        }

        var receipt = await client.GetStringAsync(receiptPath);
        Assert.Contains("Submitted", receipt);
        Assert.DoesNotContain("Approved", receipt);
        Assert.DoesNotContain("Rejected", receipt);
    }

    [Fact]
    public async Task Approve_AfterRejection_ReturnsConflictAndStaysRejectedAfterRestart()
    {
        var receiptPath = await SubmitAndGetReceiptPathAsync();
        using var signIn = await SignInAsync(StaffId, AccessCode);
        Assert.Equal(HttpStatusCode.Redirect, signIn.StatusCode);

        using var rejection = await DecideAsync("Reject", IdFrom(receiptPath));
        using var approval = await DecideAsync("Approve", IdFrom(receiptPath));

        Assert.Equal(HttpStatusCode.Redirect, rejection.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, approval.StatusCode);

        await StopAsync();
        await StartAsync();

        Assert.Contains("Rejected", await client.GetStringAsync(receiptPath));
    }

    [Fact]
    public async Task Approve_ByStaff_ShowsApprovedOnTheReceipt()
    {
        var receiptPath = await SubmitAndGetReceiptPathAsync();
        using var signIn = await SignInAsync(StaffId, AccessCode);

        using var approval = await DecideAsync("Approve", IdFrom(receiptPath));
        using var unknown = await DecideAsync("Approve", Guid.NewGuid().ToString());

        Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Contains("Approved", await client.GetStringAsync(receiptPath));
    }

    [Fact]
    public async Task DecisionHistory_AfterRestart_NamesTheReviewerOnlyToStaff()
    {
        var receiptPath = await SubmitAndGetReceiptPathAsync();
        using var signIn = await SignInAsync(StaffId, AccessCode);
        using var approval = await DecideAsync("Approve", IdFrom(receiptPath));

        await StopAsync();
        await StartAsync();

        var receipt = await client.GetStringAsync(receiptPath);
        Assert.Equal(["Submitted", "Approved"], HistoryStatuses(receipt));
        Assert.DoesNotContain(StaffId, receipt);

        using var secondSignIn = await SignInAsync(StaffId, AccessCode);
        var staffPage = await client.GetStringAsync("/staff");
        Assert.Equal(["Submitted", "Approved"], HistoryStatuses(staffPage));
        Assert.Contains($"Approved by {StaffId}", staffPage);
    }

    [Fact]
    public async Task Catalog_AfterPlacement_ShowsAdoptedAndRefusesNewApplicationsAfterRestart()
    {
        var receiptPath = await SubmitAndGetReceiptPathAsync();
        using var signIn = await SignInAsync(StaffId, AccessCode);
        using var approval = await DecideAsync("Approve", IdFrom(receiptPath));
        Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);

        await StopAsync();
        await StartAsync();

        var catalog = await client.GetStringAsync("/");
        Assert.DoesNotContain("/animals/1/apply", catalog);
        Assert.Contains("Adopted", catalog);

        var countBefore = ApplicationCount();
        using var submission = await SubmitAsync(animalId: 1);
        Assert.Equal(HttpStatusCode.Conflict, submission.StatusCode);
        Assert.Equal(countBefore, ApplicationCount());
    }

    [Fact]
    public async Task Receipt_ForApplicationClosedByPlacement_ShowsReasonAsClosed()
    {
        var approvedPath = await SubmitAndGetReceiptPathAsync();
        var closedPath = await SubmitAndGetReceiptPathAsync(CompetingApplicantId);
        using var signIn = await SignInAsync(StaffId, AccessCode);
        using var approval = await DecideAsync("Approve", IdFrom(approvedPath));
        Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);

        var receipt = await client.GetStringAsync(closedPath);

        Assert.Contains("Closed because this animal was adopted.", receipt);
        Assert.Matches("""class="status status-closed">\s*Closed""", receipt);
        Assert.DoesNotContain(StaffId, receipt);
    }

    [Fact]
    public async Task StaffPage_ForApplicationClosedByPlacement_ShowsReasonAsClosed()
    {
        var approvedPath = await SubmitAndGetReceiptPathAsync();
        await SubmitAndGetReceiptPathAsync(CompetingApplicantId);
        using var signIn = await SignInAsync(StaffId, AccessCode);
        using var approval = await DecideAsync("Approve", IdFrom(approvedPath));
        Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);

        var staffPage = await client.GetStringAsync("/staff");

        Assert.Contains("""class="status status-closed">Closed</span>""", staffPage);
        Assert.Contains($"Closed by {StaffId}: Closed because this animal was adopted.", staffPage);
        Assert.Contains("""class="status status-available">Approved</span>""", staffPage);
    }

    // K-07 CR-01 acceptance criterion T7.
    [Fact]
    public async Task SubmitDuplicateApplication_IsRefusedWithMessageAndStaysRefusedAfterRestart()
    {
        await SubmitAndGetReceiptPathAsync();
        var countBefore = ApplicationCount();

        using var duplicate = await SubmitAsync(animalId: 1);

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Contains(
            "You already have an active application for Milo.",
            await duplicate.Content.ReadAsStringAsync());
        Assert.Equal(countBefore, ApplicationCount());

        await StopAsync();
        await StartAsync();

        using var afterRestart = await SubmitAsync(animalId: 1);

        Assert.Equal(HttpStatusCode.Conflict, afterRestart.StatusCode);
        Assert.Equal(countBefore, ApplicationCount());
    }

    // K-07 CR-04: the stored ID also matches in another letter case after a restart.
    [Fact]
    public async Task SubmitDuplicateApplication_WithDifferentLetterCase_IsRefusedAfterRestart()
    {
        await SubmitAndGetReceiptPathAsync();
        var countBefore = ApplicationCount();

        await StopAsync();
        await StartAsync();

        using var duplicate = await SubmitAsync(animalId: 1, ApplicantId.ToUpperInvariant());

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Contains(
            "You already have an active application for Milo.",
            await duplicate.Content.ReadAsStringAsync());
        Assert.Equal(countBefore, ApplicationCount());
    }

    private int ApplicationCount()
    {
        using var file = File.OpenRead(StoragePath);
        using var document = JsonDocument.Parse(file);
        return document.RootElement.GetArrayLength();
    }

    private static string[] HistoryStatuses(string html) =>
        Regex.Matches(html, """<time datetime="[^"]+">[^<]+</time>\s*(\w+)""")
            .Select(match => match.Groups[1].Value)
            .ToArray();

    [Theory]
    [InlineData(StaffId, "wrong-code")]
    [InlineData("applicant-001", AccessCode)]
    [InlineData(BlankCodeStaffId, "")]
    public async Task SignIn_WithInvalidCredentials_DoesNotOpenStaffPages(string staffId, string accessCode)
    {
        using var signIn = await SignInAsync(staffId, accessCode);
        using var list = await client.GetAsync("/staff");

        Assert.Equal(HttpStatusCode.OK, signIn.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, list.StatusCode);
    }

    private async Task<Uri> SubmitAndGetReceiptPathAsync(string applicantId = ApplicantId)
    {
        using var response = await SubmitAsync(animalId: 1, applicantId);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

    private static string IdFrom(Uri receiptPath) => receiptPath.OriginalString.Split('/')[^1];

    private Task<HttpResponseMessage> SignInAsync(string staffId, string accessCode) =>
        PostFormAsync("/staff/signin", "/staff/signin", new()
        {
            ["StaffId"] = staffId,
            ["AccessCode"] = accessCode
        });

    private Task<HttpResponseMessage> DecideAsync(string decision, string id, string formPath = "/staff") =>
        PostFormAsync(formPath, $"/staff?handler={decision}&id={id}", []);

    private Task<HttpResponseMessage> SubmitAsync(int animalId, string applicantId = ApplicantId) =>
        PostFormAsync("/animals/1/apply", $"/animals/{animalId}/apply", new()
        {
            ["ApplicantId"] = applicantId
        });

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
            $"--Staff:Accounts:{BlankCodeStaffId}", "",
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
