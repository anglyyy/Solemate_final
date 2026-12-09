using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Purchasing;
[Authorize(Roles = "Head,Manager")]
public sealed class OrdersModel(PurchasingService service) : Screen
{
    public List<Po> Rows { get; private set; } = [];
    public async Task OnGetAsync() => Rows = await service.Orders();
    [Permit(Roles.Head)] public Task<IActionResult> OnPostSendAsync(int id) => Change(() => service.Send(id), "/Purchasing/Orders");
    [Permit(Roles.Head)] public Task<IActionResult> OnPostCancelAsync(int id) => Change(() => service.Cancel(id), "/Purchasing/Orders");
}
