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
}
