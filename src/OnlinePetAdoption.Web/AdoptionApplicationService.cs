using System.Text.Json;

namespace OnlinePetAdoption.Web.Adoptions;

public sealed record AdoptionAnimal(int Id, bool IsAvailable);

// Stored as numbers in the JSON file, so only append new values.
public enum ApplicationStatus
{
    Submitted,
    Approved,
    Rejected,
    Closed
}

public sealed record Reviewer(string Id, bool IsStaff);

// K-07 CR-01: refused because the applicant already has an active application.
public sealed class DuplicateApplicationException(string message)
    : InvalidOperationException(message);

// K-17 CR-02: an animal that staff have temporarily closed to applications.
public sealed record AnimalClosure(int AnimalId, DateTimeOffset ClosedAt, string ReviewerId);

public sealed record ApplicationHistoryEntry(
    ApplicationStatus Status,
    DateTimeOffset Timestamp,
    string? ReviewerId = null,
    string? Reason = null);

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
    private readonly string? closurePath;
    private readonly List<AdoptionApplication> applications;
    private readonly List<AnimalClosure> closures;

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

        // applications.json -> applications.closures.json, in the same folder.
        closurePath = Path.ChangeExtension(this.storagePath, ".closures.json");

        if (closurePath is not null && File.Exists(closurePath))
        {
            using var file = File.OpenRead(closurePath);

            closures =
                JsonSerializer.Deserialize<List<AnimalClosure>>(file)
                ?? throw new InvalidDataException(
                    "The closure store must contain a list of closures.");
        }
        else
        {
            closures = [];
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
            if (IsPlacedUnsafe(animal.Id))
            {
                throw new InvalidOperationException(
                    "This animal has already been adopted.");
            }

            if (IsClosedUnsafe(animal.Id))
            {
                throw new InvalidOperationException(
                    "This animal is temporarily closed to applications.");
            }

            // CR-01: one active application per applicant and animal. Checked
            // inside the lock so two parallel duplicates cannot both pass.
            // CR-04: IDs that differ only in letter case are the same applicant.
            if (applications.Exists(existing =>
                    existing.AnimalId == animal.Id &&
                    string.Equals(
                        existing.ApplicantId, applicantId, StringComparison.OrdinalIgnoreCase) &&
                    existing.Status == ApplicationStatus.Submitted))
            {
                throw new DuplicateApplicationException(
                    "This applicant already has an active application for this animal.");
            }

            if (storagePath is not null)
            {
                Save(storagePath, [.. applications, application]);
            }

            applications.Add(application);
        }

        return application;
    }

    public AdoptionApplication Approve(Guid id, Reviewer reviewer) =>
        Decide(id, reviewer, ApplicationStatus.Approved);

    public AdoptionApplication Reject(Guid id, Reviewer reviewer) =>
        Decide(id, reviewer, ApplicationStatus.Rejected);

    private AdoptionApplication Decide(Guid id, Reviewer reviewer, ApplicationStatus decision)
    {
        if (!reviewer.IsStaff)
        {
            throw new UnauthorizedAccessException("Only authorized staff may review applications.");
        }

        lock (gate)
        {
            var index = applications.FindIndex(application => application.Id == id);
            if (index < 0)
            {
                throw new KeyNotFoundException("The application does not exist.");
            }

            if (applications[index].Status != ApplicationStatus.Submitted)
            {
                throw new InvalidOperationException("Only a submitted application can be reviewed.");
            }

            var current = applications[index];
            if (decision == ApplicationStatus.Approved && IsPlacedUnsafe(current.AnimalId))
            {
                throw new InvalidOperationException("This animal already has a finalized placement.");
            }

            // CR-02: only approval is blocked. Staff may still reject.
            if (decision == ApplicationStatus.Approved && IsClosedUnsafe(current.AnimalId))
            {
                throw new InvalidOperationException(
                    "This animal is temporarily closed to applications. Reopen it before approving.");
            }

            var decidedAt = DateTimeOffset.UtcNow;
            var decided = current with
            {
                Status = decision,
                History =
                [
                    .. current.History,
                    new ApplicationHistoryEntry(decision, decidedAt, reviewer.Id)
                ]
            };

            List<AdoptionApplication> snapshot = [.. applications];
            snapshot[index] = decided;
            if (decision == ApplicationStatus.Approved)
            {
                CloseCompetingApplications(snapshot, decided, decidedAt, reviewer.Id);
            }

            if (storagePath is not null)
            {
                Save(storagePath, snapshot);
            }

            applications.Clear();
            applications.AddRange(snapshot);
            return decided;
        }
    }

    private static void CloseCompetingApplications(
        List<AdoptionApplication> snapshot,
        AdoptionApplication approved,
        DateTimeOffset closedAt,
        string reviewerId)
    {
        for (var i = 0; i < snapshot.Count; i++)
        {
            var other = snapshot[i];
            if (other.Id == approved.Id ||
                other.AnimalId != approved.AnimalId ||
                other.Status != ApplicationStatus.Submitted)
            {
                continue;
            }

            snapshot[i] = other with
            {
                Status = ApplicationStatus.Closed,
                History =
                [
                    .. other.History,
                    new ApplicationHistoryEntry(
                        ApplicationStatus.Closed,
                        closedAt,
                        reviewerId,
                        "Closed because this animal was adopted.")
                ]
            };
        }
    }

    public bool IsPlaced(int animalId)
    {
        lock (gate)
        {
            return IsPlacedUnsafe(animalId);
        }
    }

    private bool IsPlacedUnsafe(int animalId) =>
        applications.Exists(application =>
            application.AnimalId == animalId && application.Status == ApplicationStatus.Approved);

    // CR-02: checked inside the same lock as approval, so an animal cannot be
    // closed and placed at the same time.
    public void CloseToApplications(AdoptionAnimal animal, Reviewer reviewer)
    {
        RequireStaff(reviewer);

        lock (gate)
        {
            if (!animal.IsAvailable || IsPlacedUnsafe(animal.Id))
            {
                throw new InvalidOperationException(
                    "Only an available animal can be closed to applications.");
            }

            if (IsClosedUnsafe(animal.Id))
            {
                throw new InvalidOperationException(
                    "This animal is already closed to applications.");
            }

            var closure = new AnimalClosure(animal.Id, DateTimeOffset.UtcNow, reviewer.Id);
            if (closurePath is not null)
            {
                Save(closurePath, [.. closures, closure]);
            }

            closures.Add(closure);
        }
    }

    public void ReopenToApplications(int animalId, Reviewer reviewer)
    {
        RequireStaff(reviewer);

        lock (gate)
        {
            if (!IsClosedUnsafe(animalId))
            {
                throw new InvalidOperationException(
                    "This animal is not closed to applications.");
            }

            if (closurePath is not null)
            {
                Save(closurePath, closures.FindAll(closure => closure.AnimalId != animalId));
            }

            closures.RemoveAll(closure => closure.AnimalId == animalId);
        }
    }

    public bool IsClosedToApplications(int animalId)
    {
        lock (gate)
        {
            return IsClosedUnsafe(animalId);
        }
    }

    public AnimalClosure? FindClosure(int animalId)
    {
        lock (gate)
        {
            return closures.Find(closure => closure.AnimalId == animalId);
        }
    }

    private bool IsClosedUnsafe(int animalId) =>
        closures.Exists(closure => closure.AnimalId == animalId);

    private static void RequireStaff(Reviewer reviewer)
    {
        if (!reviewer.IsStaff)
        {
            throw new UnauthorizedAccessException(
                "Only authorized staff may close or reopen an animal.");
        }
    }

    public IReadOnlyList<AdoptionApplication> GetAll()
    {
        lock (gate)
        {
            return applications.ToArray();
        }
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

    private static void Save<T>(
        string path,
        List<T> snapshot)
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
