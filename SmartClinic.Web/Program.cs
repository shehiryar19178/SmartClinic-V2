using Microsoft.EntityFrameworkCore;
using SmartClinic.Api.Data;
using SmartClinic.Api.Services;
using SmartClinic.Web.Components;
using SmartClinic.Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddApplicationPart(typeof(SmartClinic.Api.Controllers.AuthController).Assembly);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHttpClient<IAITriageService, AITriageService>();

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5094")
});

builder.Services.AddScoped<AuthSessionService>();
builder.Services.AddScoped<LanguageService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await next();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Users.Any(u => u.Email == "admin@smartclinic.com"))
    {
        db.Users.Add(new SmartClinic.Shared.Models.User
        {
            FullName = "Clinical Operations Admin",
            Email = "admin@smartclinic.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = "Admin"
        });
        db.SaveChanges();
    }
}
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SmartClinic.Api.Data.AppDbContext>();
    db.Database.EnsureCreated();
    var admin = db.Users.FirstOrDefault(u => u.Email.ToLower() == "admin@smartclinic.com");
    if (admin == null)
    {
        db.Users.Add(new SmartClinic.Shared.Models.User
        {
            FullName = "Clinical Operations Admin",
            Email = "admin@smartclinic.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = "Admin"
        });
    }
    else
    {
        admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
        admin.Role = "Admin";
    }
    db.SaveChanges();
}
app.Run();
