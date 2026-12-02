using AttendX.Data;
using AttendX.Interfaces;
using AttendX.Models;
using Microsoft.EntityFrameworkCore;

namespace AttendX.Services;

public class EmployeeService : IEmployeeService
{
    private readonly ApplicationDbContext _context;

    public EmployeeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _context.Employees
            .Include(e => e.Department)
            .OrderBy(e => e.Name)
            .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _context.Employees
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.EmployeeId == id);
    }

    public async Task AddAsync(Employee employee)
    {
        bool exists = await _context.Employees.AnyAsync(
            e => e.EmployeeCode == employee.EmployeeCode
            || e.Email == employee.Email
        );

        if (exists)
        {
            throw new InvalidOperationException(
                "Employee code or email already exists."
            );
        }

        _context.Employees.Add(employee);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        var existing = await _context.Employees
            .FindAsync(employee.EmployeeId);

        if (existing == null)
        {
            throw new InvalidOperationException(
                "Employee not found."
            );
        }

        bool duplicate = await _context.Employees.AnyAsync(
            e => e.EmployeeId != employee.EmployeeId
            && (e.EmployeeCode == employee.EmployeeCode
            || e.Email == employee.Email)
        );

        if (duplicate)
        {
            throw new InvalidOperationException(
                "Employee code or email already exists."
            );
        }

        existing.Name = employee.Name;
        existing.EmployeeCode = employee.EmployeeCode;
        existing.Email = employee.Email;
        existing.Phone = employee.Phone;
        existing.Designation = employee.Designation;
        existing.DepartmentId = employee.DepartmentId;
        existing.JoiningDate = employee.JoiningDate;
        existing.IsActive = employee.IsActive;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _context.Employees.FindAsync(id);

        if (employee == null)
        {
            throw new InvalidOperationException(
                "Employee not found."
            );
        }

        employee.IsActive = false;

        await _context.SaveChangesAsync();
    }

    public async Task<List<Employee>> SearchAsync(
        string keyword
    )
    {
        keyword = keyword.Trim();

        return await _context.Employees
            .Include(e => e.Department)
            .Where(e =>
                e.Name.Contains(keyword)
                || e.EmployeeCode.Contains(keyword)
                || e.Email.Contains(keyword))
            .ToListAsync();
    }
}