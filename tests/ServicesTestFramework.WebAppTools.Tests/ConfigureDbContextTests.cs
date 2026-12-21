using System.Net;
using ServicesTestFramework.ExampleApi.Repositories;
using ServicesTestFramework.ExampleApi.Repositories.Entities;
using ServicesTestFramework.WebAppTools.Extensions;
using ServicesTestFramework.WebAppTools.Tests.Controllers;

namespace ServicesTestFramework.WebAppTools.Tests;

public class ConfigureDbContextTests : BaseTest
{
    [Test]
    public async Task Health_IsSuccessful_WithOKStatusCodeResponse()
    {
        var client = new WebApplicationBuilder<Program>()
            .SwapDbContextWithInMemoryDatabase<TestDatabaseContext>()
            .CreateClient();

        var testDatabaseClient = client.ClientFor<ITestDatabaseController>();

        var healthResponse = await testDatabaseClient.Health();

        healthResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task SwapDbContextWithInMemoryDatabase_AllowsToUseInMemoryDb()
    {
        var client = new WebApplicationBuilder<Program>()
            .SwapDbContextWithInMemoryDatabase<TestDatabaseContext>()
            .CreateClient();

        var testDatabaseClient = client.ClientFor<ITestDatabaseController>();

        var entityName = "Name";
        var entityIntValue = 42;

        var id = await testDatabaseClient.Add(entityName, entityIntValue);
        var newEntity = await testDatabaseClient.GetElement(id);

        var expected = new TestDatabaseEntity(id, entityName, entityIntValue);

        newEntity.Should().BeEquivalentTo(expected);
    }
}
