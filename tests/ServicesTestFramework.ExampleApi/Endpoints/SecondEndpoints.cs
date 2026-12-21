using ServicesTestFramework.ExampleApi.Services.Interfaces;

namespace ServicesTestFramework.ExampleApi.Endpoints;

public static class SecondEndpoints
{
    public static void MapSecondEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/second");

        group.MapGet("/scopedServiceName", (ITestScopedService service) => service.GetServiceName());
        group.MapGet("/singletonServiceName", (ITestSingletonService service) => service.GetServiceName());
        group.MapGet("/transientServiceName", (ITestTransientService service) => service.GetServiceName());

        group.MapGet("/getConfigValue", (IConfiguration configuration, string configKey) => configuration[configKey]);

        group.MapGet("/health", () => Results.Ok());
    }
}
