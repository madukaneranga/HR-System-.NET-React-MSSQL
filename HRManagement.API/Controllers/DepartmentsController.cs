using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentRepository _repo;
    private readonly ICacheService         _cache;
    private readonly ILogger<DepartmentsController> _logger;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public DepartmentsController(
        IDepartmentRepository repo,
        ICacheService cache,
        ILogger<DepartmentsController> logger)
    {
        _repo   = repo;
        _cache  = cache;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = "AllRoles")]
    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
    public async Task<IActionResult> GetAll()
    {
        if (_cache.TryGet<IEnumerable<DepartmentDto>>(CacheKeys.Departments, out var cached))
        {
            return Ok(ApiResponse<IEnumerable<DepartmentDto>>.Ok(cached!));
        }

        var departments = await _repo.GetAllAsync();
        var dtos = departments.Select(d => new DepartmentDto
        {
            DepartmentId   = d.DepartmentId,
            DepartmentCode = d.DepartmentCode,
            DepartmentName = d.DepartmentName,
            CreatedAt      = d.CreatedAt
        });

        _cache.Set(CacheKeys.Departments, dtos, CacheDuration);
        return Ok(ApiResponse<IEnumerable<DepartmentDto>>.Ok(dtos));
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = "AllRoles")]
    public async Task<IActionResult> GetById(int id)
    {
        if (_cache.TryGet<DepartmentDto>(CacheKeys.Department(id), out var cached))
        {
            return Ok(ApiResponse<DepartmentDto>.Ok(cached!));
        }

        var dept = await _repo.GetByIdAsync(id);
        if (dept is null) return NotFound(ApiResponse<object>.Fail($"We couldn’t find department #{id}. It may have been deleted or the ID might be wrong."));

        var dto = new DepartmentDto
        {
            DepartmentId   = dept.DepartmentId,
            DepartmentCode = dept.DepartmentCode,
            DepartmentName = dept.DepartmentName,
            CreatedAt      = dept.CreatedAt
        };

        _cache.Set(CacheKeys.Department(id), dto, CacheDuration);
        return Ok(ApiResponse<DepartmentDto>.Ok(dto));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrHR")]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
    {
        // Normalize code to uppercase
        dto.DepartmentCode = dto.DepartmentCode.ToUpperInvariant();

        var (newId, isDuplicate) = await _repo.CreateAsync(dto.DepartmentCode, dto.DepartmentName);

        if (isDuplicate)
        {
            return Conflict(ApiResponse<object>.Fail(
                $"A department with code '{dto.DepartmentCode}' already exists. Pick a different, unique code."));
        }

        // Invalidate cache
        _cache.Remove(CacheKeys.Departments);

        _logger.LogInformation("Department created: Id={Id}, Code={Code}", newId, dto.DepartmentCode);

        var created = new DepartmentDto
        {
            DepartmentId   = newId,
            DepartmentCode = dto.DepartmentCode,
            DepartmentName = dto.DepartmentName,
            CreatedAt      = DateTime.UtcNow
        };

        return CreatedAtAction(nameof(GetById), new { id = newId },
            ApiResponse<DepartmentDto>.Ok(created, "Department created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOrHR")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDepartmentDto dto)
    {
        dto.DepartmentCode = dto.DepartmentCode.ToUpperInvariant();

        var (rows, isDuplicate) = await _repo.UpdateAsync(id, dto.DepartmentCode, dto.DepartmentName);

        if (isDuplicate)
        {
            return Conflict(ApiResponse<object>.Fail(
                $"Department code '{dto.DepartmentCode}' is already taken by another department. Please choose a different code."));
        }

        if (rows == 0)
        {
            return NotFound(ApiResponse<object>.Fail($"Department #{id} could not be found. It may have been removed."));
        }

        // Invalidate caches
        _cache.Remove(CacheKeys.Departments);
        _cache.Remove(CacheKeys.Department(id));

        _logger.LogInformation("Department updated: Id={Id}", id);
        return Ok(ApiResponse<object>.Ok(null!, "Department updated successfully. Nice work!"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var rows = await _repo.DeleteAsync(id);

        if (rows == 0)
        {
            return NotFound(ApiResponse<object>.Fail($"Department {id} not found."));
        }

        _cache.Remove(CacheKeys.Departments);
        _cache.Remove(CacheKeys.Department(id));

        _logger.LogInformation("Department deleted: Id={Id}", id);
        return Ok(ApiResponse<object>.Ok(null!, "Department removed successfully."));
    }
}
