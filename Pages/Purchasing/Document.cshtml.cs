using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Purchasing;
[Authorize(Roles = "Head,Manager")]
public sealed class DocumentModel(PurchasingService service) : Screen
{
    public PoDocument Data { get; private set; } = null!;
    public Po Order { get; private set; } = null!;
    public async Task OnGetAsync(int id) { Data = await service.Document(id); Order = (await service.Orders()).First(x => x.PurchaseOrderId == id); }
}
