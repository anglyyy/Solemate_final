using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Solemate.Web.Services;
namespace Solemate.Web.Pages;
public abstract class Screen : GuardedPage
{
    protected async Task<IActionResult> Change(Func<Task<string>> operation, string? destination = null)
    {
        try
        {
            if (!ModelState.IsValid) throw new RuleException("Check the entered values and try again.");
            TempData["Success"] = await operation();
        }
        catch (RuleException e) { TempData["Error"] = e.Message; }
        catch (SqlException e)
        {
            HttpContext.RequestServices.GetRequiredService<ILogger<Screen>>().LogWarning("Database operation failed with SQL error {Number}", e.Number);
            TempData["Error"] = e.Number switch
            {
                >= 50000 => e.Message,
                1205 => "Another user updated these records. Refresh and try again.",
                515 when e.Message.Contains("RequisitionItemId") => "The receipt rolled back. Verify the post-04 short-delivery repair on this database.",
                547 => "This change conflicts with existing records.",
                2627 or 2601 => "A record with that identifier already exists.",
                _ => "The database could not complete this operation. Check the current record before trying again."
            };
        }
        return LocalRedirect(destination ?? Request.Path.ToString() + Request.QueryString.ToString());
    }
}
