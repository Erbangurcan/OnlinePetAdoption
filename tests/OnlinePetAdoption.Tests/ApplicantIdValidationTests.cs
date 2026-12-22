using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;

namespace OnlinePetAdoption.Tests;

// K-16: SR-03 boundaries for the applicant ID on the application form.
// A blank or too long ID shows a validation error and nothing is stored.
// IDs of 1 and 64 characters are accepted and stored, also after a restart.
public sealed class ApplicantIdValidationTests : IAsyncLifetime
{
    private const int AnimalId = 1;
    private const string BlankMessage = "Enter an applicant ID.";
    private const string TooLongMessage = "Use at most 64 characters.";

    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("pet-adoption-k16-");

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

    public static TheoryData<string, string> InvalidIds => new()
    {
        { "", BlankMessage },
        { " ", BlankMessage },
        { "   \t  ", BlankMessage },
        { new string('a', 65), TooLongMessage },
        { " " + new string('a', 65) + " ", TooLongMessage }
    };

    [Theory]
    [MemberData(nameof(InvalidIds))]
    public async Task Submit_WithInvalidApplicantId_ShowsErrorAndStoresNothing(
        string applicantId, string expectedMessage)
    {
        using var response = await SubmitAsync(applicantId);
        var page = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.Equal(expectedMessage, FieldError(page));
        Assert.Empty(StoredApplicantIds());

        // Nothing appears after a restart either.
        await StopAsync();
        await StartAsync();
        Assert.Empty(StoredApplicantIds());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(64)]
    public async Task Submit_WithApplicantIdAtValidLength_IsStoredAfterRestart(int length)
    {
        var applicantId = new string('a', length);

        using var response = await SubmitAsync(applicantId);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Matches(@"^/applications/[0-9a-f-]{36}$", response.Headers.Location!.OriginalString);

        await StopAsync();
        await StartAsync();

        Assert.Equal([applicantId], StoredApplicantIds());
        using var receipt = await client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
    }

    [Fact]
    public async Task Submit_WithSurroundingSpaces_StoresTrimmedApplicantId()
    {
        using var response = await SubmitAsync("  applicant-k16  ");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(["applicant-k16"], StoredApplicantIds());
    }

    // DEF-02: the 1-64 limit applies to the trimmed ID, which is the ID that is stored.
    [Fact]
    public async Task Submit_With64CharactersAndASpaceOnEachSide_IsStoredAs64Characters()
    {
        var applicantId = new string('a', 64);

        using var response = await SubmitAsync(" " + applicantId + " ");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal([applicantId], StoredApplicantIds());
    }

    // DEF-02: the browser counts spaces too, so a maxlength of 64 would cut
    // the end of a padded ID before it is sent.
    [Fact]
    public async Task ApplicationForm_DoesNotLimitRawInputTo64Characters()
    {
        var form = await client.GetStringAsync($"/animals/{AnimalId}/apply");
        var input = Regex.Match(form, """<input(?=[^>]*\bname="ApplicantId")[^>]*>""");

        Assert.True(input.Success, "The form should include the applicant ID field.");
        Assert.DoesNotContain("maxlength", input.Value, StringComparison.OrdinalIgnoreCase);
    }

    // The messages also appear in the input's data-val attributes,
    // so read only the text of the rendered field error.
    private static string FieldError(string html) =>
        WebUtility.HtmlDecode(Regex.Match(html,
            """<span(?=[^>]*\bid="applicant-error")[^>]*>([^<]*)</span>""").Groups[1].Value);

    private string[] StoredApplicantIds()
    {
        if (!File.Exists(StoragePath))
        {
            return [];
        }

        using var file = File.OpenRead(StoragePath);
        using var document = JsonDocument.Parse(file);
        return document.RootElement.EnumerateArray()
            .Select(application => application.GetProperty("ApplicantId").GetString()!)
            .ToArray();
    }

    private async Task<HttpResponseMessage> SubmitAsync(string applicantId)
    {
        var formPath = $"/animals/{AnimalId}/apply";
        var form = await client.GetStringAsync(formPath);
        var token = Regex.Match(form,
            """<input(?=[^>]*\bname="__RequestVerificationToken")(?=[^>]*\bvalue="([^"]+)")[^>]*>""");
        Assert.True(token.Success, "The form should include an antiforgery token.");

        using var data = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["ApplicantId"] = applicantId,
            ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value)
        });

        return await client.PostAsync(formPath, data);
    }

    private async Task StartAsync()
    {
        app = Program.BuildApplication([
            "--urls", "http://127.0.0.1:0",
            "--Adoptions:StoragePath", StoragePath,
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
