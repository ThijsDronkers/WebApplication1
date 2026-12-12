using WebApplication1;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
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
            // Lokaal: LocalDB. In GitHub Actions (Linux) bestaat LocalDB niet;
            // daar zet de workflow TEST_CONNECTION_STRING naar een SQL Server-container.
            string connectie = Environment.GetEnvironmentVariable("TEST_CONNECTION_STRING")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=PortfolioDb_Test;Trusted_Connection=True;TrustServerCertificate=True";
            // UseSetting werkt al vóórdat Program.cs de connectionstring leest.
            builder.UseSetting("ConnectionStrings:DefaultConnection", connectie);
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

        // Een client die cookies bewaart en bij POST/PUT/DELETE automatisch een CSRF-token meestuurt.
        // HTTPS omdat de cookies buiten Development het Secure-vlag hebben.
        public HttpClient CreateApiClient()
        {
            HttpClient client = CreateDefaultClient(new Uri("https://localhost"),
                new CsrfHandler(), new CookieContainerHandler());
            return client;
        }

        public async Task<HttpClient> CreateClientAsRoleAsync(string role)
        {
            HttpClient client = CreateApiClient();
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