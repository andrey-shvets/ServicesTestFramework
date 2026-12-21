using Microsoft.Extensions.Options;
using MySqlConnector;
using ServicesTestFramework.ExampleApi.Configuration.Options;
using ServicesTestFramework.ExampleApi.Repositories.Interfaces;

namespace ServicesTestFramework.ExampleApi.Repositories;

public class TestDao : ITestDao
{
    private string ConnectionString { get; }

    public TestDao(IOptions<DatabaseOptions> databaseOptions) => ConnectionString = databaseOptions.Value.ConnectionString;

    public Task<int> CountFirst() => CountRows("SELECT COUNT(*) FROM firstTable;");

    public Task<int> CountSecond() => CountRows("SELECT COUNT(*) FROM secondTable;");

    public Task<int> CountThird() => CountRows("SELECT COUNT(*) FROM thirdTable;");

    public Task<int> CountHotfix() => CountRows("SELECT COUNT(*) FROM hotfixTable;");

    private async Task<int> CountRows(string sql)
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand(sql, connection);
        var count = await command.ExecuteScalarAsync();

        return Convert.ToInt32(count, System.Globalization.CultureInfo.InvariantCulture);
    }
}
