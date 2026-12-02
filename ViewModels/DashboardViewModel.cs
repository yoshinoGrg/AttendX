using AttendX.Models;

namespace AttendX.ViewModels;

public class DashboardViewModel
{
    public int TotalEmployees { get; set; }

    public int ActiveEmployees { get; set; }

    public int InactiveEmployees { get; set; }

    public int TotalDepartments { get; set; }

    public int TodayAttendance { get; set; }

    public int Present { get; set; }

    public int Late { get; set; }

    public int HalfDay { get; set; }

    public int NotCheckedIn { get; set; }

    public int OnLeave { get; set; }

    public int PendingLeaves { get; set; }

    public int ApprovedLeaves { get; set; }

    public int RejectedLeaves { get; set; }

    public double AttendanceRate { get; set; }

    public Dictionary<string, int> DepartmentCounts
        { get; set; } = new();

    public List<Attendance> RecentAttendance
        { get; set; } = new();

    public List<Notification> RecentNotifications
        { get; set; } = new();
}