using RestEase;
using ServicesTestFramework.ExampleApi.Repositories.Entities;

namespace ServicesTestFramework.WebAppTools.Tests.Controllers;

[BasePath("testDatabase")]
public interface ITestDatabaseController
{
    [Post("add")]
    Task<Guid> Add([Query] string name, [Query] int intData);

    [Get("get")]
    Task<TestDatabaseEntity> GetElement([Query] Guid id);

    [Get("health")]
    [AllowAnyStatusCode]
    Task<HttpResponseMessage> Health();
}
