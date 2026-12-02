using AttendX.Data;
using AttendX.Enums;
using AttendX.Services;
using AttendX.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendX.Controllers;

public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    private readonly NotificationService _notifications;

    public DashboardController(
        ApplicationDbContext context,
        NotificationService notifications)
    {
        _context = context;
        _notifications = notifications;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var employees = await _context.Employees
            .Include(e => e.Department)
            .ToListAsync();

        var activeEmployees = employees
            .Where(e => e.IsActive)
            .ToList();

        var activeIds = activeEmployees
            .Select(e => e.EmployeeId)
            .ToHashSet();

        var attendance = await _context.Attendances
            .Include(a => a.Employee)
            .Where(a => a.Date == today)
            .ToListAsync();

        attendance = attendance
            .Where(a => activeIds.Contains(a.EmployeeId))
            .ToList();

        var leaves = await _context.LeaveRequests
            .ToListAsync();

        var departments = await _context.Departments
            .ToListAsync();

        var onLeaveIds = leaves
            .Where(l =>
                l.Status == LeaveStatus.Approved &&
                l.StartDate <= today &&
                l.EndDate >= today &&
                activeIds.Contains(l.EmployeeId))
            .Select(l => l.EmployeeId)
            .ToHashSet();

        var checkedInIds = attendance
            .Where(a => a.CheckIn.HasValue)
            .Select(a => a.EmployeeId)
            .ToHashSet();

        var expectedEmployees = activeEmployees
            .Count(e => !onLeaveIds.Contains(e.EmployeeId));

        var attendedEmployees = checkedInIds
            .Count(id => !onLeaveIds.Contains(id));

        var model = new DashboardViewModel
        {
            TotalEmployees = employees.Count,

            ActiveEmployees = activeEmployees.Count,

            InactiveEmployees = employees.Count(
                e => !e.IsActive),

            TotalDepartments = departments.Count,

            TodayAttendance = checkedInIds.Count,

            Present = attendance.Count(
                a => a.Status == AttendanceStatus.Present),

            Late = attendance.Count(
                a => a.Status == AttendanceStatus.Late),

            HalfDay = attendance.Count(
                a => a.Status == AttendanceStatus.HalfDay),

            OnLeave = onLeaveIds.Count,

            NotCheckedIn = activeEmployees.Count(e =>
                !checkedInIds.Contains(e.EmployeeId) &&
                !onLeaveIds.Contains(e.EmployeeId)),

            PendingLeaves = leaves.Count(
                l => l.Status == LeaveStatus.Pending),

            ApprovedLeaves = leaves.Count(
                l => l.Status == LeaveStatus.Approved),

            RejectedLeaves = leaves.Count(
                l => l.Status == LeaveStatus.Rejected),

            AttendanceRate = expectedEmployees == 0
                ? 0
                : Math.Round(
                    attendedEmployees * 100.0 /
                    expectedEmployees, 2),

            DepartmentCounts = departments.ToDictionary(
                d => d.Name,
                d => activeEmployees.Count(
                    e => e.DepartmentId == d.DepartmentId)),

            RecentAttendance = await _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.Date)
                .ThenByDescending(a => a.CheckIn)
                .Take(5)
                .ToListAsync(),

            RecentNotifications = _notifications
                .GetAll()
                .Take(5)
                .ToList()
        };

        return View(model);
    }
}