using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

public sealed class ServiceRecordRepository(IDbConnectionFactory factory) : Repository<ServiceRecord>(factory, "ServiceRecords"), IServiceRecordRepository
{
    public async Task<IReadOnlyList<ServiceRecord>> GetAllAsync(string companyId, string? query = null, string type = "all", string? technicianId = null)
    {
        const string sql = @"SELECT * FROM dbo.ServiceRecords
WHERE CompanyId=@CompanyId
  AND (@Type='all' OR Type=@Type)
  AND (@Query IS NULL OR UnitNumber LIKE @Like OR ProjectName LIKE @Like OR Technician LIKE @Like OR WorkPerformed LIKE @Like)
  AND (@TechnicianId IS NULL OR TechnicianId=@TechnicianId)
ORDER BY ServiceDate DESC, CreatedAt DESC";
        using var db = factory.CreateConnection();
        return (await db.QueryAsync<ServiceRecord>(sql, new { CompanyId = companyId, Type = type, Query = string.IsNullOrWhiteSpace(query) ? null : query, Like = $"%{query}%", TechnicianId = technicianId })).ToList();
    }

    public async Task<IReadOnlyList<ServiceRecord>> GetForUnitAsync(string companyId, string unitNumber)
    {
        using var db = factory.CreateConnection();
        return (await db.QueryAsync<ServiceRecord>("SELECT * FROM dbo.ServiceRecords WHERE CompanyId=@CompanyId AND UnitNumber=@UnitNumber ORDER BY ServiceDate DESC, CreatedAt DESC", new { CompanyId = companyId, UnitNumber = unitNumber })).ToList();
    }

    public async Task AddAsync(ServiceRecord record)
    {
        const string sql = @"INSERT INTO dbo.ServiceRecords (Id,CompanyId,ProjectId,UnitNumber,ProjectName,Type,ServiceDate,Technician,TechnicianId,WorkPerformed,RefrigerantAdded,Notes)
VALUES (@Id,@CompanyId,@ProjectId,@UnitNumber,@ProjectName,@Type,@ServiceDate,@Technician,@TechnicianId,@WorkPerformed,@RefrigerantAdded,@Notes)";
        using var db = factory.CreateConnection();
        await db.ExecuteAsync(sql, record);
    }

    public async Task<int> CountAsync(string companyId)
    {
        using var db = factory.CreateConnection();
        return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.ServiceRecords WHERE CompanyId=@CompanyId", new { CompanyId = companyId });
    }

    // Keep the technician's display-name snapshot in each historical record while removing
    // the foreign-style reference to the deleted Identity account.
    public async Task ClearTechnicianReferenceAsync(string companyId, string technicianId)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("UPDATE dbo.ServiceRecords SET TechnicianId=NULL WHERE CompanyId=@CompanyId AND TechnicianId=@TechnicianId",
            new { CompanyId = companyId, TechnicianId = technicianId });
    }
}
