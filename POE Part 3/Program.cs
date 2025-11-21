using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add MVC services
builder.Services.AddControllersWithViews();

// ✅ Enable session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Optional: session expires after 30 mins of inactivity
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ✅ Add IHttpContextAccessor (needed to access session in _Layout.cshtml)
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // ✅ Must come before MapControllerRoute

// ✅ Default route: go to the Role Selection page first
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=SelectRole}/{id?}");

app.Run();
