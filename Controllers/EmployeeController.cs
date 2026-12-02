
using AttendX.Data;
using AttendX.Interfaces;
using AttendX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AttendX.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeService _service;
    private readonly ApplicationDbContext _context;

    public EmployeeController(
        IEmployeeService service,
        ApplicationDbContext context)
    {
        _service = service;
        _context = context;
    }

    // Display and search employees
    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;

        var employees = string.IsNullOrWhiteSpace(search)
            ? await _service.GetAllAsync()
            : await _service.SearchAsync(search);

        return View(employees);
    }

    // Display employee details
    public async Task<IActionResult> Details(int id)
    {
        var employee = await _service.GetByIdAsync(id);

        if (employee == null)
            return NotFound();

        return View(employee);
    }

    // Registration form
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDepartments();

        return View(new Employee());
    }

    // Save employee
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("EmployeeCode,Name,Email,Phone,Designation,DepartmentId,JoiningDate")]
        Employee employee)
    {
        employee.EmployeeId = 0;
        employee.IsActive = true;
        employee.LeaveBalance = 20;

        await ValidateDepartment(employee.DepartmentId);

        if (ModelState.IsValid)
        {
            try
            {
                await _service.AddAsync(employee);

                TempData["Success"] =
                    "Employee registered successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "", "Unable to save employee. Check for duplicate records."
                );
            }
        }

        await LoadDepartments(employee.DepartmentId);

        return View(employee);
    }

    // Edit form
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _service.GetByIdAsync(id);

        if (employee == null)
            return NotFound();

        await LoadDepartments(employee.DepartmentId);

        return View(employee);
    }

    // Update employee
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("EmployeeId,EmployeeCode,Name,Email,Phone,Designation,DepartmentId,JoiningDate,IsActive")]
        Employee employee)
    {
        if (id != employee.EmployeeId)
            return BadRequest();

        await ValidateDepartment(employee.DepartmentId);

        if (ModelState.IsValid)
        {
            try
            {
                await _service.UpdateAsync(employee);

                TempData["Success"] =
                    "Employee updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "", "Unable to update employee."
                );
            }
        }

        await LoadDepartments(employee.DepartmentId);

        return View(employee);
    }

    // Soft deletion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);

            TempData["Success"] =
                "Employee deactivated successfully.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDepartments(
        int? selectedId = null)
    {
        var departments = await _context.Departments
            .OrderBy(d => d.Name)
            .ToListAsync();

        ViewBag.Departments = new SelectList(
            departments,
            "DepartmentId",
            "Name",
            selectedId
        );
    }

    private async Task ValidateDepartment(int id)
    {
        if (!await _context.Departments.AnyAsync(
            d => d.DepartmentId == id))
        {
            ModelState.AddModelError(
                "DepartmentId",
                "Please select a valid department."
            );
        }
    }
}
