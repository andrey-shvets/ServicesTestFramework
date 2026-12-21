using System.Text.RegularExpressions;
using Docker.DotNet;
using Docker.DotNet.Models;
using DotNet.Testcontainers.Configurations;

namespace ServicesTestFramework.DatabaseContainers.Docker;

internal static class DockerHostTools
{
    /// <summary>
    /// Creates a Docker client for the same endpoint Testcontainers uses (DOCKER_HOST, Docker contexts, ~/.testcontainers.properties).
    /// </summary>
    public static IDockerClient CreateClient() =>
        TestcontainersSettings.OS.DockerEndpointAuthConfig.GetDockerClientBuilder(Guid.Empty).Build();

    public static Task<ContainerListResponse> GetContainerAsync(string containerName) =>
        GetContainerByRegexAsync($"^{Regex.Escape(containerName)}$");

    public static async Task<ContainerListResponse> GetContainerByRegexAsync(string pattern)
    {
        using var client = CreateClient();

        var containers = await client.Containers.ListContainersAsync(new ContainersListParameters { All = true }).ConfigureAwait(false);
        var containerInfo = containers.FirstOrDefault(c => ContainerNames(c).Any(name => Regex.IsMatch(name, pattern, RegexOptions.IgnoreCase)));

        return containerInfo;
    }

    public static async Task StopContainerAsync(string containerName)
    {
        var containerInfo = await GetContainerAsync(containerName).ConfigureAwait(false);

        if (containerInfo is null)
            throw new InvalidOperationException($"Container '{containerName}' does not exist.");

        using var client = CreateClient();

        await client.Containers.StopContainerAsync(containerInfo.ID, new ContainerStopParameters()).ConfigureAwait(false);
    }

    public static async Task RemoveContainerAsync(string containerId)
    {
        using var client = CreateClient();

        try
        {
            await client.Containers.RemoveContainerAsync(containerId, new ContainerRemoveParameters { Force = true }).ConfigureAwait(false);
        }
        catch (DockerApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
        }
    }

    /// <summary>
    /// Docker API returns names with a leading slash, e.g. "/my_container".
    /// </summary>
    public static IEnumerable<string> ContainerNames(ContainerListResponse container) =>
        (container.Names ?? []).Select(name => name.TrimStart('/'));
}
