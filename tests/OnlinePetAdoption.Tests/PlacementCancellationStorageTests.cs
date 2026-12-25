using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

// K-18 CR-03: a cancellation survives a restart, data stored before the change
// still loads, and concurrent actions never leave two placements.
public sealed class PlacementCancellationStorageTests : IDisposable
{
    private static readonly AdoptionAnimal Milo = new(Id: 1, IsAvailable: true);
    private static readonly Reviewer Staff = new("staff001", IsStaff: true);

    private readonly DirectoryInfo directory =
        Directory.CreateTempSubdirectory("placement-cancellation-test-");

    private string StoragePath => Path.Combine(directory.FullName, "applications.json");

    public void Dispose() => directory.Delete(recursive: true);

    [Fact]
    public void Cancellation_AfterRestart_KeepsStatusReasonAndAvailability()
    {
        var before = new AdoptionApplicationService(StoragePath);
        var approved = before.Submit(Milo, "applicant-001");
        var competitor = before.Submit(Milo, "applicant-002");
        before.Approve(approved.Id, Staff);
        before.CancelPlacement(approved.Id, Staff, CancellationReason.DidNotCome);

        var after = new AdoptionApplicationService(StoragePath);

        var cancelled = after.Find(approved.Id)!;
        Assert.Equal(ApplicationStatus.Cancelled, cancelled.Status);
        Assert.Equal("The applicant did not come.", cancelled.History[^1].Reason);
        Assert.Equal(Staff.Id, cancelled.History[^1].ReviewerId);
        Assert.Equal(ApplicationStatus.Closed, after.Find(competitor.Id)!.Status);
        Assert.False(after.IsPlaced(Milo.Id));

        var again = after.Submit(Milo, "applicant-001");
        after.Approve(again.Id, Staff);
        Assert.True(new AdoptionApplicationService(StoragePath).IsPlaced(Milo.Id));
    }

    // Synthetic data in the format 5 layout: statuses are numbers 0 to 3.
    [Fact]
    public void Start_WithDataFromBeforeTheChange_LoadsItUnchanged()
    {
        var approvedId = Guid.NewGuid();
        var closedId = Guid.NewGuid();
        File.WriteAllText(StoragePath, $$"""
            [
              {"AnimalId":1,"ApplicantId":"applicant-001","Status":1,"Id":"{{approvedId}}",
               "History":[{"Status":0,"Timestamp":"2026-12-20T10:00:00+00:00","ReviewerId":null,"Reason":null},
                          {"Status":1,"Timestamp":"2026-12-20T11:00:00+00:00","ReviewerId":"staff001","Reason":null}]},
              {"AnimalId":1,"ApplicantId":"applicant-002","Status":3,"Id":"{{closedId}}",
               "History":[{"Status":0,"Timestamp":"2026-12-20T10:30:00+00:00","ReviewerId":null,"Reason":null},
                          {"Status":3,"Timestamp":"2026-12-20T11:00:00+00:00","ReviewerId":"staff001","Reason":"Closed because this animal was adopted."}]}
            ]
            """);

        var service = new AdoptionApplicationService(StoragePath);

        Assert.Equal(ApplicationStatus.Approved, service.Find(approvedId)!.Status);
        Assert.Equal(ApplicationStatus.Closed, service.Find(closedId)!.Status);
        Assert.True(service.IsPlaced(Milo.Id));

        service.CancelPlacement(approvedId, Staff, CancellationReason.Withdrew);
        Assert.False(service.IsPlaced(Milo.Id));
        Assert.Equal(ApplicationStatus.Closed, service.Find(closedId)!.Status);
    }

    [Fact]
    public void RepeatedConcurrentCancellations_CancelThePlacementOnce()
    {
        var service = new AdoptionApplicationService(StoragePath);
        var approved = service.Submit(Milo, "applicant-001");
        service.Approve(approved.Id, Staff);

        var results = Enumerable.Range(0, 20)
            .AsParallel()
            .Select(_ =>
            {
                try
                {
                    service.CancelPlacement(approved.Id, Staff, CancellationReason.Withdrew);
                    return true;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            })
            .ToArray();

        Assert.Single(results, succeeded => succeeded);
        var stored = new AdoptionApplicationService(StoragePath).Find(approved.Id)!;
        Assert.Single(stored.History, entry => entry.Status == ApplicationStatus.Cancelled);
    }

    // A cancellation racing a new application and its approval never leaves
    // two Approved applications for one animal.
    [Fact]
    public void CancellationRacingANewPlacement_KeepsAtMostOnePlacement()
    {
        for (var run = 0; run < 50; run++)
        {
            var service = new AdoptionApplicationService();
            var approved = service.Submit(Milo, "applicant-001");
            service.Approve(approved.Id, Staff);

            Parallel.Invoke(
                () => service.CancelPlacement(approved.Id, Staff, CancellationReason.DidNotCome),
                () =>
                {
                    try
                    {
                        var next = service.Submit(Milo, "applicant-002");
                        service.Approve(next.Id, Staff);
                    }
                    catch (InvalidOperationException)
                    {
                        // Refused because Milo was still placed. Nothing was stored.
                    }
                });

            var forMilo = service.GetForAnimal(Milo.Id);
            Assert.True(forMilo.Count(application => application.Status == ApplicationStatus.Approved) <= 1);
            Assert.Equal(ApplicationStatus.Cancelled, service.Find(approved.Id)!.Status);
        }
    }
}
