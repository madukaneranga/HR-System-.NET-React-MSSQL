using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AllRoles")]
public class ReportController : ControllerBase
{
    private readonly IReportRepository _repo;
    private readonly ICacheService     _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public ReportController(IReportRepository repo, ICacheService cache)
    {
        _repo  = repo;
        _cache = cache;
    }

    [HttpGet("employees")]
    [ResponseCache(Duration = 300, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> GetEmployeeReport()
    {
        if (_cache.TryGet<IEnumerable<EmployeeReportDto>>(CacheKeys.EmployeeReport, out var cached))
        {
            return Ok(ApiResponse<IEnumerable<EmployeeReportDto>>.Ok(cached!));
        }

        var report = await _repo.GetEmployeeReportAsync();
        _cache.Set(CacheKeys.EmployeeReport, report, CacheDuration);

        return Ok(ApiResponse<IEnumerable<EmployeeReportDto>>.Ok(report));
    }
}
