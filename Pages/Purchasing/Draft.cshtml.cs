using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Purchasing;
[Authorize(Roles = "Head")]
public sealed class DraftModel(PurchasingService service) : Screen
{
    public Draft Data { get; private set; } = null!;
    public int[] Ids { get; private set; } = [];
    public int SupplierId { get; private set; }
    public async Task<IActionResult> OnGetAsync(int[] ids, int supplierId)
    {
        try { Data = await service.Prepare(ids, supplierId); Ids = ids; SupplierId = supplierId; return Page(); }
        catch (RuleException e) { TempData["Error"] = e.Message; return Redirect("/Purchasing"); }
    }
    public Task<IActionResult> OnPostAsync(int[] ids, int supplierId, List<OrderQty> lines) => Change(() => service.Create(ids, supplierId, lines), "/Purchasing/Orders");
}
