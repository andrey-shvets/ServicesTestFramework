# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Two NuGet libraries (net10.0) for running ASP.NET Core services in isolation during tests:

- `src/ServicesTestFramework.WebAppTools`: fluent wrapper over `WebApplicationFactory` for swapping DI services, overriding configuration, and mocking JWT auth.
- `src/ServicesTestFramework.DatabaseContainers`: starts MySQL in Docker (Testcontainers) and applies SQL migrations (Evolve).

`tests/ServicesTestFramework.ExampleApi` is a sample minimal-API app used as the system under test by both test projects; tests use `WebApplicationBuilder<Program>`. It is not shipped and cannot be merged into a test project: `WebApplicationFactory` needs a separate web entry assembly, and TUnit test projects are executables with their own entry point.

## Commands

```sh
dotnet build
dotnet test        # Microsoft.Testing.Platform runner, enabled in global.json

# Single test class / test (TUnit on Microsoft.Testing.Platform; uses --treenode-filter, not --filter)
dotnet run --project tests/ServicesTestFramework.WebAppTools.Tests -- --treenode-filter "/*/*/ConfigureServicesExtensionsTests/*"
dotnet run --project tests/ServicesTestFramework.WebAppTools.Tests -- --treenode-filter "/*/*/ConfigureServicesExtensionsTests/TestMethodName"

# Coverage, as in CI (the settings path must be absolute)
dotnet test --coverage --coverage-output-format cobertura --coverage-settings "$(pwd -W)/coverage.settings.xml"
```

- `DatabaseContainers.Tests` requires Docker with the Linux engine; `WebAppTools.Tests` does not need Docker.
- There is no separate lint step. StyleCop and VS Threading analyzers are added to every project via `Directory.Build.props`, with `EnforceCodeStyleInBuild` and `AnalysisLevel=latest-Recommended`, so style violations from `.editorconfig` surface as build warnings. The build is warning-free; keep it that way.
- Shared MSBuild properties (TFM, analyzers) are in `Directory.Build.props`. Package versions are only in `Directory.Packages.props` (Central Package Management): `PackageReference` items have no `Version`. Versions float (`*`); runtime-bound Microsoft packages use `10.*` because their 11.x releases require net11.0. `Microsoft.Bcl.Cryptography` is pinned transitively to avoid a vulnerable version.
- CI is Azure DevOps (`build-and-test-pipeline.yml`, `nuget-pipeline.yml`); versioning is GitVersion trunk-based. A `+semver: minor` (etc.) commit message suffix bumps the version.

## Architecture

### WebAppTools

`WebApplicationBuilder<TEntryPoint>` (`Extensions/WebApplicationBuilder.cs`) is the central type. Each fluent call (`Swap`, `SwapDbContext`, `AddConfiguration`, `AddMockAuthentication`, `ConfigureLogging`, ...) only records a delegate; nothing runs until `Build()`/`CreateClient()`. `Build()` calls `WithWebHostBuilder` and:
- sets the content root to `AppContext.BaseDirectory`,
- applies service delegates via `ConfigureTestServices` (after the app's own `ConfigureServices`),
- layers configuration in order: `appsettings.json` → env vars → registered JSON files/delegates → in-memory key/values (last wins).

`AddFakeLogging` registers `Microsoft.Extensions.Diagnostics.Testing` fake logging; tests read records via `factory.Services.GetFakeLogCollector()`. Builder methods follow one style: overloads with required delegates, no `out` parameters.

Implicit conversions exist both ways between `WebApplicationBuilder<T>` and `WebApplicationFactory<T>`.

`Swap*` (`ConfigureServicesExtensions.cs`) throws if the service is not already registered, and preserves the original descriptor's lifetime.

`AddMockAuthentication` re-registers the `Bearer` JWT scheme with a fixed test signing key; `FakeToken` creates tokens signed with that key (`JsonWebTokenHandler`). Endpoints authorized with a non-Bearer scheme will not work with the mock.

`ExceptionInterceptor` captures the last first-chance exception; test `BaseTest` classes call `InitializeExceptionCapture()` once per assembly and print RestEase `ApiException` content after each test. HTTP clients in tests are RestEase interfaces (`client.ClientFor<IController>()`, see `tests/*/Controllers/`).

### DatabaseContainers

`MySqlContainerBuilder` → `MySqlTestContainer` (`Containers/MySqlTestContainer.cs`); default image `mysql:8.4`, which must be able to open the snapshot zips in tests. The MySQL data dir (`/var/lib/mysql`) is bind-mounted to a host folder under the working directory; an optional zip snapshot (`SetDatabaseSnapshot`) is unzipped into that folder before start, so the DB comes up pre-populated. `WithCleanup(false)` keeps the container for reuse across runs.

`DbConnection.ApplyMigrations(placeholders, locations)` (`DatabaseMigrationExtensions.cs`) creates the database if missing and runs Evolve with metadata table `__changelog`. Migration files follow Evolve naming `vX_Y_Z_NNN__description.sql`; `${Name}` placeholders in SQL are substituted (tests use `${Scenario}`).

`DockerTools` (async) uses Docker.DotNet.Enhanced with the endpoint Testcontainers resolves (`TestcontainersSettings.OS.DockerEndpointAuthConfig`) to check/remove containers and find the mapped MySQL port, enabling reuse of a running container.

### Test setup (DatabaseContainers.Tests)

`Fixtures/MySqlDatabaseFixture` is a TUnit `[Before(TestSession)]` hook that starts or reuses the container and applies migrations from the `Database/` folder (copied to output). Behavior is driven by the `TestEnvironment` section in `appsettings.tests.json` (image tag, container name, snapshot init, `RestartDatabaseContainer`). Test classes read `MySqlDatabaseFixture.Connection` and pass its connection string to the ExampleApi as `Database:ConnectionString`.

## Known issues

A test project consuming WebAppTools must reference `Microsoft.AspNetCore.Mvc.Testing` directly; the transitive reference is not sufficient.
