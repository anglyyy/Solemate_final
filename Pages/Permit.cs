using System.Reflection;
using Microsoft.AspNetCore.Mvc.Filters;
using Solemate.Web.Services;
namespace Solemate.Web.Pages;
[AttributeUsage(AttributeTargets.Method)]
public sealed class PermitAttribute(params string[] roles) : Attribute { public string[] Roles { get; } = roles; }
public abstract class GuardedPage : Microsoft.AspNetCore.Mvc.RazorPages.PageModel
{
    public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        var policy = context.HandlerMethod?.MethodInfo.GetCustomAttribute<PermitAttribute>();
        if (policy != null) HttpContext.RequestServices.GetRequiredService<Actor>().Require(policy.Roles);
    }
}
