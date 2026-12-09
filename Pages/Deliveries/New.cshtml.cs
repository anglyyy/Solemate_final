using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Deliveries;
[Authorize(Roles = "Manager")]
public sealed class NewModel(DeliveryService service) : Screen
{
    public DeliveryEditor Data { get; private set; } = null!;
    public int ReqId { get; private set; }
    public async Task OnGetAsync(int reqId) { ReqId = reqId; Data = await service.Editor(reqId); }
    public Task<IActionResult> OnPostAsync(int reqId, int supplierId, string? supplierName, string? poRef, DateTime? expected, string? remarks, List<ShipLine> items) =>
        Change(() => service.Create(reqId, supplierId, supplierName, poRef, expected, remarks, items), "/Deliveries");
    public Task<IActionResult> OnPostSupplierAsync(string? name, string? contact, string? phone, string? email) => Change(() => service.AddSupplier(name, contact, phone, email), "/Deliveries/New");
}
