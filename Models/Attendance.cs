using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AttendX.Enums;

namespace AttendX.Models;

public class Attendance
{
    [Key]
    public int AttendanceId { get; set; }

    public int EmployeeId { get; set; }

    public Employee? Employee { get; set; }

    public DateTime Date { get; set; } = DateTime.Today;

    public DateTime? CheckIn { get; set; }

    public DateTime? CheckOut { get; set; }

    public AttendanceStatus Status { get; set; }

    public string? Remarks { get; set; }

    [NotMapped]
    public double WorkingHours
    {
        get
        {
            if (CheckIn.HasValue && CheckOut.HasValue)
            {
                return Math.Round(
                    (CheckOut.Value - CheckIn.Value).TotalHours,
                    2
                );
            }

            return 0;
        }
    }
}