using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

// K-18 CR-03, agreed on 23 December 2026 (Q10): if the approved applicant
// withdraws or does not come, authorized staff can cancel the placement and the
// animal becomes available again. Applications closed by the placement stay
// closed. Status name, reasons and reapplying are team assumptions (#49).
public class PlacementCancellationServiceTests
{
    private static readonly AdoptionAnimal Milo = new(Id: 1, IsAvailable: true);
    private static readonly Reviewer Staff = new("staff001", IsStaff: true);
    private static readonly Reviewer OtherStaff = new("staff002", IsStaff: true);
    private static readonly Reviewer Applicant = new("applicant-001", IsStaff: false);

    private readonly AdoptionApplicationService service = new();

    [Fact]
    public void Cancel_ByStaff_MakesTheAnimalAvailableAndKeepsClosedApplicationsClosed()
    {
        var approved = service.Submit(Milo, "applicant-001");
        var competitor = service.Submit(Milo, "applicant-002");
        service.Approve(approved.Id, Staff);
        var closed = service.Find(competitor.Id)!;

        var cancelled = service.CancelPlacement(approved.Id, Staff, CancellationReason.DidNotCome);

        Assert.Equal(ApplicationStatus.Cancelled, cancelled.Status);
        Assert.Equal(cancelled, service.Find(approved.Id));
        Assert.False(service.IsPlaced(Milo.Id));
        Assert.Equal(closed, service.Find(competitor.Id));
    }

    [Theory]
    [InlineData(CancellationReason.Withdrew, "The applicant withdrew.")]
    [InlineData(CancellationReason.DidNotCome, "The applicant did not come.")]
    public void Cancel_AddsOneHistoryEntryWithReviewerAndReason(CancellationReason reason, string text)
    {
        var approved = service.Submit(Milo, "applicant-001");
        service.Approve(approved.Id, Staff);

        var cancelled = service.CancelPlacement(approved.Id, OtherStaff, reason);

        Assert.Equal(
            new[] { ApplicationStatus.Submitted, ApplicationStatus.Approved, ApplicationStatus.Cancelled },
            cancelled.History.Select(entry => entry.Status).ToArray());
        var entry = cancelled.History[^1];
        Assert.Equal(OtherStaff.Id, entry.ReviewerId);
        Assert.Equal(text, entry.Reason);
        Assert.True(entry.Timestamp >= cancelled.History[^2].Timestamp);
    }

    // Team assumption (#49): neither the cancelled applicant nor the applicants
    // whose applications were closed are refused when they apply again.
    [Fact]
    public void AfterCancellation_NewApplicationsAndANewPlacementSucceed()
    {
        var approved = service.Submit(Milo, "applicant-001");
        var competitor = service.Submit(Milo, "applicant-002");
        service.Approve(approved.Id, Staff);
        service.CancelPlacement(approved.Id, Staff, CancellationReason.Withdrew);

        var again = service.Submit(Milo, "applicant-001");
        var closedApplicantAgain = service.Submit(Milo, "applicant-002");
        service.Approve(closedApplicantAgain.Id, Staff);

        Assert.True(service.IsPlaced(Milo.Id));
        Assert.Single(service.GetForAnimal(Milo.Id), application => application.Status == ApplicationStatus.Approved);
        Assert.Equal(ApplicationStatus.Closed, service.Find(again.Id)!.Status);
        Assert.Equal(ApplicationStatus.Closed, service.Find(competitor.Id)!.Status);
        Assert.Equal(ApplicationStatus.Cancelled, service.Find(approved.Id)!.Status);
    }

    [Fact]
    public void Cancel_ByNonStaff_IsRefusedBeforeTheCaseIsReadAndChangesNothing()
    {
        var approved = service.Submit(Milo, "applicant-001");
        service.Approve(approved.Id, Staff);
        var before = service.Find(approved.Id);

        Assert.Throws<UnauthorizedAccessException>(
            () => service.CancelPlacement(approved.Id, Applicant, CancellationReason.Withdrew));
        Assert.Throws<UnauthorizedAccessException>(
            () => service.CancelPlacement(Guid.NewGuid(), Applicant, CancellationReason.Withdrew));

        Assert.Equal(before, service.Find(approved.Id));
        Assert.True(service.IsPlaced(Milo.Id));
    }

    [Fact]
    public void Cancel_ForAnApplicationThatIsNotAnActivePlacement_IsRefusedAndChangesNothing()
    {
        var rejected = service.Submit(Milo, "applicant-002");
        var approved = service.Submit(Milo, "applicant-003");
        var closed = service.Submit(Milo, "applicant-004");
        service.Reject(rejected.Id, Staff);
        service.Approve(approved.Id, Staff);
        service.CancelPlacement(approved.Id, Staff, CancellationReason.Withdrew);
        var submitted = service.Submit(Milo, "applicant-001");
        var snapshot = service.GetAll();

        foreach (var application in new[] { submitted, rejected, closed, approved })
        {
            Assert.ThrowsAny<InvalidOperationException>(
                () => service.CancelPlacement(application.Id, Staff, CancellationReason.Withdrew));
        }

        Assert.Equal(snapshot, service.GetAll());
    }

    [Fact]
    public void Cancel_ForAnUnknownApplication_IsRefused()
    {
        Assert.Throws<KeyNotFoundException>(
            () => service.CancelPlacement(Guid.NewGuid(), Staff, CancellationReason.Withdrew));
    }

    [Fact]
    public void Cancel_WithoutAValidReason_IsRefusedAndChangesNothing()
    {
        var approved = service.Submit(Milo, "applicant-001");
        service.Approve(approved.Id, Staff);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.CancelPlacement(approved.Id, Staff, (CancellationReason)99));

        Assert.Equal(ApplicationStatus.Approved, service.Find(approved.Id)!.Status);
    }
}
