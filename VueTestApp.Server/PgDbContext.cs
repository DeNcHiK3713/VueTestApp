using Microsoft.EntityFrameworkCore;
using VueTestApp.Server.Models;

namespace VueTestApp.Server
{
    public class PgDbContext : DbContext
    {
        public PgDbContext(DbContextOptions<PgDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Loan> Loans { get; set; }
    }
}
