using System.Security.Claims;
using ServicesTestFramework.ExampleApi.Services.Interfaces;

namespace ServicesTestFramework.ExampleApi.Endpoints;

public static class FirstEndpoints
{
    public static void MapFirstEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/first");

        group.MapGet("/userId", (ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier))
            .RequireAuthorization();

        group.MapGet("/userIdWithPolicy", (ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier))
            .RequireAuthorization("TestPolicy");

        group.MapGet("/claimByType", (ClaimsPrincipal user, string claimType) =>
        {
            var claims = user.FindAll(claimType).ToList();

            return claims.Count switch
            {
                0 => Results.NotFound($"Failed to find any claims of type {claimType}"),
                > 1 => Results.BadRequest($"{claims.Count} claims of type {claimType} were found, while only one was expected."),
                _ => Results.Text(claims[0].Value)
            };
        });

        group.MapGet("/claimsByType", (ClaimsPrincipal user, string claimType) =>
        {
            var claims = user.FindAll(claimType).Select(c => c.Value).ToList();

            return claims.Count == 0
                ? Results.NotFound($"Failed to find any claims of type {claimType}")
                : Results.Ok(claims);
        });

        group.MapGet("/scopedServiceName", (ITestScopedService service) => service.GetServiceName());
        group.MapGet("/singletonServiceName", (ITestSingletonService service) => service.GetServiceName());
        group.MapGet("/transientServiceName", (ITestTransientService service) => service.GetServiceName());
        group.MapGet("/multipleImplementationsServiceName", (IMultipleImplementationsService service) => service.GetServiceName());

        group.MapGet("/health", () => Results.Ok()).AllowAnonymous();
    }
}
