using Microsoft.AspNetCore.Identity;
using Museum.Infrastructure.Models;

namespace Museum.REST;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { Roles.Visitor, Roles.Curator, Roles.Admin })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (email == null || password == null)
            return;

        var userManager = services.GetRequiredService<UserManager<User>>();
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var admin = new User { UserName = email, Email = email };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}
