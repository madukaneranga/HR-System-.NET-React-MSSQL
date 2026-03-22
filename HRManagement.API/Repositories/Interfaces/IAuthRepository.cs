using HRManagement.API.Models.Domain;

namespace HRManagement.API.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<User?> GetUserByUsernameAsync(string username);
}
