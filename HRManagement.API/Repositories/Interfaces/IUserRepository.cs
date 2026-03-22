using HRManagement.API.Models.Domain;

namespace HRManagement.API.Repositories.Interfaces;

public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int userId);
    Task<(int NewId, bool IsDuplicate)> CreateAsync(string username, string passwordHash, int roleId);
    Task UpdateStatusAsync(int userId, bool isActive);
    Task DeleteAsync(int userId);
    Task<IEnumerable<Role>> GetRolesAsync();
}
