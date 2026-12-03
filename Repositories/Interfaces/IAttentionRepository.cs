using HvacComply.Web.Models;

namespace HvacComply.Web.Repositories.Interfaces;

public interface IAttentionRepository : IRepository<AttentionCase>
{
    Task<IReadOnlyList<AttentionCase>> GetAllAsync(string companyId, string status = "all");
    Task ResolveAsync(string companyId, string id);
    Task<int> CountOpenAsync(string companyId);
}
