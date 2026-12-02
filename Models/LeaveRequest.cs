using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AttendX.Enums;

namespace AttendX.Models;

public class LeaveRequest
{
    [Key]
    public int LeaveId { get; set; }

    public int EmployeeId { get; set; }

    public Employee? Employee { get; set; }

    [Required]
    public LeaveType LeaveType { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    public LeaveStatus Status { get; set; }
        = LeaveStatus.Pending;

    public DateTime AppliedOn { get; set; }
        = DateTime.Now;

    public DateTime? ReviewedOn { get; set; }

    public string? AdminRemarks { get; set; }

    [NotMapped]
    public int TotalDays
    {
        get
        {
            return (EndDate.Date - StartDate.Date).Days + 1;
        }
    }
}