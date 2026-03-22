using System.Data;
using Dapper;
using HRManagement.API.Infrastructure;
using HRManagement.API.Models.Domain;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly DatabaseConnectionFactory _factory;

    public DepartmentRepository(DatabaseConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<Department>(
            "sp_GetDepartments",
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<Department?> GetByIdAsync(int departmentId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<Department>(
            "sp_GetDepartmentById",
            new { DepartmentId = departmentId },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<(int NewId, bool IsDuplicate)> CreateAsync(string code, string name)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("DepartmentCode", code);
        param.Add("DepartmentName", name);
        param.Add("NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_CreateDepartment",
            param,
            commandType: CommandType.StoredProcedure
        );

        var newId = param.Get<int>("NewId");
        return (newId, newId == -1);
    }

    public async Task<(int RowsAffected, bool IsDuplicate)> UpdateAsync(int id, string code, string name)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("DepartmentId",   id);
        param.Add("DepartmentCode", code);
        param.Add("DepartmentName", name);
        param.Add("RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_UpdateDepartment",
            param,
            commandType: CommandType.StoredProcedure
        );

        var rows = param.Get<int>("RowsAffected");
        return (rows, rows == -1);
    }

    public async Task<int> DeleteAsync(int departmentId)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("DepartmentId",  departmentId);
        param.Add("RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_DeleteDepartment",
            param,
            commandType: CommandType.StoredProcedure
        );

        return param.Get<int>("RowsAffected");
    }
}
