using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Deliveries;
[Authorize(Roles = "Manager,Head")]
public sealed class IndexModel(DeliveryService service) : Screen
{
    public List<Delivery> Rows { get; private set; } = [];
    public async Task OnGetAsync(string? status, string? search, DateTime? from, DateTime? to) => Rows = await service.List(status, search, from, to);
}
