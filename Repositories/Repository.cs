using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

/// <summary>Generic Dapper repository for common query and command operations.</summary>
public sealed class Repository<T>(IDbConnectionFactory connectionFactory) : IRepository<T> where T : class
{
    public async Task<IReadOnlyList<T>> QueryAsync(string sql, object? parameters = null)
    {
        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<T>(sql, parameters);
        return rows.AsList();
    }

    public async Task<T?> QuerySingleOrDefaultAsync(string sql, object? parameters = null)
    {
        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<T>(sql, parameters);
    }

    public async Task<int> ExecuteAsync(string sql, object? parameters = null)
    {
        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteAsync(sql, parameters);
    }
}
