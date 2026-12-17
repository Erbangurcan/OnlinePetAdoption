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
}
