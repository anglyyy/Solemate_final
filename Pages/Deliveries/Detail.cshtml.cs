using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Deliveries;
[Authorize(Roles = "Manager,Head")]
public sealed class DetailModel(DeliveryService service) : Screen
{
    public DeliveryDetail Data { get; private set; } = null!;
    public async Task OnGetAsync(int id) => Data = await service.Detail(id);
    [Permit(Roles.Manager)]
    public Task<IActionResult> OnPostReceiveAsync(int id, string? originalStatus, List<Inspection> lines, bool closeShort, string? remarks) =>
        Change(() => service.Receive(id, originalStatus, lines, closeShort, remarks), $"/Deliveries/Detail/{id}");
}
