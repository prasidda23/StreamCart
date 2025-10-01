using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using StreamCart.Infrastructure.Database.DatabaseContextFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamCart.Infrastructure.Database.DesignFactory
{
    public class OrderDbContextDesignTimeFactory : IDesignTimeDbContextFactory<OrderDbContext>
    {
        public OrderDbContext CreateDbContext(string[] args)
        {
            var factory = new DatabaseContextFactory<OrderDbContext>(
                options => new OrderDbContext(options),
                optionsBuilder => optionsBuilder.UseSqlServer(
                    "Server=localhost,1433;Database=OrderDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;Trusted_Connection=False")
            );

            return factory.CreateDbContext();
        }
    }
}
