using ServicesTestFramework.ExampleApi.Repositories;
using ServicesTestFramework.ExampleApi.Repositories.Entities;

namespace ServicesTestFramework.ExampleApi.Endpoints;

/// <summary>
/// Endpoints backed by Entity Framework, used to test DbContext swapping.
/// </summary>
public static class TestDatabaseEndpoints
{
    public static void MapTestDatabaseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/testDatabase");

        group.MapPost("/add", async (TestDatabaseContext context, string name, int intData) =>
        {
            var entity = new TestDatabaseEntity(Guid.NewGuid(), name, intData);

            context.TestDatabaseData.Add(entity);
            await context.SaveChangesAsync();

            return entity.Id;
        });

        group.MapGet("/get", async (TestDatabaseContext context, Guid id) => await context.TestDatabaseData.FindAsync(id));

        group.MapGet("/health", () => Results.Ok());
    }
}
