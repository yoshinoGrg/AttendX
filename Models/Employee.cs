using System.ComponentModel.DataAnnotations;

namespace AttendX.Models;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    [StringLength(20)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string? Phone { get; set; }

    [Required]
    public string Designation { get; set; } = string.Empty;

    public DateTime JoiningDate { get; set; } = DateTime.Today;

    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(0, 365)]
    public int LeaveBalance { get; set; } = 20;

    public ICollection<Attendance> AttendanceRecords { get; set; }
        = new List<Attendance>();

    public ICollection<LeaveRequest> LeaveRequests { get; set; }
        = new List<LeaveRequest>();
}