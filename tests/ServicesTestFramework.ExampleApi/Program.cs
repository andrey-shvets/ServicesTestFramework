using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServicesTestFramework.ExampleApi.Configuration.Options;
using ServicesTestFramework.ExampleApi.Endpoints;
using ServicesTestFramework.ExampleApi.Repositories;
using ServicesTestFramework.ExampleApi.Repositories.Interfaces;
using ServicesTestFramework.ExampleApi.Services;
using ServicesTestFramework.ExampleApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

// Configuration is bound through IOptions, so values are read when first used, after test overrides are applied.
services.Configure<JwtAuthenticationOptions>(builder.Configuration.GetSection(JwtAuthenticationOptions.SectionKey));
services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.SectionKey));

services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtAuthenticationOptions>>((options, jwtOptions) =>
    {
        var jwt = jwtOptions.Value;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecurityKey))
        };
    });

services.AddAuthorizationBuilder()
    .AddPolicy("RequireNameIdentifier", policy => policy.RequireClaim(ClaimTypes.NameIdentifier))
    .AddPolicy("TestPolicy", policy => policy.RequireClaim("TestPolicy"))
    .AddPolicy("OtherPolicy", policy => policy.RequireClaim("OtherPolicy"));

services.AddScoped<ITestScopedService, TestScopedService>();
services.AddSingleton<ITestSingletonService, TestSingletonService>();
services.AddTransient<ITestTransientService, TestTransientService>();

services.AddScoped<IMultipleImplementationsService, MultipleImplementationsService>();
services.AddScoped<IMultipleImplementationsService, MultipleImplementationsExtraService>();

services.AddScoped<ITestDao, TestDao>();
services.AddTestDatabaseContext();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapFirstEndpoints();
app.MapSecondEndpoints();
app.MapDatabaseEndpoints();
app.MapTestDatabaseEndpoints();

await app.RunAsync();

/// <summary>
/// Entry point, public so tests can use it as <c>WebApplicationFactory&lt;Program&gt;</c>.
/// </summary>
public partial class Program;
