using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Purchasing;
[Authorize(Roles = "Head,Manager")]
public sealed class IndexModel(PurchasingService service) : Screen
{
    public List<Pr> Rows { get; private set; } = [];
    public List<PrItem>? Items { get; private set; }
    public async Task OnGetAsync(int? id) { Rows = await service.Requests(); if (id.HasValue) Items = await service.Items(id.Value); }
    [Permit(Roles.Head)] public Task<IActionResult> OnPostBudgetAsync(int id, bool approve, string? reason) => Change(() => service.Budget(id, approve, reason), "/Purchasing");
}
