using HRManagement.API.Models.DTOs;

namespace HRManagement.API.Repositories.Interfaces;

public interface IReportRepository
{
    Task<IEnumerable<EmployeeReportDto>> GetEmployeeReportAsync();
}
