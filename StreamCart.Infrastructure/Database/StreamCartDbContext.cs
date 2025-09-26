using Microsoft.EntityFrameworkCore;
using StreamCart.Core.Entities;

namespace StreamCart.Infrastructure.Database
{
    public class StreamCartDbContext : DbContext
    {
        public StreamCartDbContext(DbContextOptions<StreamCartDbContext> options) : base(options)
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
        }
    }
}
