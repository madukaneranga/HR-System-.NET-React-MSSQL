using System.Data;
using Dapper;
using HRManagement.API.Infrastructure;
using HRManagement.API.Models.Domain;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DatabaseConnectionFactory _factory;

    public UserRepository(DatabaseConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<User>(
            "sp_GetUsers",
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<User?> GetByIdAsync(int userId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "sp_GetUserById",
            new { UserId = userId },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<(int NewId, bool IsDuplicate)> CreateAsync(
        string username, string passwordHash, int roleId)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("Username",     username);
        param.Add("PasswordHash", passwordHash);
        param.Add("RoleId",       roleId);
        param.Add("NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_CreateUser",
            param,
            commandType: CommandType.StoredProcedure
        );

        var newId = param.Get<int>("NewId");
        return (newId, newId == -1);
    }

    public async Task UpdateStatusAsync(int userId, bool isActive)
    {
        using var conn = await _factory.CreateConnectionAsync();
        await conn.ExecuteAsync(
            "sp_UpdateUserStatus",
            new { UserId = userId, IsActive = isActive },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task DeleteAsync(int userId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        await conn.ExecuteAsync(
            "sp_DeleteUser",
            new { UserId = userId },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<IEnumerable<Role>> GetRolesAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<Role>(
            "sp_GetRoles",
            commandType: CommandType.StoredProcedure
        );
    }
}
