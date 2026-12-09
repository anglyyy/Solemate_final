using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Purchasing;
[Authorize(Roles = "Head,Manager")]
public sealed class SuppliersModel(SupplierService service) : Screen
{
    public SupplierData Data { get; private set; } = null!;
    public int Id { get; private set; }
    public bool Prices { get; private set; }
    public async Task OnGetAsync(int id, string? tab) { Id = id; Prices = tab == "prices"; Data = await service.Data(id); }
    public Task<IActionResult> OnPostSaveAsync(int id, string? name, string? address, string? email) => Change(() => service.Save(id, name, address, email), "/Purchasing/Suppliers");
    public Task<IActionResult> OnPostTermsAsync(int id, string? country, string? terms, int days) => Change(() => service.Terms(id, country, terms, days), $"/Purchasing/Suppliers?id={id}");
    public Task<IActionResult> OnPostDeleteAsync(int id) => Change(() => service.Delete(id), "/Purchasing/Suppliers");
    [Permit(Roles.Head)] public Task<IActionResult> OnPostPriceAsync(int id, int productId, decimal cost, bool remove) => Change(() => service.Price(id, productId, cost, remove), $"/Purchasing/Suppliers?tab=prices&id={id}");
}
