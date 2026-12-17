using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

public class StaffReviewServiceTests
{
    private static readonly AdoptionAnimal AvailableAnimal = new(Id: 1, IsAvailable: true);
    private static readonly Reviewer Applicant = new("applicant-001", IsStaff: false);

    private static readonly Reviewer Staff = new("staff001", IsStaff: true);

    private readonly AdoptionApplicationService service = new();

    [Fact]
    public void Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted()
    {
        var application = service.Submit(AvailableAnimal, "applicant-001");

        Assert.Throws<UnauthorizedAccessException>(
            () => service.Approve(application.Id, Applicant));

        Assert.Equal(ApplicationStatus.Submitted, service.Find(application.Id)!.Status);
    }

    [Fact]
    public void Reject_ByStaff_ChangesSubmittedApplicationToRejected()
    {
        var application = service.Submit(AvailableAnimal, "applicant-001");
        var other = service.Submit(AvailableAnimal, "applicant-002");

        service.Reject(application.Id, Staff);

        Assert.Equal(ApplicationStatus.Rejected, service.Find(application.Id)!.Status);
        Assert.Equal(ApplicationStatus.Submitted, service.Find(other.Id)!.Status);
    }

    [Fact]
    public void Approve_ForRejectedApplication_IsRefused()
    {
        var application = service.Submit(AvailableAnimal, "applicant-001");
        service.Reject(application.Id, Staff);

        Assert.Throws<InvalidOperationException>(
            () => service.Approve(application.Id, Staff));

        Assert.Equal(ApplicationStatus.Rejected, service.Find(application.Id)!.Status);
    }

    [Fact]
    public void Reject_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted()
    {
        var application = service.Submit(AvailableAnimal, "applicant-001");

        Assert.Throws<UnauthorizedAccessException>(
            () => service.Reject(application.Id, Applicant));

        Assert.Equal(ApplicationStatus.Submitted, service.Find(application.Id)!.Status);
    }

    [Fact]
    public void Decisions_ForApprovedApplication_AreRefused()
    {
        var application = service.Submit(AvailableAnimal, "applicant-001");
        service.Approve(application.Id, Staff);

        Assert.Throws<InvalidOperationException>(() => service.Approve(application.Id, Staff));
        Assert.Throws<InvalidOperationException>(() => service.Reject(application.Id, Staff));

        Assert.Equal(ApplicationStatus.Approved, service.Find(application.Id)!.Status);
    }

    [Fact]
    public void Approve_ForUnknownApplication_ChecksAuthorityBeforeExistence()
    {
        Assert.Throws<UnauthorizedAccessException>(() => service.Approve(Guid.NewGuid(), Applicant));
        Assert.Throws<KeyNotFoundException>(() => service.Approve(Guid.NewGuid(), Staff));
    }
}
