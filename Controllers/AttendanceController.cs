using AttendX.Interfaces;
using AttendX.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AttendX.Controllers;

public class AttendanceController : Controller
{
    private readonly IAttendanceService _attendance;
    private readonly IEmployeeService _employees;

    public AttendanceController(
        IAttendanceService attendance,
        IEmployeeService employees)
    {
        _attendance = attendance;
        _employees = employees;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _employees.GetAllAsync();

        var records = await _attendance.GetAllAsync();

        var model = new AttendanceViewModel
        {
            Date = DateTime.Today,

            Employees = employees
                .Where(e => e.IsActive)
                .ToList(),

            Records = records
                .Where(a => a.Date == DateTime.Today)
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckIn(int employeeId)
    {
        try
        {
            await _attendance.CheckInAsync(employeeId);

            TempData["Success"] =
                "Employee checked in successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int employeeId)
    {
        try
        {
            await _attendance.CheckOutAsync(employeeId);

            TempData["Success"] =
                "Employee checked out successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> History(
        int? employeeId,
        DateTime? date)
    {
        var records = employeeId.HasValue
            ? await _attendance.GetByEmployeeAsync(
                employeeId.Value)
            : await _attendance.GetAllAsync();

        if (date.HasValue)
        {
            records = records
                .Where(a => a.Date == date.Value.Date)
                .ToList();
        }

        ViewBag.Employees = await _employees.GetAllAsync();
        ViewBag.EmployeeId = employeeId;
        ViewBag.Date = date?.ToString("yyyy-MM-dd");

        return View(records);
    }
}