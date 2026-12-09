using Microsoft.AspNetCore.Mvc;
using Solemate.Web.Services;
namespace Solemate.Web.Pages.Requests;
public sealed class DetailModel(RequisitionService service) : Screen
{
    public ReqDetails Data { get; private set; } = null!;
    public async Task OnGetAsync(int id) => Data = await service.Details(id);
    [Permit(Roles.Head)] public Task<IActionResult> OnPostReviewAsync(int id, List<Decision> decisions) => Change(() => service.Review(id, decisions), $"/Requests/Detail/{id}");
    [Permit(Roles.Cashier, Roles.Manager)] public Task<IActionResult> OnPostCancelAsync(int id) => Change(() => service.Cancel(id), $"/Requests/Detail/{id}");
}
