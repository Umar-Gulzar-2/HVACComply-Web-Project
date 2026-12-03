using System.Reflection;
using System.Text.RegularExpressions;
using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

/// <summary>
/// Reusable Dapper CRUD implementation. Table and key names are supplied only by
/// application code and validated before being inserted into SQL identifiers.
/// Values are always sent as parameters.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    private static readonly Regex SafeIdentifier = new("^[A-Za-z][A-Za-z0-9_]*$", RegexOptions.Compiled);
    private readonly IDbConnectionFactory _factory;
    private readonly string _tableName;
    private readonly string _keyColumn;
    private readonly PropertyInfo[] _properties;

    public Repository(IDbConnectionFactory factory, string tableName, string keyColumn = "Id")
    {
        if (!SafeIdentifier.IsMatch(tableName) || !SafeIdentifier.IsMatch(keyColumn))
            throw new ArgumentException("Invalid SQL identifier supplied to repository.");

        _factory = factory;
        _tableName = $"dbo.[{tableName}]";
        _keyColumn = keyColumn;
        _properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.CanRead && p.GetCustomAttribute<System.ComponentModel.DataAnnotations.Schema.NotMappedAttribute>() is null)
            .ToArray();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        using var db = _factory.CreateConnection();
        var rows = await db.QueryAsync<T>($"SELECT * FROM {_tableName}");
        return rows.ToList();
    }

    public async Task<T?> GetByIdAsync(string id)
    {
        using var db = _factory.CreateConnection();
        return await db.QuerySingleOrDefaultAsync<T>(
            $"SELECT * FROM {_tableName} WHERE [{_keyColumn}]=@Id", new { Id = id });
    }

    public async Task<int> InsertAsync(T entity)
    {
        var columns = string.Join(", ", _properties.Select(p => $"[{p.Name}]"));
        var parameters = string.Join(", ", _properties.Select(p => $"@{p.Name}"));
        using var db = _factory.CreateConnection();
        return await db.ExecuteAsync($"INSERT INTO {_tableName} ({columns}) VALUES ({parameters})", entity);
    }

    public async Task<int> UpdateEntityAsync(T entity)
    {
        var key = _properties.FirstOrDefault(p => p.Name.Equals(_keyColumn, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Entity {typeof(T).Name} has no {_keyColumn} property.");
        var setters = string.Join(", ", _properties.Where(p => p != key).Select(p => $"[{p.Name}]=@{p.Name}"));
        using var db = _factory.CreateConnection();
        return await db.ExecuteAsync(
            $"UPDATE {_tableName} SET {setters} WHERE [{_keyColumn}]=@{_keyColumn}", entity);
    }

    public async Task<int> DeleteEntityAsync(string id)
    {
        using var db = _factory.CreateConnection();
        return await db.ExecuteAsync($"DELETE FROM {_tableName} WHERE [{_keyColumn}]=@Id", new { Id = id });
    }
}
