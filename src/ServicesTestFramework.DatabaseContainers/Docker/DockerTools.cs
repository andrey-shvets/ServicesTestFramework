using Docker.DotNet.Models;

namespace ServicesTestFramework.DatabaseContainers.Docker;

public static class DockerTools
{
    private const ushort MySqlPort = 3306;

    /// <summary>
    /// Stops and removes container with the name specified by <paramref name="containerName"/> if it exists.
    /// </summary>
    /// <param name="containerName">Container name.</param>
    public static async Task RemoveContainerIfExistsAsync(string containerName)
    {
        var container = await DockerHostTools.GetContainerAsync(containerName).ConfigureAwait(false);

        if (container is null)
            return;

        await DockerHostTools.RemoveContainerAsync(container.ID).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks if container exists.
    /// </summary>
    /// <param name="containerName">Container name.</param>
    /// <returns>True if container specified by <paramref name="containerName"/> exists (in any state), otherwise false.</returns>
    public static async Task<bool> ContainerExistsAsync(string containerName)
    {
        var container = await DockerHostTools.GetContainerAsync(containerName).ConfigureAwait(false);

        return container is not null;
    }

    /// <summary>
    /// Checks if container exists and is running. Stopped containers are not considered reusable.
    /// </summary>
    /// <param name="containerName">Container name.</param>
    /// <returns>True if container specified by <paramref name="containerName"/> is running.</returns>
    public static async Task<bool> ContainerIsReusableAsync(string containerName)
    {
        var container = await DockerHostTools.GetContainerAsync(containerName).ConfigureAwait(false);

        return container is not null && string.Equals(container.State, "running", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Returns the host port mapped to MySQL port 3306 of the container with the specified name.
    /// </summary>
    public static async Task<int> GetMysqlPortForContainerAsync(string containerName)
    {
        var container = await DockerHostTools.GetContainerAsync(containerName).ConfigureAwait(false);

        return GetMysqlPort(container, containerName);
    }

    /// <summary>
    /// Returns the host port mapped to MySQL port 3306 of the first container whose name matches <paramref name="pattern"/>.
    /// </summary>
    public static async Task<int> GetMysqlPortForContainerByRegexAsync(string pattern)
    {
        var container = await DockerHostTools.GetContainerByRegexAsync(pattern).ConfigureAwait(false);

        return GetMysqlPort(container, pattern);
    }

    private static int GetMysqlPort(ContainerListResponse container, string nameOrPattern)
    {
        if (container is null)
            throw new InvalidOperationException($"Couldn't find container with the name like '{nameOrPattern}', please check if it is running");

        var port = container.Ports?.FirstOrDefault(p => p.PrivatePort == MySqlPort && p.Type == "tcp" && p.PublicPort is > 0);

        if (port is null)
        {
            var name = DockerHostTools.ContainerNames(container).FirstOrDefault();
            throw new InvalidOperationException($"Couldn't find open '{MySqlPort}/tcp' port in the container '{name}', please check if mysql is running in the container.");
        }

        return port.PublicPort.Value;
    }
}
