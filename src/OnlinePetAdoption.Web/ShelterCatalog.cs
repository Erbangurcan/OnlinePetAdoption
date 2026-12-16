namespace OnlinePetAdoption.Web.Adoptions;

public sealed record ShelterAnimal(
    int Id, string Name, string Species, string Description, bool IsAvailable);

public static class ShelterCatalog
{
    public static IReadOnlyList<ShelterAnimal> Animals { get; } = Array.AsReadOnly(new[]
    {
        new ShelterAnimal(1, "Milo", "Dog", "Enjoys long walks and time outdoors.", true),
        new ShelterAnimal(2, "Luna", "Cat", "Likes sunny windows and quiet corners.", false),
        new ShelterAnimal(3, "Hazel", "Rabbit", "Curious, gentle, and happiest with room to hop.", true)
    });

    public static ShelterAnimal? Find(int id) => Animals.FirstOrDefault(animal => animal.Id == id);
}
