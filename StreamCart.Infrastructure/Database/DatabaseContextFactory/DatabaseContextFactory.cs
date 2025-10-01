using Microsoft.EntityFrameworkCore;

namespace StreamCart.Infrastructure.Database.DatabaseContextFactory
{
    public class DatabaseContextFactory<T> where T : DbContext
    {
        private readonly Func<DbContextOptions<T>, T> _options;
        private readonly Action<DbContextOptionsBuilder> _configureDbContext;

        public DatabaseContextFactory(Func<DbContextOptions<T>, T> options, Action<DbContextOptionsBuilder> configureDbContext)
        {
            _options = options;
            _configureDbContext = configureDbContext;
        }

        public T CreateDbContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<T>();
            _configureDbContext(optionsBuilder);
            return _options(optionsBuilder.Options);
        }

    }
}
