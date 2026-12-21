using RestEase;

namespace ServicesTestFramework.WebAppTools.Extensions;

public static class WebApplicationFactoryExtensions
{
    /// <summary>
    /// Create RestEase client for specified interface using http client build with WebApplicationFactory.
    /// </summary>
    /// <typeparam name="TController">RestEase controller interface.</typeparam>
    /// <param name="client">Http client for service under test.</param>
    public static TController ClientFor<TController>(this HttpClient client) where TController : class
        => RestClient.For<TController>(client);
}
