using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Web.Pages;

public sealed class ApplyModel(AdoptionApplicationService service) : PageModel
{
    public const int MaxApplicantIdLength = 64;

    private string applicantId = string.Empty;

    public ShelterAnimal Animal { get; private set; } = null!;
    public bool IsTemporarilyClosed => service.IsClosedToApplications(Animal.Id);

    // SR-03 applies to the trimmed ID, which is the ID that is stored (DEF-02).
    // The length is checked in OnPost so that the form does not get a
    // maxlength attribute that would count surrounding spaces.
    [BindProperty]
    [Required(ErrorMessage = "Enter an applicant ID.")]
    public string ApplicantId
    {
        get => applicantId;
        set => applicantId = value?.Trim() ?? string.Empty;
    }

    public IActionResult OnGet(int animalId)
    {
        var animal = ShelterCatalog.Find(animalId);
        if (animal is null)
        {
            return NotFound();
        }

        Animal = animal;
        return Page();
    }

    public IActionResult OnPost(int animalId)
    {
        var animal = ShelterCatalog.Find(animalId);
        if (animal is null)
        {
            return NotFound();
        }

        Animal = animal;
        if (ApplicantId.Length > MaxApplicantIdLength)
        {
            ModelState.AddModelError(
                nameof(ApplicantId), $"Use at most {MaxApplicantIdLength} characters.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var application = service.Submit(new AdoptionAnimal(animal.Id, animal.IsAvailable), ApplicantId);
            return RedirectToPage("/Application", new { id = application.Id });
        }
        catch (DuplicateApplicationException)
        {
            ModelState.AddModelError(
                string.Empty, $"You already have an active application for {animal.Name}.");
            Response.StatusCode = StatusCodes.Status409Conflict;
            return Page();
        }
        catch (InvalidOperationException)
        {
            Response.StatusCode = StatusCodes.Status409Conflict;
            return Page();
        }
    }
}
