using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

public sealed class AttentionRepository(IDbConnectionFactory factory) : Repository<AttentionCase>(factory, "AttentionCases"), IAttentionRepository
{
    public async Task<IReadOnlyList<AttentionCase>> GetAllAsync(string companyId, string status = "all")
    {
        using var db = factory.CreateConnection();
        return (await db.QueryAsync<AttentionCase>("SELECT * FROM dbo.AttentionCases WHERE CompanyId=@CompanyId AND (@Status='all' OR Status=@Status) ORDER BY CASE WHEN Status='open' THEN 0 ELSE 1 END, Created DESC", new { CompanyId = companyId, Status = status })).ToList();
    }

    public async Task ResolveAsync(string companyId, string id)
    {
        using var db = factory.CreateConnection();
        await db.ExecuteAsync("UPDATE dbo.AttentionCases SET Status='resolved' WHERE CompanyId=@CompanyId AND Id=@Id AND Status='open'", new { CompanyId = companyId, Id = id });
    }

    public async Task<int> CountOpenAsync(string companyId)
    {
        using var db = factory.CreateConnection();
        return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM dbo.AttentionCases WHERE CompanyId=@CompanyId AND Status='open'", new { CompanyId = companyId });
    }
}
