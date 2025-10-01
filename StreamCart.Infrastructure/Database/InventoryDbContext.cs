using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Entities.StreamCart.Core.Entities;

namespace StreamCart.Infrastructure.Database
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
        {
        }

        public DbSet<InventoryItem> InventoryItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.HasKey(i => i.Id);
                entity.Property(i => i.ProductId).IsRequired();
            });
        }
    }
}
