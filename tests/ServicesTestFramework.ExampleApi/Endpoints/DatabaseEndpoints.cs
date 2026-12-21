using ServicesTestFramework.ExampleApi.Repositories.Interfaces;

namespace ServicesTestFramework.ExampleApi.Endpoints;

public static class DatabaseEndpoints
{
    public static void MapDatabaseEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/database");

        group.MapGet("/getFirstTableCount", (ITestDao dao) => dao.CountFirst());
        group.MapGet("/getSecondTableCount", (ITestDao dao) => dao.CountSecond());
        group.MapGet("/getThirdTableCount", (ITestDao dao) => dao.CountThird());
        group.MapGet("/getHotfixTableCount", (ITestDao dao) => dao.CountHotfix());

        group.MapGet("/health", () => Results.Ok());
    }
}
