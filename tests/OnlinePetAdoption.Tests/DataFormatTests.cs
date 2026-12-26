using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

// K-27: a release refuses data written in a newer format instead of misreading
// it, and records the format of the data it writes.
public sealed class DataFormatTests : IDisposable
{
    private static readonly AdoptionAnimal Milo = new(Id: 1, IsAvailable: true);

    private readonly DirectoryInfo directory =
        Directory.CreateTempSubdirectory("data-format-test-");

    private string StoragePath => Path.Combine(directory.FullName, "applications.json");

    private string MarkerPath => Path.Combine(directory.FullName, DataFormat.MarkerFileName);

    public void Dispose() => directory.Delete(recursive: true);

    [Fact]
    public void Save_RecordsTheCurrentFormatNextToTheData()
    {
        new AdoptionApplicationService(StoragePath).Submit(Milo, "applicant-001");

        Assert.Equal(DataFormat.Current.ToString(), File.ReadAllText(MarkerPath).Trim());
    }

    [Fact]
    public void Start_WithDataFromANewerFormat_IsRefusedAndLeavesTheDataUnchanged()
    {
        new AdoptionApplicationService(StoragePath).Submit(Milo, "applicant-001");
        var newer = DataFormat.Current + 1;
        File.WriteAllText(MarkerPath, $"{newer}\n");
        var stored = File.ReadAllText(StoragePath);

        var error = Assert.Throws<IncompatibleDataFormatException>(
            () => new AdoptionApplicationService(StoragePath));

        Assert.Contains($"format {newer}", error.Message);
        Assert.Contains($"format {DataFormat.Current}", error.Message);
        Assert.Equal(stored, File.ReadAllText(StoragePath));
        Assert.Equal($"{newer}\n", File.ReadAllText(MarkerPath));
    }

    [Theory]
    [InlineData("")]
    [InlineData("six")]
    [InlineData("-1")]
    public void Start_WithAnUnreadableFormatMarker_IsRefused(string marker)
    {
        File.WriteAllText(StoragePath, "[]");
        File.WriteAllText(MarkerPath, marker);

        Assert.Throws<IncompatibleDataFormatException>(
            () => new AdoptionApplicationService(StoragePath));
    }

    // Data from before the marker existed, or from an older compatible format,
    // still loads. The next save records the current format.
    [Theory]
    [InlineData(null)]
    [InlineData("5")]
    public void Start_WithOlderOrUnmarkedData_LoadsItAndUpdatesTheMarkerOnSave(string? marker)
    {
        var id = Guid.NewGuid();
        File.WriteAllText(StoragePath, $$"""
            [{"AnimalId":2,"ApplicantId":"applicant-001","Status":0,"Id":"{{id}}",
              "History":[{"Status":0,"Timestamp":"2026-12-20T10:00:00+00:00","ReviewerId":null,"Reason":null}]}]
            """);
        if (marker is not null)
        {
            File.WriteAllText(MarkerPath, marker);
        }

        var service = new AdoptionApplicationService(StoragePath);
        Assert.NotNull(service.Find(id));

        service.Submit(Milo, "applicant-002");
        Assert.Equal(DataFormat.Current.ToString(), File.ReadAllText(MarkerPath).Trim());
    }

    [Fact]
    public void WebApplication_WithDataFromANewerFormat_DoesNotStart()
    {
        File.WriteAllText(StoragePath, "[]");
        File.WriteAllText(MarkerPath, $"{DataFormat.Current + 1}");

        Assert.Throws<IncompatibleDataFormatException>(() => Program.BuildApplication([
            "--Adoptions:StoragePath", StoragePath,
            "--Staff:Accounts:staff001", "test-access-code"
        ]));
    }

    // The rollback selector reads data-format-version.txt, the application
    // reads DataFormat.Current. They must not drift apart.
    [Fact]
    public void CurrentFormat_MatchesTheVersionFileUsedForRollback()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(folder.FullName, "data-format-version.txt")))
        {
            folder = folder.Parent ?? throw new FileNotFoundException("data-format-version.txt");
        }

        var version = File.ReadAllLines(Path.Combine(folder.FullName, "data-format-version.txt"))
            .Select(line => line.Trim())
            .Single(line => line.Length > 0 && !line.StartsWith('#'));

        Assert.Equal(version, DataFormat.Current.ToString());
    }
}
