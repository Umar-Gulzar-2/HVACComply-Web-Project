using HvacComply.Web.Models;

namespace HvacComply.Web.Repositories.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<IReadOnlyList<Project>> GetAllAsync(string companyId, string? query = null, string status = "all");
    Task<Project?> GetByIdAsync(string companyId, string id);
    Task AddAsync(Project project);
    Task UpdateAsync(Project project);
    Task SetStatusAsync(string companyId, string id, string status);
    Task<bool> DeleteAsync(string companyId, string id);
}
