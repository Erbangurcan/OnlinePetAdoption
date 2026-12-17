using System.Text.Json;

namespace OnlinePetAdoption.Web.Adoptions;

public sealed record AdoptionAnimal(int Id, bool IsAvailable);

public enum ApplicationStatus
{
    Submitted
}

public sealed record ApplicationHistoryEntry(
    ApplicationStatus Status,
    DateTimeOffset Timestamp);

public sealed record AdoptionApplication(
    int AnimalId,
    string ApplicantId,
    ApplicationStatus Status)
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public IReadOnlyList<ApplicationHistoryEntry> History
        { get; init; } = [];
}

public sealed class AdoptionApplicationService
{
    private readonly object gate = new();
    private readonly string? storagePath;
    private readonly List<AdoptionApplication> applications;

    public AdoptionApplicationService(string? storagePath = null)
    {
        this.storagePath = storagePath is null
            ? null
            : Path.GetFullPath(storagePath);

        if (this.storagePath is not null &&
            File.Exists(this.storagePath))
        {
            using var file = File.OpenRead(this.storagePath);

            applications =
                JsonSerializer.Deserialize<List<AdoptionApplication>>(file)
                ?? throw new InvalidDataException(
                    "The application store must contain a list of applications.");
        }
        else
        {
            applications = [];
        }
    }

    public AdoptionApplication Submit(
        AdoptionAnimal animal,
        string applicantId)
    {
        if (!animal.IsAvailable)
        {
            throw new InvalidOperationException(
                "This animal is not available for adoption.");
        }

        var application = new AdoptionApplication(
            animal.Id,
            applicantId,
            ApplicationStatus.Submitted)
        {
            History =
            [
                new ApplicationHistoryEntry(
                    ApplicationStatus.Submitted,
                    DateTimeOffset.UtcNow)
            ]
        };

        lock (gate)
        {
            if (storagePath is not null)
            {
                Save(storagePath, [.. applications, application]);
            }

            applications.Add(application);
        }

        return application;
    }

    public IReadOnlyList<AdoptionApplication> GetForAnimal(
        int animalId)
    {
        lock (gate)
        {
            return applications
                .Where(application => application.AnimalId == animalId)
                .ToArray();
        }
    }

    public AdoptionApplication? Find(Guid id)
    {
        lock (gate)
        {
            return applications.Find(
                application => application.Id == id);
        }
    }

    private static void Save(
        string path,
        List<AdoptionApplication> snapshot)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var temporaryPath = $"{path}.{Guid.NewGuid():N}.tmp";

        try
        {
            using (var file = new FileStream(
                temporaryPath,
                FileMode.CreateNew,
                FileAccess.Write))
            {
                JsonSerializer.Serialize(file, snapshot);
                file.Flush(flushToDisk: true);
            }

            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}