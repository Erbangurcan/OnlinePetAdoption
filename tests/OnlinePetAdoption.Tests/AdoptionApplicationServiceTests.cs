using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Tests;

public class AdoptionApplicationServiceTests
{
    [Fact]
    public void Submit_ForAvailableAnimal_SavesApplicationAsSubmitted()
    {
        var animal = new AdoptionAnimal(Id: 1, IsAvailable: true);
        var service = new AdoptionApplicationService();

        service.Submit(animal, "applicant-001");

        var saved = Assert.Single(service.GetForAnimal(animal.Id));
        Assert.Equal(animal.Id, saved.AnimalId);
        Assert.Equal("applicant-001", saved.ApplicantId);
        Assert.Equal(ApplicationStatus.Submitted, saved.Status);
    }
}