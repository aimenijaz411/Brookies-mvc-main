using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Brookies.Data;
using Brookies.Interfaces;
using Brookies.Repositories;
using Brookies.Models.Interfaces;
using Brookies.Models.Repositories;
using Brookies.Hubs;
using Brookies.Models;
using System.Security.Claims; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() 
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminAccessPolicy", policy =>
        policy.RequireClaim("CanAccessAdmin", "true"));
});

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

//Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string adminRole = "Admin";
    string adminEmail = "admin@brookies.com";
    string adminPassword = "Admin@123"; 

  
    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        await roleManager.CreateAsync(new IdentityRole(adminRole));
    }

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true 
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {            await userManager.AddToRoleAsync(adminUser, adminRole);

            await userManager.AddClaimAsync(adminUser, new Claim("CanAccessAdmin", "true"));
        }
    }
    else
    {

        var claims = await userManager.GetClaimsAsync(adminUser);
        if (!claims.Any(c => c.Type == "CanAccessAdmin" && c.Value == "true"))
        {
            await userManager.AddClaimAsync(adminUser, new Claim("CanAccessAdmin", "true"));
        }


        var roles = await userManager.GetRolesAsync(adminUser);
        if (!roles.Contains(adminRole))
        {
            await userManager.AddToRoleAsync(adminUser, adminRole);
        }
    }

}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

//Session Middleware
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.MapHub<NotificationHub>("/notificationHub");

app.Run();
