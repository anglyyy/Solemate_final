using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Requests;
[Authorize(Roles = "Cashier,Manager")]
public sealed class EditModel(RequisitionService service) : Screen
{
    public ReqEditor Data { get; private set; } = null!;
    public async Task OnGetAsync(int? id) => Data = await service.Editor(id);
    public Task<IActionResult> OnPostAsync(int? id, List<CartItem> items, string? remarks) =>
        Change(() => service.Submit(id, items, remarks), "/");
}
