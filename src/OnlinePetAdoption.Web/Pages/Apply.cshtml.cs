using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Web.Pages;

public sealed class ApplyModel(AdoptionApplicationService service) : PageModel
{
    public ShelterAnimal Animal { get; private set; } = null!;

    [BindProperty]
    [Required(ErrorMessage = "Enter an applicant ID.")]
    [StringLength(64, ErrorMessage = "Use at most 64 characters.")]
    public string ApplicantId { get; set; } = string.Empty;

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
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var application = service.Submit(new AdoptionAnimal(animal.Id, animal.IsAvailable), ApplicantId.Trim());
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
