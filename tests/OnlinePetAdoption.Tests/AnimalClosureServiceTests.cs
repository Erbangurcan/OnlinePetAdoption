using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

// K-17 CR-02, agreed on 22 December 2026 (Q8): authorized staff can temporarily
// close an available animal to applications and reopen it. Submitted
// applications are kept, but cannot be approved while the animal is closed.
public class AnimalClosureServiceTests
{
    private static readonly AdoptionAnimal Milo = new(Id: 1, IsAvailable: true);
    private static readonly AdoptionAnimal Luna = new(Id: 2, IsAvailable: false);
    private static readonly AdoptionAnimal Hazel = new(Id: 3, IsAvailable: true);
    private static readonly Reviewer Staff = new("staff001", IsStaff: true);
    private static readonly Reviewer Applicant = new("applicant-001", IsStaff: false);

    private readonly AdoptionApplicationService service = new();

    [Fact]
    public void Close_RefusesNewApplicationsForThatAnimalOnly()
    {
        service.CloseToApplications(Milo, Staff);

        Assert.True(service.IsClosedToApplications(Milo.Id));
        Assert.ThrowsAny<InvalidOperationException>(() => service.Submit(Milo, "applicant-001"));
        Assert.Empty(service.GetForAnimal(Milo.Id));

        service.Submit(Hazel, "applicant-001");
        Assert.Single(service.GetForAnimal(Hazel.Id));
    }

    [Fact]
    public void Close_KeepsSubmittedApplicationsAndRefusesTheirApproval()
    {
        var first = service.Submit(Milo, "applicant-001");
        var second = service.Submit(Milo, "applicant-002");

        service.CloseToApplications(Milo, Staff);

        Assert.ThrowsAny<InvalidOperationException>(() => service.Approve(first.Id, Staff));
        Assert.Equal(first, service.Find(first.Id));
        Assert.Equal(second, service.Find(second.Id));
        Assert.False(service.IsPlaced(Milo.Id));
    }

    // Team assumption: the client decision blocks approval only.
    [Fact]
    public void Reject_WhileClosed_IsAllowed()
    {
        var application = service.Submit(Milo, "applicant-001");
        service.CloseToApplications(Milo, Staff);

        service.Reject(application.Id, Staff);

        Assert.Equal(ApplicationStatus.Rejected, service.Find(application.Id)!.Status);
    }

    [Fact]
    public void Reopen_AllowsNewApplicationsAndApprovalOfAKeptOne()
    {
        var kept = service.Submit(Milo, "applicant-001");
        service.CloseToApplications(Milo, Staff);

        service.ReopenToApplications(Milo.Id, Staff);

        Assert.False(service.IsClosedToApplications(Milo.Id));
        var added = service.Submit(Milo, "applicant-002");
        service.Approve(kept.Id, Staff);
        Assert.Equal(ApplicationStatus.Approved, service.Find(kept.Id)!.Status);
        Assert.Equal(ApplicationStatus.Closed, service.Find(added.Id)!.Status);
    }

    [Fact]
    public void CloseAndReopen_WithoutStaffAuthority_ChangeNothing()
    {
        Assert.Throws<UnauthorizedAccessException>(() => service.CloseToApplications(Milo, Applicant));
        Assert.False(service.IsClosedToApplications(Milo.Id));

        service.CloseToApplications(Milo, Staff);

        Assert.Throws<UnauthorizedAccessException>(() => service.ReopenToApplications(Milo.Id, Applicant));
        Assert.True(service.IsClosedToApplications(Milo.Id));
    }

    [Fact]
    public void Close_ForUnavailableOrPlacedAnimal_IsRefused()
    {
        var approved = service.Submit(Hazel, "applicant-001");
        service.Approve(approved.Id, Staff);

        Assert.ThrowsAny<InvalidOperationException>(() => service.CloseToApplications(Luna, Staff));
        Assert.ThrowsAny<InvalidOperationException>(() => service.CloseToApplications(Hazel, Staff));

        Assert.False(service.IsClosedToApplications(Luna.Id));
        Assert.False(service.IsClosedToApplications(Hazel.Id));
    }

    [Fact]
    public void RepeatedCloseOrReopen_IsRefused()
    {
        Assert.ThrowsAny<InvalidOperationException>(() => service.ReopenToApplications(Milo.Id, Staff));

        service.CloseToApplications(Milo, Staff);

        Assert.ThrowsAny<InvalidOperationException>(() => service.CloseToApplications(Milo, Staff));
        Assert.True(service.IsClosedToApplications(Milo.Id));
    }

    [Fact]
    public void ConcurrentCloseAndApproval_LetExactlyOneSucceed()
    {
        for (var run = 0; run < 100; run++)
        {
            var store = new AdoptionApplicationService();
            var application = store.Submit(Milo, "applicant-001");
            using var start = new Barrier(2);

            var results = new Action[]
                {
                    () => store.CloseToApplications(Milo, Staff),
                    () => store.Approve(application.Id, Staff)
                }
                .Select(action => Task.Run(() =>
                {
                    start.SignalAndWait();
                    try
                    {
                        action();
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
            Assert.NotEqual(store.IsPlaced(Milo.Id), store.IsClosedToApplications(Milo.Id));
        }
    }
}
