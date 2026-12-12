using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Entities;

namespace WebApplication1.Data
{
    // IDataProtectionKeyContext: de sleutels voor de login- en CSRF-cookies worden in deze database bewaard.
    public class PortfolioDBContext : IdentityDbContext<IdentityUser>, IDataProtectionKeyContext
    {
        public PortfolioDBContext(DbContextOptions<PortfolioDBContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Blogpost> Blogposts { get; set; }
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;
    }
}
