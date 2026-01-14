using Eventy.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

// Connexion à la base de données
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Ajout d'Identity avec gestion des rôles
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>() // <--- Nécessaire pour ajouter les rôles
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();

// 📌 Création automatique des rôles ET attribution du rôle Admin à un utilisateur
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    string[] roleNames = { "Admin", "User" ,"Consommateur" ,"Partenaire"};

    foreach (var roleName in roleNames)
    {
        var roleExists = await roleManager.RoleExistsAsync(roleName);
        if (!roleExists)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // 🔐 Ajout d’un utilisateur au rôle Admin (à adapter à ton admin)
    string adminEmail = "admin@admin.com"; // <-- à remplacer par l'email de ton admin
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser != null)
    {
        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    // 🔐 Ajout d’un utilisateur au rôle Consommateur (à adapter à ton admin)
    string consommateurEmail = "cons@cons.com"; // <-- à remplacer par l'email de ton admin
    var consommateurUser = await userManager.FindByEmailAsync(consommateurEmail);

    if (consommateurUser != null)
    {
        if (!await userManager.IsInRoleAsync(consommateurUser, "Consommateur"))
        {
            await userManager.AddToRoleAsync(consommateurUser, "Consommateur");
        }
    }
    // 🔐 Ajout d’un utilisateur au rôle Partenaire (à adapter à ton partner)
    string PartenaireEmail = "part@part.com"; // <-- à remplacer par l'email de ton admin
    var PartenaireUser = await userManager.FindByEmailAsync(PartenaireEmail);

    if (PartenaireUser != null)
    {
        if (!await userManager.IsInRoleAsync(PartenaireUser, "Partenaire"))
        {
            await userManager.AddToRoleAsync(PartenaireUser, "Partenaire");
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
