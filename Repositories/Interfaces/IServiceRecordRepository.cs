using HvacComply.Web.Models;

namespace HvacComply.Web.Repositories.Interfaces;

public interface IServiceRecordRepository : IRepository<ServiceRecord>
{
    Task<IReadOnlyList<ServiceRecord>> GetAllAsync(string companyId, string? query = null, string type = "all", string? technicianId = null);
    Task<IReadOnlyList<ServiceRecord>> GetForUnitAsync(string companyId, string unitNumber);
    Task AddAsync(ServiceRecord record);
    Task<int> CountAsync(string companyId);
    Task ClearTechnicianReferenceAsync(string companyId, string technicianId);
}
