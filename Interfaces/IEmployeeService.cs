using AttendX.Models;

namespace AttendX.Interfaces;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task AddAsync(Employee employee);

    Task UpdateAsync(Employee employee);

    Task DeleteAsync(int id);

    Task<List<Employee>> SearchAsync(string keyword);
}