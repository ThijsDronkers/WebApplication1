using WebApplication1;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebApplication1.Data;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace WebApplication1.Tests
{
    public class TestApiFactory : WebApplicationFactory<Program>
    {
        // 1. Vertel de API: gebruik de TESTdatabase
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        "Server=(localdb)\\MSSQLLocalDB;Database=PortfolioDb_Test;Trusted_Connection=True;TrustServerCertificate=True"
                });
            });
        }

        // 2. Maak de testdatabase schoon klaar
        protected override IHost CreateHost(IHostBuilder builder)
        {
            IHost host = base.CreateHost(builder);

            using (var scope = host.Services.CreateScope())
            {
                PortfolioDBContext db =
                    scope.ServiceProvider.GetRequiredService<PortfolioDBContext>();

                // Veiligheidscheck: NOOIT de echte database leeggooien!
                string? connectie = db.Database.GetConnectionString();
                if (connectie == null || !connectie.Contains("_Test"))
                {
                    throw new InvalidOperationException("Tests draaien niet op de testdatabase!");
                }

                db.Database.EnsureDeleted();
                db.Database.Migrate();

                RoleSeeder.SeedRollenAsync(scope.ServiceProvider).GetAwaiter().GetResult();
            }

            return host;
        }

        public async Task<HttpClient> CreateClientAsRoleAsync(string role)
        {
            HttpClient client = CreateClient();
            string email = $"{role.ToLowerInvariant()}-{Guid.NewGuid():N}@test.nl";
            string password = "Test123!Aa";

            using (IServiceScope scope = Services.CreateScope())
            {
                UserManager<IdentityUser> userManager =
                    scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

                IdentityUser user = new IdentityUser
                {
                    UserName = email,
                    Email = email
                };

                IdentityResult result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
                }

                await userManager.AddToRoleAsync(user, role);
            }

            HttpResponseMessage response = await client.PostAsJsonAsync("/api/auth/login", new
            {
                Email = email,
                Password = password
            });

            response.EnsureSuccessStatusCode();
            return client;
        }
    }
}