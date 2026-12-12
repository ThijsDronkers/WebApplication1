using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Services;

namespace WebApplication1
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // De connectionstring komt uit configuratie: appsettings (lokaal), .env (Docker) of een Azure-secret.
            string connectie = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection ontbreekt. Zie README.md.");

            // CSRF: elke POST, PUT en DELETE moet een geldige X-CSRF-TOKEN-header meesturen.
            // GET-verzoeken worden niet gecontroleerd. AddControllersWithViews is nodig voor dit filter.
            builder.Services.AddControllersWithViews(options =>
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<PortfolioDBContext>(options => options.UseSqlServer(connectie));
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<PortfolioDBContext>();
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<IBlogpostService, BlogpostService>();

            // Lokaal (http) mag de cookie zonder Secure; online altijd alleen via HTTPS.
            var securePolicy = builder.Environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "Portfolio.Session";
                options.Cookie.HttpOnly = true;              // JavaScript kan de cookie niet lezen
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = securePolicy;
                options.ExpireTimeSpan = TimeSpan.FromHours(2);
                // Een API stuurt geen redirect naar een loginpagina, maar een statuscode.
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
            });

            builder.Services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN";
                options.Cookie.Name = "Portfolio.Antiforgery";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = securePolicy;
            });

            // De sleutels die cookies versleutelen staan in de database.
            // Zo blijft een gebruiker ingelogd als de container wordt vervangen door een nieuwe versie.
            builder.Services.AddDataProtection()
                .SetApplicationName("Portfolio")
                .PersistKeysToDbContext<PortfolioDBContext>();

            var app = builder.Build();

            if (!app.Environment.IsEnvironment("Testing"))
            {
                using (var scope = app.Services.CreateScope())
                {
                    // Alleen in Docker Compose (lokaal) voert de API zelf de migraties uit.
                    // Online doet de GitHub Actions-workflow dat met een migratiebundle.
                    if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
                    {
                        PortfolioDBContext db = scope.ServiceProvider.GetRequiredService<PortfolioDBContext>();
                        await db.Database.MigrateAsync();
                    }

                    await RoleSeeder.SeedRollenAsync(scope.ServiceProvider);
                    await UserSeeder.SeedGebruikersAsync(scope.ServiceProvider, app.Configuration);
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
