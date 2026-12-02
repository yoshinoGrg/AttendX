using AttendX.Models;

namespace AttendX.Services;

public class NotificationService
{
    private readonly List<Notification> _notifications = new();

    private readonly Dictionary<int, int> _notificationCounts
        = new();

    private readonly HashSet<int> _notifiedEmployees = new();

    private readonly object _lock = new();

    public void AddNotification(
        int employeeId,
        string message
    )
    {
        lock (_lock)
        {
            _notifications.Add(new Notification
            {
                EmployeeId = employeeId,
                Message = message
            });

            _notifiedEmployees.Add(employeeId);

            _notificationCounts.TryGetValue(
                employeeId,
                out int count
            );

            _notificationCounts[employeeId] = count + 1;
        }

        Console.WriteLine($"[AttendX Event] {message}");
    }

    public List<Notification> GetAll()
    {
        lock (_lock)
        {
            return _notifications
                .OrderByDescending(n => n.CreatedAt)
                .ToList();
        }
    }

    public int GetNotificationCount(int employeeId)
    {
        lock (_lock)
        {
            return _notificationCounts.GetValueOrDefault(
                employeeId
            );
        }
    }

    public int GetNotifiedEmployeeCount()
    {
        lock (_lock)
        {
            return _notifiedEmployees.Count;
        }
    }
}