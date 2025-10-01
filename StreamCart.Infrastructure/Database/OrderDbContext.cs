using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Entities;

namespace StreamCart.Infrastructure.Database
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
        {
        }

        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.OrderId);
                entity.HasMany(o => o.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(i => i.ProductId);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.TotalAmount)
                      .HasPrecision(18, 2); 
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(i => i.Price)
                      .HasPrecision(18, 2); 
            });
        }
    }
}
