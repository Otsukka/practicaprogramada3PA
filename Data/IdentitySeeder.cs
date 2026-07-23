using ClaseEF.Models;
using Microsoft.AspNetCore.Identity;

namespace ClaseEF.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { Roles.Administrador, Roles.Cliente })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        const string adminEmail = "admin@claseef.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                NombreCompleto = "Administrador",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123$");
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "No se pudo crear el usuario administrador: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, Roles.Administrador))
        {
            await userManager.AddToRoleAsync(adminUser, Roles.Administrador);
        }
    }
}
