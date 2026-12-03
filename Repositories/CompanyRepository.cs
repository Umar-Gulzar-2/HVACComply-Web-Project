using Dapper;
using HvacComply.Web.Data;
using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

public sealed class CompanyRepository(IDbConnectionFactory factory) : Repository<Company>(factory, "Companies"), ICompanyRepository
{
    public async Task<Company?> GetAsync(string id)
    {
        using var db = factory.CreateConnection();
        return await db.QuerySingleOrDefaultAsync<Company>("SELECT * FROM dbo.Companies WHERE Id = @Id", new { Id = id });
    }

    public async Task CreateAsync(Company company)
    {
        const string sql = "INSERT INTO dbo.Companies (Id, Name, Address, Phone, Email, Ein, ContactName, Website, TechnicianCount, EpaCertifications) VALUES (@Id, @Name, @Address, @Phone, @Email, @Ein, @ContactName, @Website, @TechnicianCount, @EpaCertifications)";
        using var db = factory.CreateConnection();
        await db.ExecuteAsync(sql, company);
    }

    public async Task UpdateAsync(Company company)
    {
        const string sql = "UPDATE dbo.Companies SET Name=@Name, Address=@Address, Phone=@Phone, Email=@Email, Ein=@Ein, ContactName=@ContactName, Website=@Website, TechnicianCount=@TechnicianCount, EpaCertifications=@EpaCertifications WHERE Id=@Id";
        using var db = factory.CreateConnection();
        await db.ExecuteAsync(sql, company);
    }
}
