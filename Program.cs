using Microsoft.EntityFrameworkCore;
using Password_Security_Analyzer.Models;

var builder = WebApplication.CreateBuilder(args);

/// --------------------
/// MVC Services
/// --------------------
builder.Services.AddControllersWithViews();

/// --------------------
/// Database (SQL Server)
/// --------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

var app = builder.Build();

/// --------------------
/// Middleware Pipeline
/// --------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

/// --------------------
/// Routes
/// --------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Welcome}/{id?}");

app.Run();