using Dapper;
using IPT102OberioREPOSITORY.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace IPT102OberioREPOSITROY;

public class Repository : IRepository
{
    private readonly IConfiguration _configuration;

    public Repository(IConfiguration congfiguration)
    {
        _configuration = congfiguration;
    }

    public async Task<IEnumerable<T>> GetDataAsync<T>(string connectionName,
        string storedProcName,
        DynamicParameters parameters = null)
    {
        IEnumerable<T> o;

        var connectionString = _configuration.GetConnectionString(connectionName);
        using var connection = new SqlConnection(connectionString);
        if (parameters is not null) o = await connection.QueryAsync<T>(storedProcName,
            param: parameters,
            commandType: CommandType.StoredProcedure);
        else o = await connection.QueryAsync<T>(storedProcName,
            commandType: CommandType.StoredProcedure);

        return o;
    }

    public async Task<bool> SaveDataAsync(string connectionName,
        string storedProcName,
        DynamicParameters parameters = null)
    {
        int c = 0;

        var connectionString = _configuration.GetConnectionString(connectionName);
        using var connection = new SqlConnection(connectionString);

        if (parameters is not null) c = await connection.ExecuteAsync(storedProcName,
            param: parameters,
            commandType: CommandType.StoredProcedure);
        else c = await connection.ExecuteAsync(storedProcName,
            commandType: CommandType.StoredProcedure);

        return c == 0;
    }
}
