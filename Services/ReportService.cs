using System.Text;
using HvacComply.Web.Models;

namespace HvacComply.Web.Services;

public sealed class ReportService : IReportService
{
    public string BuildCompanyReport(Company company, IReadOnlyList<ServiceRecord> records, string preparedBy)
    {
        var text = new StringBuilder();
        text.AppendLine($"HVAC COMPLY — SERVICE HISTORY REPORT");
        text.AppendLine(company.Name);
        text.AppendLine(company.Address);
        text.AppendLine($"Prepared by: {preparedBy}    Date: {DateTime.Today:MMMM d, yyyy}");
        text.AppendLine(new string('=', 90));
        text.AppendLine("Service records are listed newest first. Installation commissioning entries are included in appliance history.");
        text.AppendLine();

        foreach (var record in records.OrderByDescending(x => x.ServiceDate))
        {
            text.AppendLine($"{record.ServiceDate:yyyy-MM-dd} | {record.Type} | {record.UnitNumber} | {record.ProjectName}");
            text.AppendLine($"Technician: {record.Technician}");
            text.AppendLine($"Refrigerant added: {record.RefrigerantAdded}");
            text.AppendLine($"Work performed: {record.WorkPerformed}");
            if (!string.IsNullOrWhiteSpace(record.Notes)) text.AppendLine($"Notes: {record.Notes}");
            text.AppendLine(new string('-', 90));
        }

        return text.ToString();
    }
}
