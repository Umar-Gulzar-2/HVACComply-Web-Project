using System.Data;
using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

public sealed class EquipmentRepository(IDbConnectionFactory factory) : Repository<AcModel>(factory, "AcModels"), IEquipmentRepository
{
    public async Task<IReadOnlyList<AcModel>> GetModelsAsync(string companyId, bool activeOnly = false)
    {
        const string sql = @"SELECT m.*, (SELECT COUNT(*) FROM dbo.AcUnits u WHERE u.CompanyId=m.CompanyId AND u.ModelId=m.Id) AS InstalledCount
FROM dbo.AcModels m WHERE m.CompanyId=@CompanyId AND (@ActiveOnly=0 OR m.Status='active') ORDER BY m.Manufacturer, m.Model";
        using var db = factory.CreateConnection();
        return (await db.QueryAsync<AcModel>(sql, new { CompanyId = companyId, ActiveOnly = activeOnly })).ToList();
    }

    public async Task<AcModel?> GetModelAsync(string companyId, string modelId)
    {
        using var db = factory.CreateConnection();
        return await db.QuerySingleOrDefaultAsync<AcModel>("SELECT * FROM dbo.AcModels WHERE CompanyId=@CompanyId AND Id=@Id", new { CompanyId = companyId, Id = modelId });
    }

    public async Task AddModelAsync(AcModel model)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("INSERT INTO dbo.AcModels (Id,CompanyId,Manufacturer,Model,EquipmentType,Capacity,Status) VALUES (@Id,@CompanyId,@Manufacturer,@Model,@EquipmentType,@Capacity,@Status)", model);
    }

    public async Task SetModelStatusAsync(string companyId, string modelId, string status)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("UPDATE dbo.AcModels SET Status=@Status WHERE CompanyId=@CompanyId AND Id=@Id", new { CompanyId = companyId, Id = modelId, Status = status });
    }

    public async Task UpdateModelAsync(AcModel model)
    {
        const string sql = @"UPDATE dbo.AcModels
SET Manufacturer=@Manufacturer, Model=@Model, EquipmentType=@EquipmentType, Capacity=@Capacity
WHERE CompanyId=@CompanyId AND Id=@Id";
        using var db = factory.CreateConnection();
        await db.ExecuteAsync(sql, model);
    }

    // Deleting a model also permanently deletes its installed units and related history/cases.
    public async Task<bool> DeleteModelAsync(string companyId, string modelId)
    {
        using var db = factory.CreateConnection();
        if (db.State != ConnectionState.Open) db.Open();
        using var tx = db.BeginTransaction();
        try
        {
            var exists = await db.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM dbo.AcModels WHERE CompanyId=@CompanyId AND Id=@Id",
                new { CompanyId = companyId, Id = modelId }, tx);
            if (exists == 0)
            {
                tx.Rollback();
                return false;
            }

            const string unitNumbers = "SELECT UnitNumber FROM dbo.AcUnits WHERE CompanyId=@CompanyId AND ModelId=@Id";
            await db.ExecuteAsync($@"DELETE FROM dbo.AttentionCases
WHERE CompanyId=@CompanyId AND UnitNumber IN ({unitNumbers})", new { CompanyId = companyId, Id = modelId }, tx);
            await db.ExecuteAsync($@"DELETE FROM dbo.ServiceRecords
WHERE CompanyId=@CompanyId AND UnitNumber IN ({unitNumbers})", new { CompanyId = companyId, Id = modelId }, tx);
            await db.ExecuteAsync("DELETE FROM dbo.AcUnits WHERE CompanyId=@CompanyId AND ModelId=@Id", new { CompanyId = companyId, Id = modelId }, tx);
            var deleted = await db.ExecuteAsync("DELETE FROM dbo.AcModels WHERE CompanyId=@CompanyId AND Id=@Id", new { CompanyId = companyId, Id = modelId }, tx);
            tx.Commit();
            return deleted > 0;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<AcUnit>> GetUnitsAsync(string companyId, string? projectId = null, bool activeOnly = false)
    {
        const string sql = @"SELECT u.*, CONVERT(varchar(10), (SELECT MAX(r.ServiceDate) FROM dbo.ServiceRecords r WHERE r.CompanyId=u.CompanyId AND r.UnitNumber=u.UnitNumber AND r.Type <> 'Installation'), 107) AS LastService
FROM dbo.AcUnits u WHERE u.CompanyId=@CompanyId AND (@ProjectId IS NULL OR u.ProjectId=@ProjectId) AND (@ActiveOnly=0 OR u.Status='active') ORDER BY u.UnitNumber";
        using var db = factory.CreateConnection();
        return (await db.QueryAsync<AcUnit>(sql, new { CompanyId = companyId, ProjectId = projectId, ActiveOnly = activeOnly })).ToList();
    }

    public async Task<AcUnit?> GetUnitAsync(string companyId, string id)
    {
        const string sql = @"SELECT u.*, CONVERT(varchar(10), (SELECT MAX(r.ServiceDate) FROM dbo.ServiceRecords r WHERE r.CompanyId=u.CompanyId AND r.UnitNumber=u.UnitNumber AND r.Type <> 'Installation'), 107) AS LastService
FROM dbo.AcUnits u WHERE u.CompanyId=@CompanyId AND (u.Id=@Id OR u.UnitNumber=@Id)";
        using var db = factory.CreateConnection();
        return await db.QuerySingleOrDefaultAsync<AcUnit>(sql, new { CompanyId = companyId, Id = id });
    }

    public async Task AddUnitAsync(AcUnit unit)
    {
        const string sql = @"INSERT INTO dbo.AcUnits (Id,UnitNumber,CompanyId,ProjectId,ProjectName,ModelId,Manufacturer,ModelName,EquipmentType,SerialNumber,InstallDate,Refrigerant,FullCharge,Status)
VALUES (@Id,@UnitNumber,@CompanyId,@ProjectId,@ProjectName,@ModelId,@Manufacturer,@ModelName,@EquipmentType,@SerialNumber,@InstallDate,@Refrigerant,@FullCharge,@Status)";
        using var db = factory.CreateConnection();
        await db.ExecuteAsync(sql, unit);
    }

    public async Task SetUnitStatusAsync(string companyId, string unitNumber, string status)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("UPDATE dbo.AcUnits SET Status=@Status WHERE CompanyId=@CompanyId AND UnitNumber=@UnitNumber", new { CompanyId = companyId, UnitNumber = unitNumber, Status = status });
    }

    public async Task<int> GetNextUnitSequenceAsync(string companyId, int year)
    {
        using var db = factory.CreateConnection();
        var count = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.AcUnits WHERE CompanyId=@CompanyId AND UnitNumber LIKE @Prefix", new { CompanyId = companyId, Prefix = $"HVAC-{year}-%" });
        return count + 1;
    }
}
