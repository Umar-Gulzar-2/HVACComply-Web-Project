using HvacComply.Web.Models;

namespace HvacComply.Web.Repositories.Interfaces;

public interface ICompanyRepository : IRepository<Company>
{
    Task<Company?> GetAsync(string id);
    Task CreateAsync(Company company);
    Task UpdateAsync(Company company);
}
