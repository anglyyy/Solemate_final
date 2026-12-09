using Solemate.Web.Services;
namespace Solemate.Web.Pages;

public sealed class IndexModel(RequisitionService service) : Screen
{
    public List<ReqRow> All { get; private set; } = [];
    public List<ReqRow> Rows { get; private set; } = [];
    public ReqDetails? Current { get; private set; }
    public string Status { get; private set; } = "";
    public async Task OnGetAsync(string? status, int? selected)
    {
        Status = status ?? (User.IsInRole(Roles.Head) ? "Pending" : "All");
        All = await service.List("All");
        Rows = await service.List(Status);
        var row = Rows.Find(r => r.RequisitionId == selected) ?? Rows.FirstOrDefault();
        if (row != null) Current = await service.Details(row.RequisitionId);
    }
    public int Total(string status) => All.Count(r => r.Status == status);
}