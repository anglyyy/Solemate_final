using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Solemate.Web.Pages;
[Microsoft.AspNetCore.Mvc.IgnoreAntiforgeryToken]
public sealed class StatusModel : PageModel
{
    public string Title { get; private set; } = "";
    public string Message { get; private set; } = "";
    public void OnPost(int code) => OnGet(code);
    public void OnGet(int code)
    {
        Response.StatusCode = code is >= 400 and <= 599 ? code : 500;
        (Title, Message) = Response.StatusCode switch
        {
            403 => ("Access denied", "Your account does not have permission for this action."),
            404 => ("Page not found", "This record or page is unavailable."),
            400 => ("Request could not be verified", "Refresh the page and try again."),
            _ => ("Workspace unavailable", "The operation could not be completed. Check the database connection and refresh.")
        };
    }
}
