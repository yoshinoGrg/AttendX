using AttendX.Data;
using AttendX.Interfaces;
using AttendX.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace AttendX.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReportViewModel> GenerateAsync(
        DateTime startDate,
        DateTime endDate,
        int? employeeId = null,
        int? departmentId = null)
    {
        startDate = startDate.Date;
        endDate = endDate.Date;

        if (startDate > endDate)
        {
            throw new InvalidOperationException(
                "Start date cannot be after end date."
            );
        }

        var attendanceQuery = _context.Attendances
            .Include(a => a.Employee)
            .ThenInclude(e => e!.Department)
            .Where(a =>
                a.Date >= startDate &&
                a.Date <= endDate);

        var leaveQuery = _context.LeaveRequests
            .Include(l => l.Employee)
            .ThenInclude(e => e!.Department)
            .Where(l =>
                l.StartDate <= endDate &&
                l.EndDate >= startDate);

        if (employeeId.HasValue)
        {
            attendanceQuery = attendanceQuery.Where(
                a => a.EmployeeId == employeeId.Value);

            leaveQuery = leaveQuery.Where(
                l => l.EmployeeId == employeeId.Value);
        }

        if (departmentId.HasValue)
        {
            attendanceQuery = attendanceQuery.Where(
                a => a.Employee!.DepartmentId == departmentId.Value);

            leaveQuery = leaveQuery.Where(
                l => l.Employee!.DepartmentId == departmentId.Value);
        }

        return new ReportViewModel
        {
            StartDate = startDate,
            EndDate = endDate,
            EmployeeId = employeeId,
            DepartmentId = departmentId,

            Employees = await _context.Employees
                .OrderBy(e => e.Name)
                .ToListAsync(),

            Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync(),

            Attendances = await attendanceQuery
                .OrderByDescending(a => a.Date)
                .ToListAsync(),

            LeaveRequests = await leaveQuery
                .OrderByDescending(l => l.StartDate)
                .ToListAsync()
        };
    }
}