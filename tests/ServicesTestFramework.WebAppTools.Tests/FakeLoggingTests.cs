using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServicesTestFramework.WebAppTools.Extensions;

namespace ServicesTestFramework.WebAppTools.Tests;

public class FakeLoggingTests : BaseTest
{
    [Test]
    public void AddFakeLogging_CollectsRecordsLoggedByWebApp()
    {
        var factory = new WebApplicationBuilder<Program>()
            .AddFakeLogging()
            .Build();

        var logger = factory.Services.GetRequiredService<ILogger<FakeLoggingTests>>();
        logger.LogWarning("Test message {Value}", 42);

        var logs = factory.Services.GetFakeLogCollector();

        logs.GetSnapshot().Should().ContainSingle(r => r.Message == "Test message 42" && r.Level == LogLevel.Warning);
    }

    [Test]
    public void AddFakeLogging_WritesRecordsToOutputSink()
    {
        var output = new List<string>();

        var factory = new WebApplicationBuilder<Program>()
            .AddFakeLogging(options => options.OutputSink = output.Add)
            .Build();

        factory.Services.GetRequiredService<ILogger<FakeLoggingTests>>().LogWarning("Sink message");

        output.Should().Contain(line => line.Contains("Sink message"));
    }
}
