using AttendX.Models;
using System.Text;
using System.Globalization;

namespace AttendX.Utilities;

public static class CsvExporter
{
    private static string Escape(string? value)
    {
        value ??= "";

        // Prevent spreadsheet formula injection.
        var trimmed = value.TrimStart();

        if (trimmed.Length > 0 &&
            "=+-@".Contains(trimmed[0]))
        {
            value = "'" + value;
        }

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    public static byte[] ExportAttendance(
        List<Attendance> records)
    {
        var csv = new StringBuilder();

        csv.AppendLine(
            "Employee Code,Name,Department,Date,Check In,Check Out,Working Hours,Status"
        );

        foreach (var record in records)
        {
            csv.AppendLine(string.Join(",", new[]
            {
                Escape(record.Employee?.EmployeeCode),
                Escape(record.Employee?.Name),
                Escape(record.Employee?.Department?.Name),
                Escape(record.Date.ToString("yyyy-MM-dd")),
                Escape(record.CheckIn?.ToString("HH:mm:ss")),
                Escape(record.CheckOut?.ToString("HH:mm:ss")),
                record.WorkingHours.ToString(
                    "F2", CultureInfo.InvariantCulture),
                Escape(record.Status.ToString())
            }));
        }

        return Encoding.UTF8.GetBytes(
            "\uFEFF" + csv.ToString());
    }

    public static byte[] ExportLeave(
        List<LeaveRequest> records)
    {
        var csv = new StringBuilder();

        csv.AppendLine(
            "Employee Code,Name,Department,Leave Type,Start Date,End Date,Total Days,Reason,Status"
        );

        foreach (var record in records)
        {
            csv.AppendLine(string.Join(",", new[]
            {
                Escape(record.Employee?.EmployeeCode),
                Escape(record.Employee?.Name),
                Escape(record.Employee?.Department?.Name),
                Escape(record.LeaveType.ToString()),
                Escape(record.StartDate.ToString("yyyy-MM-dd")),
                Escape(record.EndDate.ToString("yyyy-MM-dd")),
                record.TotalDays.ToString(
                    CultureInfo.InvariantCulture),
                Escape(record.Reason),
                Escape(record.Status.ToString())
            }));
        }

        return Encoding.UTF8.GetBytes(
            "\uFEFF" + csv.ToString());
    }
}