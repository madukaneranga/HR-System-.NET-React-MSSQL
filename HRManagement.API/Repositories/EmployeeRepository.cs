using System.Data;
using Dapper;
using HRManagement.API.Infrastructure;
using HRManagement.API.Models.Domain;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly DatabaseConnectionFactory _factory;

    public EmployeeRepository(DatabaseConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<Employee>(
            "sp_GetEmployees",
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<Employee?> GetByIdAsync(int employeeId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryFirstOrDefaultAsync<Employee>(
            "sp_GetEmployeeById",
            new { EmployeeId = employeeId },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<(int NewId, bool IsDuplicate)> CreateAsync(Employee employee)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("FirstName",    employee.FirstName);
        param.Add("LastName",     employee.LastName);
        param.Add("EmailAddress", employee.EmailAddress);
        param.Add("DateOfBirth",  employee.DateOfBirth);
        param.Add("Salary",       employee.Salary);
        param.Add("NewId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_CreateEmployee",
            param,
            commandType: CommandType.StoredProcedure
        );

        var newId = param.Get<int>("NewId");
        return (newId, newId == -1);
    }

    public async Task<(int RowsAffected, bool IsDuplicate)> UpdateAsync(Employee employee)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("EmployeeId",   employee.EmployeeId);
        param.Add("FirstName",    employee.FirstName);
        param.Add("LastName",     employee.LastName);
        param.Add("EmailAddress", employee.EmailAddress);
        param.Add("DateOfBirth",  employee.DateOfBirth);
        param.Add("Salary",       employee.Salary);
        param.Add("RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_UpdateEmployee",
            param,
            commandType: CommandType.StoredProcedure
        );

        var rows = param.Get<int>("RowsAffected");
        return (rows, rows == -1);
    }

    public async Task<int> DeleteAsync(int employeeId)
    {
        using var conn = await _factory.CreateConnectionAsync();

        var param = new DynamicParameters();
        param.Add("EmployeeId",   employeeId);
        param.Add("RowsAffected", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await conn.ExecuteAsync(
            "sp_DeleteEmployee",
            param,
            commandType: CommandType.StoredProcedure
        );

        return param.Get<int>("RowsAffected");
    }

    public async Task AssignDepartmentsAsync(int employeeId, IEnumerable<int> departmentIds)
    {
        using var conn = await _factory.CreateConnectionAsync();
        var idsString  = string.Join(",", departmentIds);

        await conn.ExecuteAsync(
            "sp_AssignEmployeeDepartments",
            new { EmployeeId = employeeId, DepartmentIds = idsString },
            commandType: CommandType.StoredProcedure
        );
    }

    public async Task<IEnumerable<Department>> GetEmployeeDepartmentsAsync(int employeeId)
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<Department>(
            "sp_GetEmployeeDepartments",
            new { EmployeeId = employeeId },
            commandType: CommandType.StoredProcedure
        );
    }
}
