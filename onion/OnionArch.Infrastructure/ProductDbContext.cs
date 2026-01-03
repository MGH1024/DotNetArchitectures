using Microsoft.EntityFrameworkCore;
using OnionArch.Domain;

namespace OnionArch.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Order> Orders { get; set; }
    }
}
