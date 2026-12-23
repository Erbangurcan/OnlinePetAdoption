using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

// K-17 CR-02: a closure survives a restart, and data stored before the change
// still loads. Closures are kept next to the applications, in their own file.
public sealed class AnimalClosureStorageTests : IDisposable
{
    private static readonly AdoptionAnimal Milo = new(Id: 1, IsAvailable: true);
    private static readonly Reviewer Staff = new("staff001", IsStaff: true);

    private readonly DirectoryInfo directory =
        Directory.CreateTempSubdirectory("animal-closure-test-");

    private string StoragePath => Path.Combine(directory.FullName, "applications.json");
    private string ClosurePath => Path.Combine(directory.FullName, "applications.closures.json");

    public void Dispose() => directory.Delete(recursive: true);

    [Fact]
    public void Closure_AfterRestart_StillRefusesApplicationsAndApproval()
    {
        var before = new AdoptionApplicationService(StoragePath);
        var kept = before.Submit(Milo, "applicant-001");
        before.CloseToApplications(Milo, Staff);

        var after = new AdoptionApplicationService(StoragePath);

        Assert.True(after.IsClosedToApplications(Milo.Id));
        Assert.ThrowsAny<InvalidOperationException>(() => after.Submit(Milo, "applicant-002"));
        Assert.ThrowsAny<InvalidOperationException>(() => after.Approve(kept.Id, Staff));
        Assert.Equal(ApplicationStatus.Submitted, after.Find(kept.Id)!.Status);
    }

    [Fact]
    public void Reopening_AfterRestart_StaysOpen()
    {
        var before = new AdoptionApplicationService(StoragePath);
        before.CloseToApplications(Milo, Staff);
        new AdoptionApplicationService(StoragePath).ReopenToApplications(Milo.Id, Staff);

        var after = new AdoptionApplicationService(StoragePath);

        Assert.False(after.IsClosedToApplications(Milo.Id));
        after.Submit(Milo, "applicant-001");
    }

    [Fact]
    public void Closing_DoesNotChangeTheStoredApplications()
    {
        var service = new AdoptionApplicationService(StoragePath);
        service.Submit(Milo, "applicant-001");
        var stored = File.ReadAllText(StoragePath);

        service.CloseToApplications(Milo, Staff);

        Assert.Equal(stored, File.ReadAllText(StoragePath));
        Assert.True(File.Exists(ClosurePath));
    }

    // Data format 4 has no closure file.
    [Fact]
    public void Start_WithDataFromBeforeTheChange_KeepsApplicationsAndClosesNothing()
    {
        File.WriteAllText(StoragePath, """
            [{"AnimalId":1,"ApplicantId":"applicant-001","Status":0,
              "Id":"11111111-1111-1111-1111-111111111111",
              "History":[{"Status":0,"Timestamp":"2026-12-20T09:00:00+00:00","ReviewerId":null,"Reason":null}]}]
            """);

        var service = new AdoptionApplicationService(StoragePath);

        Assert.False(service.IsClosedToApplications(Milo.Id));
        var application = Assert.Single(service.GetAll());
        service.Approve(application.Id, Staff);
        Assert.True(service.IsPlaced(Milo.Id));
    }

    // Starting without the closures would silently reopen closed animals.
    [Fact]
    public void Start_WithAnEmptyClosureStore_IsRefused()
    {
        File.WriteAllText(ClosurePath, "null");

        Assert.Throws<InvalidDataException>(() => new AdoptionApplicationService(StoragePath));
    }
}
