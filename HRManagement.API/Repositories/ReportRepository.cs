using System.Data;
using Dapper;
using HRManagement.API.Infrastructure;
using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;

namespace HRManagement.API.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly DatabaseConnectionFactory _factory;

    public ReportRepository(DatabaseConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<EmployeeReportDto>> GetEmployeeReportAsync()
    {
        using var conn = await _factory.CreateConnectionAsync();
        return await conn.QueryAsync<EmployeeReportDto>(
            "sp_GetEmployeeReport",
            commandType: CommandType.StoredProcedure
        );
    }
}
