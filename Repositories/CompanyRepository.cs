using HvacComply.Web.Models;
using HvacComply.Web.Repositories.Interfaces;

namespace HvacComply.Web.Repositories;

/// <summary>Company-specific operations built on the reusable generic repository.</summary>
public sealed class CompanyRepository(IRepository<Company> repository) : ICompanyRepository
{
    public Task<Company?> GetAsync(string id) => repository.QuerySingleOrDefaultAsync(
        "SELECT * FROM dbo.Companies WHERE Id=@Id", new { Id = id });

    public async Task CreateAsync(Company company)
    {
        const string sql = @"INSERT INTO dbo.Companies
(Id,Name,Address,Phone,Email,Ein,ContactName,Website,TechnicianCount,EpaCertifications)
VALUES (@Id,@Name,@Address,@Phone,@Email,@Ein,@ContactName,@Website,@TechnicianCount,@EpaCertifications)";
        await repository.ExecuteAsync(sql, company);
    }

    public async Task UpdateAsync(Company company)
    {
        const string sql = @"UPDATE dbo.Companies SET Name=@Name, Address=@Address, Phone=@Phone,
Email=@Email, Ein=@Ein, ContactName=@ContactName, Website=@Website,
TechnicianCount=@TechnicianCount, EpaCertifications=@EpaCertifications WHERE Id=@Id";
        await repository.ExecuteAsync(sql, company);
    }
}
