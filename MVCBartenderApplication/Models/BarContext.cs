
using Microsoft.EntityFrameworkCore;

namespace MVCBartenderApplication.Models
{
    public class BarContext : DbContext
    {
        public BarContext(DbContextOptions<BarContext> options) : base(options) { }

        public DbSet<Cocktail> Cocktails { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
