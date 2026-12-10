namespace OnlinePetAdoption.Web.Adoptions;

public sealed record AdoptionAnimal(int Id, bool IsAvailable);

public enum ApplicationStatus
{
    Submitted
}

public sealed record AdoptionApplication(
    int AnimalId, string ApplicantId, ApplicationStatus Status);

public sealed class AdoptionApplicationService
{
    public void Submit(AdoptionAnimal animal, string applicantId)
    {
    }

    public IReadOnlyList<AdoptionApplication> GetForAnimal(int animalId) => [];
}