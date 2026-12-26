using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;

namespace OnlinePetAdoption.Tests;

// K-18 CR-03 through the pages, including acceptance test T9.
public sealed class PlacementCancellationWebTests : IAsyncLifetime
{
    private const string StaffId = "staff001";
    private const string AccessCode = "test-access-code";

    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("placement-cancellation-web-test-");

    private WebApplication? app;
    private HttpClient client = null!;

    public Task InitializeAsync() => StartAsync();

    public async Task DisposeAsync()
    {
        await StopAsync();
        dataDirectory.Delete(recursive: true);
    }

    // T9
    [Fact]
    public async Task CancelledPlacement_ReopensTheAnimalAndKeepsClosedApplicationsClosedAcrossRestarts()
    {
        var approved = await SubmitAndGetReceiptPathAsync("applicant-001");
        var competitor = await SubmitAndGetReceiptPathAsync("applicant-002");
        await SignInAsync();
        using var approval = await StaffPostAsync("Approve", $"id={IdFrom(approved)}");
        Assert.Contains("Adopted", await client.GetStringAsync("/"));

        using var cancel = await CancelAsync(IdFrom(approved), "DidNotCome");
        Assert.Equal(HttpStatusCode.Redirect, cancel.StatusCode);

        await StopAsync();
        await StartAsync();

        var receipt = await client.GetStringAsync(approved);
        Assert.Contains("Cancelled", receipt);
        Assert.Contains("The applicant did not come.", receipt);
        Assert.DoesNotContain(StaffId, receipt);
        Assert.Contains("Closed because this animal was adopted.", await client.GetStringAsync(competitor));

        var catalog = await client.GetStringAsync("/");
        Assert.DoesNotContain("Adopted", catalog);
        Assert.Contains("/animals/1/apply", catalog);

        var again = await SubmitAndGetReceiptPathAsync("applicant-002");
        await SignInAsync();
        using var newApproval = await StaffPostAsync("Approve", $"id={IdFrom(again)}");
        Assert.Equal(HttpStatusCode.Redirect, newApproval.StatusCode);
        Assert.Contains("Approved", await client.GetStringAsync(again));
        Assert.Contains("Adopted", await client.GetStringAsync("/"));
    }

    [Fact]
    public async Task StaffPage_OffersCancellationOnlyForThePlacementAndShowsItInTheHistory()
    {
        var approved = await SubmitAndGetReceiptPathAsync("applicant-001");
        await SubmitAndGetReceiptPathAsync("applicant-002");
        await SignInAsync();

        Assert.DoesNotContain("Cancel adoption", await client.GetStringAsync("/staff"));

        using var approval = await StaffPostAsync("Approve", $"id={IdFrom(approved)}");
        var placed = await client.GetStringAsync("/staff");
        Assert.Contains("Cancel adoption of applicant-001 for Milo", placed);
        Assert.DoesNotContain("Cancel adoption of applicant-002", placed);
        Assert.Contains("The applicant withdrew", placed);
        Assert.Contains("The applicant did not come", placed);

        using var cancel = await CancelAsync(IdFrom(approved), "Withdrew");
        var cancelled = await client.GetStringAsync("/staff");
        Assert.Contains($"Cancelled by {StaffId}: The applicant withdrew.", cancelled);
        Assert.DoesNotContain("Cancel adoption of applicant-001", cancelled);
    }

    [Fact]
    public async Task Cancellation_WithoutStaffAuthority_ChangesNothing()
    {
        var approved = await SubmitAndGetReceiptPathAsync("applicant-001");
        await SignInAsync();
        using var approval = await StaffPostAsync("Approve", $"id={IdFrom(approved)}");
        using var signOut = await StaffPostAsync("SignOut", "");

        using var cancel = await PostFormAsync(
            "/animals/3/apply",
            $"/staff?handler=CancelPlacement&id={IdFrom(approved)}",
            new() { ["reason"] = "Withdrew" });

        Assert.Equal(HttpStatusCode.Redirect, cancel.StatusCode);
        Assert.Equal("/staff/signin", cancel.Headers.Location!.AbsolutePath, ignoreCase: true);
        Assert.Contains("Approved", await client.GetStringAsync(approved));
        Assert.Contains("Adopted", await client.GetStringAsync("/"));
    }

    [Fact]
    public async Task Cancellation_ThatIsRepeatedUnknownOrWithoutAValidReason_IsRefused()
    {
        var approved = await SubmitAndGetReceiptPathAsync("applicant-001");
        await SignInAsync();
        using var approval = await StaffPostAsync("Approve", $"id={IdFrom(approved)}");

        using var noReason = await CancelAsync(IdFrom(approved), null);
        using var invalidReason = await CancelAsync(IdFrom(approved), "99");
        Assert.Equal(HttpStatusCode.BadRequest, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidReason.StatusCode);
        Assert.Contains("Approved", await client.GetStringAsync(approved));

        using var unknown = await CancelAsync(Guid.NewGuid().ToString(), "Withdrew");
        using var first = await CancelAsync(IdFrom(approved), "Withdrew");
        using var repeated = await CancelAsync(IdFrom(approved), "DidNotCome");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
        Assert.Contains("The applicant withdrew.", await client.GetStringAsync(approved));
        Assert.DoesNotContain("The applicant did not come.", await client.GetStringAsync(approved));
    }

    // K-25, finding AF-11: a participant overlooked the hint at the bottom of the page.
    [Fact]
    public async Task Receipt_AsksTheApplicantToSaveThePageBeforeAnyDetails()
    {
        var receipt = await client.GetStringAsync(await SubmitAndGetReceiptPathAsync("applicant-001"));

        var hint = receipt.IndexOf("Save or bookmark this page", StringComparison.Ordinal);
        Assert.True(hint >= 0, "The receipt does not ask the applicant to save the page.");
        Assert.True(hint < receipt.IndexOf("<dt>Status</dt>", StringComparison.Ordinal));
    }

    private static string IdFrom(Uri receiptPath) => receiptPath.OriginalString.Split('/')[^1];

    private async Task<Uri> SubmitAndGetReceiptPathAsync(string applicantId)
    {
        using var response = await PostFormAsync(
            "/animals/3/apply", "/animals/1/apply", new() { ["ApplicantId"] = applicantId });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        return Assert.IsType<Uri>(response.Headers.Location);
    }

    private async Task SignInAsync()
    {
        using var response = await PostFormAsync("/staff/signin", "/staff/signin", new()
        {
            ["StaffId"] = StaffId,
            ["AccessCode"] = AccessCode
        });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private Task<HttpResponseMessage> CancelAsync(string id, string? reason)
    {
        var fields = new Dictionary<string, string>();
        if (reason is not null)
        {
            fields["reason"] = reason;
        }

        return PostFormAsync("/staff", $"/staff?handler=CancelPlacement&id={id}", fields);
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
