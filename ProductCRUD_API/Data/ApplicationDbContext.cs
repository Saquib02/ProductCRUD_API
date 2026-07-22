using Microsoft.EntityFrameworkCore;
using ProductCRUD_API.Domain.Entities;

namespace ProductCRUD_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Item> Items { get; set; }
    }
}
