using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data
{
    public static class IdentitySeeder
    {
        public static readonly string[] Roles = { "Admin", "Customer" };

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");

            // Applique les migrations Identity si l'on a oublié "dotnet ef database update"
            await sp.GetRequiredService<AppIdentityDbContext>().Database.MigrateAsync();

            var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
            var config = sp.GetRequiredService<IConfiguration>();

            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Le mot de passe vient des User Secrets (dev) ou d'une variable d'environnement
            // (AdminSeed__Password). Jamais du code source ni d'un appsettings versionné.
            var email = config["AdminSeed:Email"] ?? "admin@cinema.com";
            var password = config["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("AdminSeed:Password absent : compte admin non créé. " +
                                  "Lancez : dotnet user-secrets set \"AdminSeed:Password\" \"<mot de passe>\"");
                return;
            }

            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    City = "Tunis"
                };
                var created = await userManager.CreateAsync(admin, password);
                if (!created.Succeeded)
                {
                    logger.LogError("Création de l'admin impossible : {Errors}",
                        string.Join("; ", created.Errors.Select(e => e.Description)));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
