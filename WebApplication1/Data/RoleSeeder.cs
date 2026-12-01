using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRollenAsync(IServiceProvider services)
        {
            RoleManager<IdentityRole> roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            string[] rollen = { "Gast", "Editor", "Admin" };

            foreach (string rol in rollen)
            {
                if (!await roleManager.RoleExistsAsync(rol)) 
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }
        }
    }
}
