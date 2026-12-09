using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Deliveries;
[Authorize(Roles = "Manager,Head")]
public sealed class ReportModel(DeliveryService service) : Screen
{
    public ReportDocument Data { get; private set; } = null!;
    public async Task OnGetAsync(string reference) => Data = await service.Report(reference);
}
