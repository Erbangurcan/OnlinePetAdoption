using System.Text.Json;

namespace OnlinePetAdoption.Web.Adoptions;

public sealed record AdoptionAnimal(int Id, bool IsAvailable);

// Stored as numbers in the JSON file, so only append new values.
public enum ApplicationStatus
{
    Submitted,
    Approved,
    Rejected,
    Closed,
    Cancelled
}

// K-18 CR-03: why staff cancel a placement (team assumption on #49).
public enum CancellationReason
{
    Withdrew,
    DidNotCome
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
    private readonly string? formatPath;
    private bool formatRecorded;
    private readonly List<AdoptionApplication> applications;
    private readonly List<AnimalClosure> closures;

    public AdoptionApplicationService(string? storagePath = null)
    {
        this.storagePath = storagePath is null
            ? null
            : Path.GetFullPath(storagePath);

        // applications.json -> applications.closures.json, in the same folder.
        closurePath = Path.ChangeExtension(this.storagePath, ".closures.json");

        // K-27: refuse data from a newer release before reading any of it.
        if (this.storagePath is not null)
        {
            formatPath = Path.Combine(
                Path.GetDirectoryName(this.storagePath)!, DataFormat.MarkerFileName);
            DataFormat.EnsureReadable(formatPath);
        }

        applications = Load<AdoptionApplication>(this.storagePath);
        closures = Load<AnimalClosure>(closurePath);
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
        RequireStaff(reviewer, "Only authorized staff may review applications.");

        lock (gate)
        {
            var index = IndexOfExisting(id);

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

            Commit(snapshot);
            return decided;
        }
    }

    // K-18 CR-03: staff cancel a placement after a withdrawal or no-show. The
    // animal is placed only while an application is Approved, so it becomes
    // available again. Applications closed by the placement stay Closed.
    public AdoptionApplication CancelPlacement(Guid id, Reviewer reviewer, CancellationReason reason)
    {
        RequireStaff(reviewer, "Only authorized staff may cancel a placement.");

        if (!Enum.IsDefined(reason))
        {
            throw new ArgumentOutOfRangeException(
                nameof(reason), "Choose why the placement is cancelled.");
        }

        lock (gate)
        {
            var index = IndexOfExisting(id);

            var current = applications[index];
            if (current.Status != ApplicationStatus.Approved)
            {
                throw new InvalidOperationException("Only an approved placement can be cancelled.");
            }

            var cancelled = current with
            {
                Status = ApplicationStatus.Cancelled,
                History =
                [
                    .. current.History,
                    new ApplicationHistoryEntry(
                        ApplicationStatus.Cancelled,
                        DateTimeOffset.UtcNow,
                        reviewer.Id,
                        reason == CancellationReason.Withdrew
                            ? "The applicant withdrew."
                            : "The applicant did not come.")
                ]
            };

            List<AdoptionApplication> snapshot = [.. applications];
            snapshot[index] = cancelled;
            Commit(snapshot);
            return cancelled;
        }
    }

    // Call inside the lock.
    private int IndexOfExisting(Guid id)
    {
        var index = applications.FindIndex(application => application.Id == id);
        return index >= 0
            ? index
            : throw new KeyNotFoundException("The application does not exist.");
    }

    // Call inside the lock. Saves first, so memory never runs ahead of the file.
    private void Commit(List<AdoptionApplication> snapshot)
    {
        if (storagePath is not null)
        {
            Save(storagePath, snapshot);
        }

        applications.Clear();
        applications.AddRange(snapshot);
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
        RequireStaff(reviewer, "Only authorized staff may close or reopen an animal.");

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
        RequireStaff(reviewer, "Only authorized staff may close or reopen an animal.");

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

    private static void RequireStaff(Reviewer reviewer, string message)
    {
        if (!reviewer.IsStaff)
        {
            throw new UnauthorizedAccessException(message);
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

    private static List<T> Load<T>(string? path)
    {
        if (path is null || !File.Exists(path))
        {
            return [];
        }

        using var file = File.OpenRead(path);

        return JsonSerializer.Deserialize<List<T>>(file)
            ?? throw new InvalidDataException(
                $"{Path.GetFileName(path)} must contain a list.");
    }

    // Called inside the lock.
    private void Save<T>(
        string path,
        List<T> snapshot)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        // Recorded before the data, so data this release wrote is never unmarked.
        if (!formatRecorded && formatPath is not null)
        {
            DataFormat.Record(formatPath);
            formatRecorded = true;
        }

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
