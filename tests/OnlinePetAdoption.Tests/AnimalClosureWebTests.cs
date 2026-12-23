using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;

namespace OnlinePetAdoption.Tests;

// K-17 CR-02 through the pages, including acceptance test T8.
public sealed class AnimalClosureWebTests : IAsyncLifetime
{
    private const string StaffId = "staff001";
    private const string AccessCode = "test-access-code";
    private const string ClosedMessage = "Milo is temporarily closed to new applications.";

    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("animal-closure-web-test-");

    private WebApplication? app;
    private HttpClient client = null!;

    public Task InitializeAsync() => StartAsync();

    public async Task DisposeAsync()
    {
        await StopAsync();
        dataDirectory.Delete(recursive: true);
    }

    // T8
    [Fact]
    public async Task ClosedAnimal_KeepsApplicationsAndRefusesApprovalUntilReopenedAcrossRestarts()
    {
        var first = await SubmitAndGetReceiptPathAsync("applicant-001");
        var second = await SubmitAndGetReceiptPathAsync("applicant-002");
        await SignInAsync();

        using var close = await StaffPostAsync("CloseAnimal", "animalId=1");
        Assert.Equal(HttpStatusCode.Redirect, close.StatusCode);

        await StopAsync();
        await StartAsync();

        Assert.Contains("Submitted", await client.GetStringAsync(first));
        Assert.Contains("Submitted", await client.GetStringAsync(second));

        using var submission = await SubmitAsync("applicant-003");
        Assert.Equal(HttpStatusCode.Conflict, submission.StatusCode);
        Assert.Contains(ClosedMessage, await submission.Content.ReadAsStringAsync());

        await SignInAsync();
        using var refused = await StaffPostAsync("Approve", $"id={IdFrom(first)}");
        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.DoesNotContain("Approved", await client.GetStringAsync(first));

        using var reopen = await StaffPostAsync("ReopenAnimal", "animalId=1");
        using var approval = await StaffPostAsync("Approve", $"id={IdFrom(first)}");
        Assert.Equal(HttpStatusCode.Redirect, reopen.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, approval.StatusCode);

        Assert.Contains("Approved", await client.GetStringAsync(first));
        Assert.Contains("Closed because this animal was adopted.", await client.GetStringAsync(second));
    }

    [Fact]
    public async Task ClosedAnimal_IsShownInTheCatalogWithoutAnApplicationForm()
    {
        await SignInAsync();
        using var close = await StaffPostAsync("CloseAnimal", "animalId=1");

        var catalog = await client.GetStringAsync("/");
        var page = await client.GetStringAsync("/animals/1/apply");

        Assert.Contains("Temporarily closed", catalog);
        Assert.DoesNotContain("/animals/1/apply", catalog);
        Assert.Contains("/animals/3/apply", catalog);
        Assert.Contains(ClosedMessage, page);
        Assert.DoesNotContain("<form", page);
        Assert.DoesNotContain(StaffId, catalog + page);
    }

    [Fact]
    public async Task StaffPage_ShowsTheClosureAndOffersOnlyPossibleActions()
    {
        await SubmitAndGetReceiptPathAsync("applicant-001");
        await SignInAsync();

        var open = await client.GetStringAsync("/staff");
        Assert.Contains("Close Milo to applications", open);
        Assert.DoesNotContain("Close Luna to applications", open);
        Assert.Contains("Approve applicant-001 for Milo", open);

        using var close = await StaffPostAsync("CloseAnimal", "animalId=1");

        var closed = await client.GetStringAsync("/staff");
        Assert.Contains("Reopen Milo to applications", closed);
        Assert.DoesNotContain("Close Milo to applications", closed);
        Assert.Contains($"Closed to applications by {StaffId}", closed);
        Assert.DoesNotContain("Approve applicant-001 for Milo", closed);
        Assert.Contains("Reject applicant-001 for Milo", closed);
    }

    [Fact]
    public async Task CloseAndReopen_WithoutStaffAuthority_ChangeNothing()
    {
        using var close = await PostFormAsync("/animals/3/apply", "/staff?handler=CloseAnimal&animalId=1", []);
        AssertSentToSignIn(close);
        Assert.Contains("/animals/1/apply", await client.GetStringAsync("/"));

        await SignInAsync();
        using var staffClose = await StaffPostAsync("CloseAnimal", "animalId=1");
        using var signOut = await StaffPostAsync("SignOut", "");

        using var reopen = await PostFormAsync("/animals/3/apply", "/staff?handler=ReopenAnimal&animalId=1", []);
        AssertSentToSignIn(reopen);
        Assert.Contains("Temporarily closed", await client.GetStringAsync("/"));
    }

    [Fact]
    public async Task CloseAnimal_ThatIsUnknownUnavailableOrAlreadyClosed_IsRefused()
    {
        await SignInAsync();

        using var unknown = await StaffPostAsync("CloseAnimal", "animalId=99");
        using var unavailable = await StaffPostAsync("CloseAnimal", "animalId=2");
        using var first = await StaffPostAsync("CloseAnimal", "animalId=1");
        using var repeated = await StaffPostAsync("CloseAnimal", "animalId=1");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, unavailable.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
    }

    private static void AssertSentToSignIn(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/staff/signin", response.Headers.Location!.AbsolutePath, ignoreCase: true);
    }

    private static string IdFrom(Uri receiptPath) => receiptPath.OriginalString.Split('/')[^1];

    private async Task<Uri> SubmitAndGetReceiptPathAsync(string applicantId)
    {
        using var response = await SubmitAsync(applicantId);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

    // The token comes from Hazel's form, because Milo has no form while closed.
    private Task<HttpResponseMessage> SubmitAsync(string applicantId) =>
        PostFormAsync("/animals/3/apply", "/animals/1/apply", new() { ["ApplicantId"] = applicantId });

    private async Task SignInAsync()
    {
        using var response = await PostFormAsync("/staff/signin", "/staff/signin", new()
        {
            ["StaffId"] = StaffId,
            ["AccessCode"] = AccessCode
        });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private Task<HttpResponseMessage> StaffPostAsync(string handler, string query) =>
        PostFormAsync("/staff", $"/staff?handler={handler}&{query}", []);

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
            "--Adoptions:StoragePath", Path.Combine(dataDirectory.FullName, "applications.json"),
            $"--Staff:Accounts:{StaffId}", AccessCode,
            "--Logging:LogLevel:Default", "Warning"
        ]);

        await app.StartAsync();

        client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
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
