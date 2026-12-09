using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages;
public sealed class NotificationsModel(Notifications service) : Screen
{
    public List<Notice> Rows { get; private set; } = [];
    public async Task OnGetAsync() => Rows = await service.Mine();
    public async Task<IActionResult> OnPostReadAsync() { await service.MarkAll(); return Request.Headers.ContainsKey("X-Feed-Read") ? new JsonResult(new { count = await service.Count() }) : RedirectToPage(); }
}
