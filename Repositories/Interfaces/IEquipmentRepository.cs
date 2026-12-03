using HvacComply.Web.Models;

namespace HvacComply.Web.Repositories.Interfaces;

public interface IEquipmentRepository : IRepository<AcModel>
{
    Task<IReadOnlyList<AcModel>> GetModelsAsync(string companyId, bool activeOnly = false);
    Task<AcModel?> GetModelAsync(string companyId, string modelId);
    Task AddModelAsync(AcModel model);
    Task SetModelStatusAsync(string companyId, string modelId, string status);
    Task UpdateModelAsync(AcModel model);
    Task<bool> DeleteModelAsync(string companyId, string modelId);
    Task<IReadOnlyList<AcUnit>> GetUnitsAsync(string companyId, string? projectId = null, bool activeOnly = false);
    Task<AcUnit?> GetUnitAsync(string companyId, string id);
    Task AddUnitAsync(AcUnit unit);
    Task SetUnitStatusAsync(string companyId, string unitNumber, string status);
    Task<int> GetNextUnitSequenceAsync(string companyId, int year);
}
