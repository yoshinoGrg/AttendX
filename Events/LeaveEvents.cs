namespace AttendX.Events;

public delegate void LeaveEventHandler(
    int employeeId,
    string message
);

public class LeaveEvents
{
    public event LeaveEventHandler? LeaveRequested;

    public event LeaveEventHandler? LeaveApproved;

    public event LeaveEventHandler? LeaveRejected;

    public void OnLeaveRequested(int id, string message)
    {
        LeaveRequested?.Invoke(id, message);
    }

    public void OnLeaveApproved(int id, string message)
    {
        LeaveApproved?.Invoke(id, message);
    }

    public void OnLeaveRejected(int id, string message)
    {
        LeaveRejected?.Invoke(id, message);
    }
}