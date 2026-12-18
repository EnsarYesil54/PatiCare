using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetTakip.Data;
using VetTakip.Services;
using VetTakip.Mcp;

Console.WriteLine("Klinik uygulaması başlatılıyor.");
// HTML number alanları ve jQuery ondalık sayıyı noktayla gönderir.
var culture=(System.Globalization.CultureInfo)new System.Globalization.CultureInfo("tr-TR").Clone();
culture.NumberFormat=(System.Globalization.NumberFormatInfo)System.Globalization.CultureInfo.InvariantCulture.NumberFormat.Clone();
System.Globalization.CultureInfo.DefaultThreadCurrentCulture=culture;
System.Globalization.CultureInfo.DefaultThreadCurrentUICulture=new System.Globalization.CultureInfo("tr-TR");
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=paticare-final.db;Default Timeout=15"));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o => {
    o.Password.RequiredLength=6; o.Password.RequireDigit=false; o.Password.RequireUppercase=false; o.Password.RequireNonAlphanumeric=false;
    o.User.RequireUniqueEmail=true;
}).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(o => {
    o.LoginPath="/Account/Login"; o.AccessDeniedPath="/Account/Denied";
    o.Events.OnRedirectToLogin = c => { if(c.Request.Path.StartsWithSegments("/api")) c.Response.StatusCode=401; else c.Response.Redirect(c.RedirectUri); return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = c => { if(c.Request.Path.StartsWithSegments("/api")) c.Response.StatusCode=403; else c.Response.Redirect(c.RedirectUri); return Task.CompletedTask; };
});
builder.Services.AddAuthentication().AddBearerToken("McpToken", o=>o.BearerTokenExpiration=TimeSpan.FromMinutes(30));
builder.Services.AddAuthorization(o=>o.AddPolicy("OwnerMcp", p=>p.AddAuthenticationSchemes("McpToken").RequireAuthenticatedUser().RequireRole("Uye")));
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AppointmentService>(); builder.Services.AddScoped<ClinicQueryService>();
builder.Services.AddMcpServer().WithHttpTransport(o=>o.Stateless=true).WithTools<VeterinaryTools>();
var app=builder.Build();
Console.WriteLine("Klinik veritabanı hazırlanıyor.");
using(var scope=app.Services.CreateScope()){
    await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    await SeedData.InitializeAsync(scope.ServiceProvider, app.Configuration);
}
app.UseStaticFiles(); app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllers(); app.MapMcp("/mcp").RequireAuthorization("OwnerMcp");
app.MapControllerRoute("default","{controller=Home}/{action=Index}/{id?}"); app.Run();
