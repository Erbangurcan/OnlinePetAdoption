using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Builder;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

public sealed class AdoptionWebFlowTests : IAsyncLifetime
{
    private readonly DirectoryInfo dataDirectory =
        Directory.CreateTempSubdirectory("pet-adoption-test-");

    private WebApplication? app;
    private HttpClient client = null!;

    private string StoragePath =>
        Path.Combine(dataDirectory.FullName, "applications.json");

    public Task InitializeAsync() => StartAsync();

    public async Task DisposeAsync()
    {
        await StopAsync();

        File.Delete(StoragePath);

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
        Assert.DoesNotContain("applicant-web-test", after);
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

    private async Task<HttpResponseMessage> SubmitAsync(int animalId)
    {
        var form = await client.GetStringAsync("/animals/1/apply");

        var token = Regex.Match(form,
            """<input(?=[^>]*\bname="__RequestVerificationToken")(?=[^>]*\bvalue="([^"]+)")[^>]*>""");

        Assert.True(
            token.Success,
            "The application form should include an antiforgery token.");

        using var data = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["ApplicantId"] = "applicant-web-test",
                ["__RequestVerificationToken"] =
                    WebUtility.HtmlDecode(token.Groups[1].Value)
            });

        return await client.PostAsync(
            $"/animals/{animalId}/apply", data);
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