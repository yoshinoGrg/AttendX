using AttendX.ViewModels;

namespace AttendX.Interfaces;

public interface IReportService
{
    Task<ReportViewModel> GenerateAsync(
        DateTime startDate,
        DateTime endDate,
        int? employeeId = null,
        int? departmentId = null
    );
}