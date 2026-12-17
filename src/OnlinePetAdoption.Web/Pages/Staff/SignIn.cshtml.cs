using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OnlinePetAdoption.Web.Adoptions;

namespace OnlinePetAdoption.Web.Pages.Staff;

public sealed class SignInModel(StaffAccounts accounts) : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Enter your staff ID.")]
    [StringLength(64, ErrorMessage = "Use at most 64 characters.")]
    public string StaffId { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Enter your access code.")]
    [StringLength(128, ErrorMessage = "Use at most 128 characters.")]
    public string AccessCode { get; set; } = string.Empty;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!accounts.IsValid(StaffId, AccessCode))
        {
            ModelState.AddModelError(string.Empty, "The staff ID or access code is incorrect.");
            return Page();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, StaffId), new Claim(ClaimTypes.Role, StaffAccounts.Role)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToPage("/Staff/Index");
    }
}
