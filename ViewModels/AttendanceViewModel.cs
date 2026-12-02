using AttendX.Models;

namespace AttendX.ViewModels;

public class AttendanceViewModel
{
    public DateTime Date { get; set; } = DateTime.Today;

    public List<Employee> Employees { get; set; } = new();

    public List<Attendance> Records { get; set; } = new();

    public int TotalEmployees => Employees.Count;

    public int CheckedIn => Records.Count(
        a => a.CheckIn.HasValue
    );

    public int CheckedOut => Records.Count(
        a => a.CheckOut.HasValue
    );

    public int NotCheckedIn => Employees.Count(
        e => !Records.Any(a =>
            a.EmployeeId == e.EmployeeId &&
            a.CheckIn.HasValue)
    );
}