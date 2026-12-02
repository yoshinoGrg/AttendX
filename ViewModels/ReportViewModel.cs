using AttendX.Models;

namespace AttendX.ViewModels;

public class ReportViewModel
{
    public DateTime StartDate { get; set; }
        = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

    public DateTime EndDate { get; set; }
        = DateTime.Today;

    public int? EmployeeId { get; set; }

    public int? DepartmentId { get; set; }

    public List<Employee> Employees { get; set; } = new();

    public List<Department> Departments { get; set; } = new();

    public List<Attendance> Attendances { get; set; } = new();

    public List<LeaveRequest> LeaveRequests { get; set; } = new();

    public int TotalRecords => Attendances.Count;

    public double TotalWorkingHours =>
        Attendances.Sum(a => a.WorkingHours);

    public int TotalLeaveDays =>
        LeaveRequests.Sum(l => l.TotalDays);
}