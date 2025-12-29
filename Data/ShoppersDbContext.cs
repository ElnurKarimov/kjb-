using Microsoft.EntityFrameworkCore;
using Shoppers.Models;

namespace Shoppers.Data
{
    public class ShoppersDbContext : DbContext

    {
        public ShoppersDbContext(DbContextOptions options) : base(options)
        {
        }

      public DbSet<Products> products { get; set; }
        public DbSet<Summery> summery { get; set; }
        }
}
