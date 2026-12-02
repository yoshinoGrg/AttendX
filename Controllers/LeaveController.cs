using AttendX.Interfaces;
using AttendX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AttendX.Controllers;

public class LeaveController : Controller
{
    private readonly ILeaveService _leave;
    private readonly IEmployeeService _employees;

    public LeaveController(
        ILeaveService leave,
        IEmployeeService employees)
    {
        _leave = leave;
        _employees = employees;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _leave.GetAllAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadEmployees();

        return View(new LeaveRequest
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("EmployeeId,LeaveType,StartDate,EndDate,Reason")]
        LeaveRequest request)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _leave.ApplyAsync(request);

                TempData["Success"] =
                    "Leave application submitted successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        await LoadEmployees(request.EmployeeId);

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        try
        {
            await _leave.ApproveAsync(id);

            TempData["Success"] =
                "Leave request approved successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        try
        {
            await _leave.RejectAsync(id);

            TempData["Success"] =
                "Leave request rejected.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadEmployees(int? selectedId = null)
    {
        var employees = (await _employees.GetAllAsync())
            .Where(e => e.IsActive)
            .ToList();

        ViewBag.Employees = new SelectList(
            employees,
            "EmployeeId",
            "Name",
            selectedId
        );
    }
}