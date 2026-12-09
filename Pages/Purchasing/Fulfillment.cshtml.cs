using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Purchasing;
[Authorize(Roles = "Manager")]
public sealed class FulfillmentModel(Fulfillment service) : Screen
{
    public List<FillRow> Rows { get; private set; } = [];
    public async Task OnGetAsync() => Rows = await service.Queue();
    public Task<IActionResult> OnPostReserveAsync(int id) => Change(() => service.Reserve(id), "/Purchasing/Fulfillment");
    public Task<IActionResult> OnPostReleaseAsync(int id) => Change(() => service.Release(id), "/Purchasing/Fulfillment");
}
