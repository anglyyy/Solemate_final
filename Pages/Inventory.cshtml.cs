using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages;
[Authorize(Roles = "Manager,Head")]
public sealed class InventoryModel(InventoryService service) : Screen
{
    public InventoryView Data { get; private set; } = null!;
    public async Task OnGetAsync(int? id) => Data = await service.View(id);
    [Permit(Roles.Manager)] public Task<IActionResult> OnPostProductAsync(ProductEdit item) => Change(() => service.Product(item), "/Inventory");
    [Permit(Roles.Manager)] public Task<IActionResult> OnPostAdjustAsync(int id, int quantity, string? reason) => Change(() => service.Adjust(id, quantity, reason), $"/Inventory?id={id}");
    [Permit(Roles.Manager)] public Task<IActionResult> OnPostBrandAsync(int id, string? name) => Change(() => service.SaveBrand(id, name), "/Inventory");
    [Permit(Roles.Manager)] public Task<IActionResult> OnPostDeleteBrandAsync(int id) => Change(() => service.DeleteBrand(id), "/Inventory");
}
