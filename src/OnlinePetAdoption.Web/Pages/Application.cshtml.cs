using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Web.Pages;

public sealed class ApplicationModel(AdoptionApplicationService service) : PageModel
{
    public AdoptionApplication Application { get; private set; } = null!;
    public string AnimalName { get; private set; } = string.Empty;

    public IActionResult OnGet(Guid id)
    {
        var application = service.Find(id);
        if (application is null)
        {
            return NotFound();
        }

        Application = application;
        AnimalName = ShelterCatalog.Find(application.AnimalId)?.Name ?? $"Animal #{application.AnimalId}";
        return Page();
    }
}
