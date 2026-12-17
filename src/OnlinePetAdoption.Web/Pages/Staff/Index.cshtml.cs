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
        catch (InvalidOperationException)
        {
            ErrorMessage = "This application has already been reviewed. Nothing was changed.";
            Response.StatusCode = StatusCodes.Status409Conflict;
            return Page();
        }
    }
}
