using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Data
{
    public static class UserSeeder
    {
        public static async Task SeedGebruikersAsync(IServiceProvider services, IConfiguration config)
        {
            UserManager<IdentityUser> userManager =
                services.GetRequiredService<UserManager<IdentityUser>>();

            await MaakGebruikerAsync(userManager,
                config["Seed:AdminEmail"], config["Seed:AdminPassword"], "Admin");

            await MaakGebruikerAsync(userManager,
                config["Seed:EditorEmail"], config["Seed:EditorPassword"], "Editor");
        }

        private static async Task MaakGebruikerAsync(UserManager<IdentityUser> userManager,
            string? email, string? wachtwoord, string rol)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(wachtwoord))
            {
                return;
            }

            if (await userManager.FindByEmailAsync(email) != null)
            {
                return;
            }

            IdentityUser gebruiker = new IdentityUser { UserName = email, Email = email };
            IdentityResult resultaat = await userManager.CreateAsync(gebruiker, wachtwoord);

            if (resultaat.Succeeded)
            {
                await userManager.AddToRoleAsync(gebruiker, rol);
            }
        }
    }
}