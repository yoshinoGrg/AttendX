using AttendX.Services;
using Microsoft.AspNetCore.Mvc;

namespace AttendX.Controllers;

public class NotificationController : Controller
{
    private readonly NotificationService _notifications;

    public NotificationController(
        NotificationService notifications)
    {
        _notifications = notifications;
    }

    public IActionResult Index()
    {
        ViewBag.TotalNotifiedEmployees =
            _notifications.GetNotifiedEmployeeCount();

        return View(_notifications.GetAll());
    }
}