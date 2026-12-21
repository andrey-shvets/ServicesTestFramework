using ServicesTestFramework.DatabaseContainers.Docker;

namespace ServicesTestFramework.DatabaseContainers.Tests.ContainerTests;

public class DockerHelperTests
{
    private const string DatabaseName = "testdb";
    private const string UserName = "testUser";
    private const string Password = "123456789";

    [Test]
    public async Task GetMysqlPortForContainer_ReturnsPortOfMysqlDatabase_RunningInTheSpecifiedContainer()
    {
        var containerName = $"testContainer_{DateTime.Now.Ticks}";
        var testContainer = await new MySqlContainerBuilder()
            .SetDatabaseConfiguration(DatabaseName, UserName, Password)
            .SetContainerName(containerName)
            .StartContainer();

        var testContainerConnectionString = testContainer.Connection.ConnectionString;

        var mysqlPort = await DockerTools.GetMysqlPortForContainerAsync(containerName);
        testContainerConnectionString.Should().Contain($"Port={mysqlPort}");

        var containerNameWithoutFirstCharacter = containerName.Remove(0, 1);
        await Assert.ThrowsAsync<InvalidOperationException>(() => DockerTools.GetMysqlPortForContainerAsync(containerNameWithoutFirstCharacter));

        var containerNameWithoutLastCharacter = containerName.Remove(containerName.Length - 1, 1);
        await Assert.ThrowsAsync<InvalidOperationException>(() => DockerTools.GetMysqlPortForContainerAsync(containerNameWithoutLastCharacter));
    }

    [Test]
    public async Task GetMysqlPortForContainerByRegex_ReturnsPortOfMysqlDatabase_RunningInTheSpecifiedContainer()
    {
        // Tests run in parallel and other containers stay alive, so both patterns must match only this test's container.
        var uniqueId = Guid.NewGuid().ToString("N");
        var containerName = $"regex{uniqueId}_{DateTime.Now.Ticks}";
        var testContainer = await new MySqlContainerBuilder()
            .SetDatabaseConfiguration(DatabaseName, UserName, Password)
            .SetContainerName(containerName)
            .StartContainer();

        var testContainerConnectionString = testContainer.Connection.ConnectionString;

        var containerNamePrefixPattern = $"^regex{uniqueId}";
        var prefixPort = await DockerTools.GetMysqlPortForContainerByRegexAsync(containerNamePrefixPattern);
        testContainerConnectionString.Should().Contain($"Port={prefixPort}");

        var containerNameEndPattern = $@"{uniqueId}_\d+$";
        var endPort = await DockerTools.GetMysqlPortForContainerByRegexAsync(containerNameEndPattern);
        testContainerConnectionString.Should().Contain($"Port={endPort}");

        var nonExistentContainerPattern = @"x_testContainer";
        await Assert.ThrowsAsync<InvalidOperationException>(() => DockerTools.GetMysqlPortForContainerByRegexAsync(nonExistentContainerPattern));
    }

    [Test]
    public async Task RemoveContainerIfExists_StopsSpecifiedContainer()
    {
        var containerName = $"testStopContainer_{DateTime.Now.Ticks}";
        _ = await new MySqlContainerBuilder()
            .SetDatabaseConfiguration(DatabaseName, UserName, Password)
            .SetContainerName(containerName)
            .StartContainer();

        (await DockerTools.ContainerExistsAsync(containerName)).Should().BeTrue();
        await DockerTools.RemoveContainerIfExistsAsync(containerName);
        (await DockerTools.ContainerExistsAsync(containerName)).Should().BeFalse();

        await DockerTools.RemoveContainerIfExistsAsync(containerName);
    }

    [Test]
    public async Task ContainerIsReusable_ReturnsTrueForRunningContainer()
    {
        var containerName = $"testReusableContainer_{DateTime.Now.Ticks}";
        _ = await new MySqlContainerBuilder()
            .SetDatabaseConfiguration(DatabaseName, UserName, Password)
            .SetContainerName(containerName)
            .StartContainer();

        (await DockerTools.ContainerIsReusableAsync(containerName)).Should().BeTrue();

        await DockerHostTools.StopContainerAsync(containerName);

        (await DockerTools.ContainerExistsAsync(containerName)).Should().BeTrue();
        (await DockerTools.ContainerIsReusableAsync(containerName)).Should().BeFalse();

        await DockerTools.RemoveContainerIfExistsAsync(containerName);
        (await DockerTools.ContainerIsReusableAsync(containerName)).Should().BeFalse();
    }
}
