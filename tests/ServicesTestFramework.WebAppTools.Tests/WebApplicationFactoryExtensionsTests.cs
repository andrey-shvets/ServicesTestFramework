using System.Net;
using ServicesTestFramework.WebAppTools.Extensions;
using ServicesTestFramework.WebAppTools.Tests.Controllers;

namespace ServicesTestFramework.WebAppTools.Tests;

public class WebApplicationFactoryExtensionsTests : BaseTest
{
    private WebApplicationBuilder<Program> WebAppBuilder { get; } = new WebApplicationBuilder<Program>();

    [Test]
    public async Task WithWebHostConfiguration_CreatesWorkingServiceThatCanBeAccessedThroughHttpClient()
    {
        var client = WebAppBuilder
            .CreateClient();

        var firstClient = client.ClientFor<IFirstController>();
        var secondClient = client.ClientFor<ISecondController>();

        var firstResponse = await firstClient.Health();
        var secondResponse = await secondClient.Health();

        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        secondResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Test]
    public async Task WithWebHostConfiguration_AllowsToAddAppConfigurationSources()
    {
        Environment.SetEnvironmentVariable("TestOptions:TestKey", "valueFromEnvironmentShouldBeOverriden");
        Environment.SetEnvironmentVariable("TestOptions:EnvironmentTestKey", "value");

        var client = WebAppBuilder
            .AddConfiguration("appsettings.test.json")
            .AddConfiguration("InMemoryConfig", "inMemoryValue")
            .CreateClient();

        var secondClient = client.ClientFor<ISecondController>();

        var configValue = await secondClient.GetConfigValue("TestOptions:TestKey");
        var environmentConfigValue = await secondClient.GetConfigValue("TestOptions:EnvironmentTestKey");
        var inMemoryConfigValue = await secondClient.GetConfigValue("InMemoryConfig");

        configValue.Should().Be("valueFromJson");
        environmentConfigValue.Should().Be("value");
        inMemoryConfigValue.Should().Be("inMemoryValue");
    }
}
