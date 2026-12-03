using System.Data;
using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

public sealed class ProjectRepository(IDbConnectionFactory factory) : Repository<Project>(factory, "Projects"), IProjectRepository
{
    public async Task<IReadOnlyList<Project>> GetAllAsync(string companyId, string? query = null, string status = "all")
    {
        const string sql = @"
SELECT p.Id, p.CompanyId, p.Name, p.Address, p.Status, p.Contact,
       (SELECT COUNT(*) FROM dbo.AcUnits u WHERE u.CompanyId=p.CompanyId AND u.ProjectId=p.Id) AS UnitCount,
       (SELECT COUNT(*) FROM dbo.ServiceRecords r WHERE r.CompanyId=p.CompanyId AND r.ProjectId=p.Id) AS RecordCount,
       (SELECT MAX(r.ServiceDate) FROM dbo.ServiceRecords r WHERE r.CompanyId=p.CompanyId AND r.ProjectId=p.Id AND r.Type <> 'Installation') AS LastService
FROM dbo.Projects p
WHERE p.CompanyId=@CompanyId
  AND (@Status='all' OR p.Status=@Status)
  AND (@Query IS NULL OR p.Name LIKE @Like OR p.Address LIKE @Like)
ORDER BY CASE WHEN p.Status='active' THEN 0 ELSE 1 END, p.Name";
        using var db = factory.CreateConnection();
        return (await db.QueryAsync<Project>(sql, new { CompanyId = companyId, Status = status, Query = string.IsNullOrWhiteSpace(query) ? null : query, Like = $"%{query}%" })).ToList();
    }

    public async Task<Project?> GetByIdAsync(string companyId, string id)
    {
        using var db = factory.CreateConnection();
        return await db.QuerySingleOrDefaultAsync<Project>("SELECT * FROM dbo.Projects WHERE CompanyId=@CompanyId AND Id=@Id", new { CompanyId = companyId, Id = id });
    }

    public async Task AddAsync(Project project)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("INSERT INTO dbo.Projects (Id, CompanyId, Name, Address, Status, Contact) VALUES (@Id,@CompanyId,@Name,@Address,@Status,@Contact)", project);
    }

    public async Task UpdateAsync(Project project)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("UPDATE dbo.Projects SET Name=@Name, Address=@Address, Contact=@Contact WHERE CompanyId=@CompanyId AND Id=@Id", project);
    }

    public async Task SetStatusAsync(string companyId, string id, string status)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("UPDATE dbo.Projects SET Status=@Status WHERE CompanyId=@CompanyId AND Id=@Id", new { CompanyId = companyId, Id = id, Status = status });
    }

    // Project deletion is a deliberate cascade: remove project-owned cases, service history,
    // and equipment in one SQL transaction so no orphaned rows remain.
    public async Task<bool> DeleteAsync(string companyId, string id)
    {
        using var db = factory.CreateConnection();
        if (db.State != ConnectionState.Open) db.Open();
        using var tx = db.BeginTransaction();
        try
        {
            var exists = await db.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM dbo.Projects WHERE CompanyId=@CompanyId AND Id=@Id",
                new { CompanyId = companyId, Id = id }, tx);
            if (exists == 0)
            {
                tx.Rollback();
                return false;
            }

            const string deleteCases = @"DELETE FROM dbo.AttentionCases
WHERE CompanyId=@CompanyId
  AND UnitNumber IN (SELECT UnitNumber FROM dbo.AcUnits WHERE CompanyId=@CompanyId AND ProjectId=@Id)";
            await db.ExecuteAsync(deleteCases, new { CompanyId = companyId, Id = id }, tx);
            await db.ExecuteAsync("DELETE FROM dbo.ServiceRecords WHERE CompanyId=@CompanyId AND ProjectId=@Id", new { CompanyId = companyId, Id = id }, tx);
            await db.ExecuteAsync("DELETE FROM dbo.AcUnits WHERE CompanyId=@CompanyId AND ProjectId=@Id", new { CompanyId = companyId, Id = id }, tx);
            var deleted = await db.ExecuteAsync("DELETE FROM dbo.Projects WHERE CompanyId=@CompanyId AND Id=@Id", new { CompanyId = companyId, Id = id }, tx);
            tx.Commit();
            return deleted > 0;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}

