namespace AttendX.Events;

public delegate void AttendanceEventHandler(
    int employeeId,
    string message
);

public class AttendanceEvents
{
    public event AttendanceEventHandler? AttendanceMarked;

    public event AttendanceEventHandler? AttendanceCompleted;

    public void OnAttendanceMarked(
        int employeeId,
        string message
    )
    {
        AttendanceMarked?.Invoke(employeeId, message);
    }

    public void OnAttendanceCompleted(
        int employeeId,
        string message
    )
    {
        AttendanceCompleted?.Invoke(employeeId, message);
    }
}