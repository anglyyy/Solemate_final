using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages;
public sealed class SalesModel(SalesService service) : Screen
{
    public List<Sale> Sales { get; private set; } = [];
    public ReqEditor? Cart { get; private set; }
    public List<SaleItem>? Lines { get; private set; }
    public async Task OnGetAsync(int? id)
    {
        Sales = await service.Recent();
        if (id.HasValue) Lines = await service.Items(id.Value);
        if (User.IsInRole(Roles.Cashier)) Cart = new(await service.Catalog(), [], "");
    }
    [Permit(Roles.Cashier)] public Task<IActionResult> OnPostAsync(List<CartItem> items, string? remarks) => Change(() => service.Sell(items, remarks), "/Sales");
}
