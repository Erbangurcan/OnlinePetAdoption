using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

public class StaffReviewServiceTests
{
    private static readonly AdoptionAnimal AvailableAnimal = new(Id: 1, IsAvailable: true);
    private static readonly Reviewer Applicant = new("applicant-001", IsStaff: false);

    private readonly AdoptionApplicationService service = new();

    [Fact]
    public void Approve_ByNonStaff_IsRefusedAndLeavesApplicationSubmitted()
    {
        var application = service.Submit(AvailableAnimal, "applicant-001");

        Assert.Throws<UnauthorizedAccessException>(
            () => service.Approve(application.Id, Applicant));

        Assert.Equal(ApplicationStatus.Submitted, service.Find(application.Id)!.Status);
    }
}
