# Introduction

This repository provides tools for running ASP.NET Core services locally in isolation. Targets .NET 10.

# Getting Started

- `ServicesTestFramework.WebAppTools` contains extension classes that help start and configure services for local execution.
- `ServicesTestFramework.DatabaseContainers` contains classes for starting Docker containers with a database and applying migrations to it.

## WebAppTools

`TEntryPoint` is any public type in the service's assembly. For minimal hosting, expose the generated `Program` class by adding `public partial class Program;` to `Program.cs`.

Example
```
var factory = new WebApplicationBuilder<Program>()
    .Swap<IPricingApiClient>(MockPricingApi.Object)
    .Swap<IVehicleCommonInfrastructure, TestVehicleCommonInfrastructure>()
    .AddConfiguration("appsettings.tests.json", optional: true, reloadOnChange: false)
    .AddConfiguration("DbConnectionString", connectionString)
    .AddMockAuthentication()
    .Build();
```

### Swap

`Swap<TService>(TService implementationInstance)`

`Swap<TService, TImplementation>()`

`Swap<TService>(Func<IServiceProvider, TService> implementationFactory)`

### SwapDbContext

Used with Entity Framework.

`SwapDbContext<TContext>(Action<DbContextOptionsBuilder> dbContextConfiguration)`

Replaces the `DbContext` with a provided configuration.

`SwapDbContextWithInMemoryDatabase<TContext>(string databaseName = null)`

Replaces the `DbContext` with an in-memory database. 
This approach is not recommended. For reliable tests, they should be executed against the same database type and version as the production environment.

### AddConfiguration

`AddConfiguration(string path, bool optional = false, bool reloadOnChange = false)`

`AddConfiguration(string key, string value)`

`AddConfiguration(Dictionary<string, string> configCollection)`

### ConfigureLogging

`ConfigureLogging(Action<ILoggingBuilder> loggingConfiguration)`

### AddFakeLogging

`AddFakeLogging()`

`AddFakeLogging(Action<FakeLogCollectorOptions> configureCollector)`

Captures the service's log records in memory (`Microsoft.Extensions.Diagnostics.Testing`). Works with any test framework.

Example
```
var factory = new WebApplicationBuilder<Program>()
    .AddFakeLogging(options => options.OutputSink = Console.WriteLine)
    .Build();

// ... call the service ...

var logs = factory.Services.GetFakeLogCollector();
logs.GetSnapshot().Should().Contain(r => r.Level == LogLevel.Error);
```

### AddMockAuthentication

`AddMockAuthentication()`

### Authentication Mock

`AddMockAuthentication()` replaces the existing authentication scheme with a mock one.
To mock claims use `FakeToken` class.

Example
```
var token = FakeToken.WithClaim("customClaim").AndClaim("additionalClaim", "42").AndJwtId();
var response = await Client.GetSomething(request, token);
```
Becuase mock uses the `Bearer` scheme, it will not work with controllers like this
```
    [HttpGet("status")]
    [Authorize(CookieAuthenticationDefaults.AuthenticationScheme)]
    public ActionResult<string> GetStatus()
    {
        ...
    }
```

Check tests for usage examples.

# Tests

To execute tests you need to have docker installed and running. Not all of the tests require docker but some do.

`ServicesTestFramework.DatabaseContainers.Tests` needs Docker running with Linux containers. `ServicesTestFramework.WebAppTools.Tests` does not need Docker.

Run all tests:
```
dotnet test
```

Run the tests of one class:
```
dotnet run --project tests/ServicesTestFramework.WebAppTools.Tests -- --treenode-filter "/*/*/ConfigureServicesExtensionsTests/*"
```

# Known Issues

The project containing the tests must have a **direct dependency** on `Microsoft.AspNetCore.Mvc.Testing`, despite the fact that there will be a transitive dependency from `ServicesTestFramework.WebAppTools`.