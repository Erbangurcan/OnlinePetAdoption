using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Web.Pages.Staff;

public sealed class IndexModel(AdoptionApplicationService service) : PageModel
{
    public IReadOnlyList<AdoptionApplication> Applications => service.GetAll();
    public string? ErrorMessage { get; private set; }

    public IActionResult OnPostApprove(Guid id) => Decide(() => service.Approve(id, CurrentReviewer));

    public IActionResult OnPostReject(Guid id) => Decide(() => service.Reject(id, CurrentReviewer));

    // CR-03: cancel a placement after a withdrawal or no-show. A reason is required.
    public IActionResult OnPostCancelPlacement(Guid id, string? reason) =>
        Enum.TryParse<CancellationReason>(reason, out var parsed) && Enum.IsDefined(parsed)
            ? Decide(() => service.CancelPlacement(id, CurrentReviewer, parsed))
            : BadRequest();

    // CR-02: temporarily close an animal to applications, or reopen it.
    public IActionResult OnPostCloseAnimal(int animalId)
    {
        var animal = ShelterCatalog.Find(animalId);
        return animal is null
            ? NotFound()
            : Decide(() => service.CloseToApplications(
                new AdoptionAnimal(animal.Id, animal.IsAvailable), CurrentReviewer));
    }

    public IActionResult OnPostReopenAnimal(int animalId) =>
        Decide(() => service.ReopenToApplications(animalId, CurrentReviewer));

    public AnimalClosure? ClosureOf(int animalId) => service.FindClosure(animalId);

    public bool IsPlaced(int animalId) => service.IsPlaced(animalId);

    public async Task<IActionResult> OnPostSignOutAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Index");
    }

    private Reviewer CurrentReviewer => new(User.Identity?.Name ?? string.Empty, User.IsInRole(StaffAccounts.Role));

    private IActionResult Decide(Action decision)
    {
        try
        {
            decision();
            return RedirectToPage();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = $"{exception.Message} Nothing was changed.";
            Response.StatusCode = StatusCodes.Status409Conflict;
            return Page();
        }
    }
}
