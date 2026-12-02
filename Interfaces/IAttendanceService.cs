using AttendX.Models;

namespace AttendX.Interfaces;

public interface IAttendanceService
{
    Task<List<Attendance>> GetAllAsync();

    Task<List<Attendance>> GetByEmployeeAsync(
        int employeeId
    );

    Task CheckInAsync(int employeeId);

    Task CheckOutAsync(int employeeId);
}