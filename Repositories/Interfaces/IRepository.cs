namespace HvacComply.Web.Repositories.Interfaces;

/// <summary>Reusable Dapper data-access operations shared by entity repositories.</summary>
public interface IRepository<T> where T : class
{
    Task<IReadOnlyList<T>> QueryAsync(string sql, object? parameters = null);
    Task<T?> QuerySingleOrDefaultAsync(string sql, object? parameters = null);
    Task<int> ExecuteAsync(string sql, object? parameters = null);
}
