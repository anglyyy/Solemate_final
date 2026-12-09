using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Solemate.Web.Pages;
public sealed class LoginModel(Services.AccountService accounts, ILogger<LoginModel> log) : PageModel
{
    [BindProperty] public string Username { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    public async Task<IActionResult> OnPostAsync(string? returnUrl)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(Username) || string.IsNullOrEmpty(Password))
        {
            ModelState.AddModelError("", "Enter your username and password.");
            return Page();
        }
        try
        {
            var principal = await accounts.Login(Username, Password);
            if (principal != null)
            {
                await HttpContext.SignInAsync(principal);
                return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
            }
            ModelState.AddModelError("", "Invalid username or password.");
        }
        catch (SqlException ex)
        {
            log.LogWarning("Login database error {Number}", ex.Number);
            ModelState.AddModelError("", "Sign-in could not be completed. Check the database connection and setup.");
        }
        return Page();
    }
}
