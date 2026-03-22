using Dapper;
using HRManagement.API.Infrastructure;
using HRManagement.API.Models.Domain;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly DatabaseConnectionFactory _factory;

    public AuthRepository(DatabaseConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<User>(
            "sp_GetUserByUsername",
            new { Username = username },
            commandType: System.Data.CommandType.StoredProcedure
        );
    }
}
