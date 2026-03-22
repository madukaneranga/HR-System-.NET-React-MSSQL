using HRManagement.API.Models.Domain;

namespace HRManagement.API.Repositories.Interfaces;

public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int departmentId);
    Task<(int NewId, bool IsDuplicate)> CreateAsync(string code, string name);
    Task<(int RowsAffected, bool IsDuplicate)> UpdateAsync(int id, string code, string name);
    Task<int> DeleteAsync(int departmentId);
}
