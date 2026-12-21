namespace ServicesTestFramework.ExampleApi.Repositories.Interfaces;

public interface ITestDao
{
    Task<int> CountFirst();

    Task<int> CountSecond();

    Task<int> CountThird();

    Task<int> CountHotfix();
}
