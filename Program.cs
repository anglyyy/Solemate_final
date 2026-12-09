using Microsoft.AspNetCore.Authentication.Cookies;
using Solemate.Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/");
    o.Conventions.AllowAnonymousToPage("/Login");
    o.Conventions.AllowAnonymousToPage("/Status");
}).AddMvcOptions(o => o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<Database>();
builder.Services.AddScoped<Actor>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o =>
{
    o.LoginPath = "/Login";
    o.Cookie.Name = "Solemate.Session";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
    o.Events.OnValidatePrincipal = async ctx =>
    {
        if (ctx.Request.Path == "/Status") return;
        if (!await ctx.HttpContext.RequestServices.GetRequiredService<AccountService>().StillValid(ctx.Principal!))
            ctx.RejectPrincipal();
    };
});
builder.Services.AddAuthorization();
builder.Services.AddHostedService<StartupCheck>();
builder.Services.AddScoped<RequisitionService>();
builder.Services.AddScoped<Notifications>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<SalesService>();
builder.Services.AddScoped<PurchasingService>();
builder.Services.AddScoped<SupplierService>();
builder.Services.AddScoped<Fulfillment>();
builder.Services.AddScoped<DeliveryService>();
var app = builder.Build();
app.UseExceptionHandler("/Status?code=500");
app.UseStatusCodePagesWithReExecute("/Status", "?code={0}");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (ForbiddenException) when (!ctx.Response.HasStarted) { ctx.Response.StatusCode = 403; }
    catch (MissingException) when (!ctx.Response.HasStarted) { ctx.Response.StatusCode = 404; }
});
app.MapRazorPages();
app.Run();
