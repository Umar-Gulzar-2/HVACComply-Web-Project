using HvacComply.Web.Models;

namespace HvacComply.Web.Services;

public interface IReportService
{
    string BuildCompanyReport(Company company, IReadOnlyList<ServiceRecord> records, string preparedBy);
}
