using Microsoft.EntityFrameworkCore;

namespace ServicesTestFramework.ExampleApi.Repositories;

public static class TestDatabaseContextExtensions
{
    /// <summary>
    /// Registers <see cref="TestDatabaseContext"/> with SQLite. Tests replace it with
    /// <c>SwapDbContext</c> or <c>SwapDbContextWithInMemoryDatabase</c>.
    /// </summary>
    public static IServiceCollection AddTestDatabaseContext(this IServiceCollection services) =>
        services.AddDbContext<TestDatabaseContext>((provider, options) =>
        {
            var connectionString = provider.GetRequiredService<IConfiguration>().GetConnectionString("TestDatabase");
            options.UseSqlite(connectionString);
        });
}
