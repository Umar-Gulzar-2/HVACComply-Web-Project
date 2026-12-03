namespace HvacComply.Web.Repositories.Interfaces;

/// <summary>Basic Dapper CRUD contract for simple entities.</summary>
public interface IRepository<T> where T : class
{
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<T?> GetByIdAsync(string id);
    Task<int> InsertAsync(T entity);
    Task<int> UpdateEntityAsync(T entity);
    Task<int> DeleteEntityAsync(string id);
}
