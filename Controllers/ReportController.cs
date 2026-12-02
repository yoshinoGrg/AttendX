using AttendX.Interfaces;
using AttendX.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace AttendX.Controllers;

public class ReportController : Controller
{
    private readonly IReportService _reports;

    public ReportController(IReportService reports)
    {
        _reports = reports;
    }

    public async Task<IActionResult> Index(
        DateTime? startDate,
        DateTime? endDate,
        int? employeeId,
        int? departmentId)
    {
        try
        {
            var model = await _reports.GenerateAsync(
                startDate ?? new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month, 1),
                endDate ?? DateTime.Today,
                employeeId,
                departmentId
            );

            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;

            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> ExportAttendance(
        DateTime startDate,
        DateTime endDate,
        int? employeeId,
        int? departmentId)
    {
        if (startDate.Date > endDate.Date)
            return BadRequest("Invalid date range.");

        var model = await _reports.GenerateAsync(
            startDate,
            endDate,
            employeeId,
            departmentId
        );

        var file = CsvExporter.ExportAttendance(
            model.Attendances);

        return File(
            file,
            "text/csv; charset=utf-8",
            $"AttendX-Attendance-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
        );
    }

    public async Task<IActionResult> ExportLeave(
        DateTime startDate,
        DateTime endDate,
        int? employeeId,
        int? departmentId)
    {
        if (startDate.Date > endDate.Date)
            return BadRequest("Invalid date range.");

        var model = await _reports.GenerateAsync(
            startDate,
            endDate,
            employeeId,
            departmentId
        );

        var file = CsvExporter.ExportLeave(
            model.LeaveRequests);

        return File(
            file,
            "text/csv; charset=utf-8",
            $"AttendX-Leave-{DateTime.Now:yyyyMMdd-HHmmss}.csv"
        );
    }
}