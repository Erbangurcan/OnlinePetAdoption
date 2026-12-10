namespace OnlinePetAdoption.Web.Adoptions;

public sealed record AdoptionAnimal(int Id, bool IsAvailable);

public enum ApplicationStatus
{
    Submitted
}

public sealed record AdoptionApplication(
    int AnimalId,
    string ApplicantId,
    ApplicationStatus Status);

public sealed class AdoptionApplicationService
{
    private readonly List<AdoptionApplication> applications = [];

    public void Submit(AdoptionAnimal animal, string applicantId)
    {
        applications.Add(new AdoptionApplication(
            animal.Id,
            applicantId,
            ApplicationStatus.Submitted));
    }

    public IReadOnlyList<AdoptionApplication> GetForAnimal(int animalId) =>
        applications
            .Where(application => application.AnimalId == animalId)
            .ToArray();
}