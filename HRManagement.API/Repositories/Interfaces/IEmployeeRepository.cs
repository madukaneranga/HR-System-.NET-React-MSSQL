using HRManagement.API.Models.Domain;

namespace HRManagement.API.Repositories.Interfaces;

public interface IEmployeeRepository
{
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int employeeId);
    Task<(int NewId, bool IsDuplicate)> CreateAsync(Employee employee);
    Task<(int RowsAffected, bool IsDuplicate)> UpdateAsync(Employee employee);
    Task<int> DeleteAsync(int employeeId);
    Task AssignDepartmentsAsync(int employeeId, IEnumerable<int> departmentIds);
    Task<IEnumerable<Department>> GetEmployeeDepartmentsAsync(int employeeId);
}
