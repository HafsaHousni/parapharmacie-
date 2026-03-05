using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using parapharmacie2._0.Models;
using parapharmacie2._0.Data;

var builder = WebApplication.CreateBuilder(args);

// ------------------- Services -------------------

// MVC
builder.Services.AddControllersWithViews();

// DbContext pour tes entités
builder.Services.AddDbContext<ParapharmacieDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<parapharmacie2_0Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<parapharmacie2_0Context>()
.AddDefaultTokenProviders();

// Session pour panier
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ------------------- Build -------------------

var app = builder.Build();

// ------------------- Middleware -------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Identity
app.UseAuthentication();
app.UseAuthorization();

// Session
app.UseSession();

// ------------------- Routes -------------------

// Default MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Identity pages (Login/Register)
app.MapRazorPages();

app.Run();
