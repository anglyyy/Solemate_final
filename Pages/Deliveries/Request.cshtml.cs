using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Deliveries;
[Authorize(Roles = "Manager,Head")]
public sealed class RequestModel(DeliveryService service) : Screen
{
    public SupplierLetter Data { get; private set; } = null!;
    public async Task OnGetAsync(int id) => Data = await service.Request(id);
    [Permit(Roles.Manager)] public Task<IActionResult> OnPostAsync(int id) => Change(() => service.LogRequest(id), $"/Deliveries/Detail/{id}");
}
