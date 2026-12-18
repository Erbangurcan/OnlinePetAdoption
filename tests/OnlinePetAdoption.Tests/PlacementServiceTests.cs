using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

public class PlacementServiceTests
{
    private static readonly AdoptionAnimal Hazel = new(Id: 3, IsAvailable: true);
    private static readonly Reviewer Staff = new("staff001", IsStaff: true);

    private readonly AdoptionApplicationService service = new();

    [Fact]
    public void Approve_SecondApplicationForPlacedAnimal_IsRefusedAndStaysSubmitted()
    {
        var first = service.Submit(Hazel, "applicant-001");
        var second = service.Submit(Hazel, "applicant-002");
        service.Approve(first.Id, Staff);

        Assert.Throws<InvalidOperationException>(() => service.Approve(second.Id, Staff));

        Assert.Equal(ApplicationStatus.Approved, service.Find(first.Id)!.Status);
        Assert.NotEqual(ApplicationStatus.Approved, service.Find(second.Id)!.Status);
        Assert.Single(service.GetForAnimal(Hazel.Id), application => application.Status == ApplicationStatus.Approved);
    }

    [Fact]
    public void Approve_ClosesOtherSubmittedApplicationsForTheSameAnimalOnly()
    {
        var milo = new AdoptionAnimal(Id: 1, IsAvailable: true);
        var approved = service.Submit(Hazel, "applicant-001");
        var competing = service.Submit(Hazel, "applicant-002");
        var unrelated = service.Submit(milo, "applicant-003");

        service.Approve(approved.Id, Staff);

        var closed = service.Find(competing.Id)!;
        Assert.Equal(ApplicationStatus.Closed, closed.Status);
        Assert.Equal(ApplicationStatus.Closed, closed.History[^1].Status);
        Assert.Equal("Closed because this animal was adopted.", closed.History[^1].Reason);
        Assert.Equal(ApplicationStatus.Submitted, service.Find(unrelated.Id)!.Status);
    }

    [Fact]
    public void Submit_ForPlacedAnimal_IsRefusedWithoutSaving()
    {
        var approved = service.Submit(Hazel, "applicant-001");
        service.Approve(approved.Id, Staff);
        var countBefore = service.GetAll().Count;

        Assert.Throws<InvalidOperationException>(() => service.Submit(Hazel, "applicant-004"));

        Assert.Equal(countBefore, service.GetAll().Count);
        Assert.True(service.IsPlaced(Hazel.Id));
    }

    [Fact]
    public void ConcurrentApprovals_ForTheSameAnimal_CreateExactlyOnePlacement()
    {
        for (var run = 0; run < 100; run++)
        {
            var store = new AdoptionApplicationService();
            var first = store.Submit(Hazel, "applicant-001");
            var second = store.Submit(Hazel, "applicant-002");
            using var start = new Barrier(2);

            var results = new[] { first.Id, second.Id }
                .Select(id => Task.Run(() =>
                {
                    start.SignalAndWait();
                    try
                    {
                        store.Approve(id, Staff);
                        return true;
                    }
                    catch (InvalidOperationException)
                    {
                        return false;
                    }
                }))
                .ToArray();
            Task.WaitAll(results);

            Assert.Equal(1, results.Count(result => result.Result));
            Assert.Single(store.GetForAnimal(Hazel.Id), application => application.Status == ApplicationStatus.Approved);
            Assert.Single(store.GetForAnimal(Hazel.Id), application => application.Status == ApplicationStatus.Closed);
        }
    }

    [Fact]
    public void Placement_AfterRestart_StillBlocksNewApplicationsAndApprovals()
    {
        var path = Path.Combine(Path.GetTempPath(), $"placement-test-{Guid.NewGuid():N}.json");
        try
        {
            var before = new AdoptionApplicationService(path);
            var approved = before.Submit(Hazel, "applicant-001");
            var competing = before.Submit(Hazel, "applicant-002");
            before.Approve(approved.Id, Staff);

            var after = new AdoptionApplicationService(path);

            Assert.True(after.IsPlaced(Hazel.Id));
            Assert.Throws<InvalidOperationException>(() => after.Submit(Hazel, "applicant-003"));
            Assert.Throws<InvalidOperationException>(() => after.Approve(competing.Id, Staff));
            Assert.Equal(ApplicationStatus.Closed, after.Find(competing.Id)!.Status);
            Assert.Equal(2, after.GetAll().Count);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
