using AttendX.Models;

namespace AttendX.Interfaces;

public interface ILeaveService
{
    Task<List<LeaveRequest>> GetAllAsync();

    Task ApplyAsync(LeaveRequest request);

    Task ApproveAsync(int leaveId);

    Task RejectAsync(int leaveId);
}