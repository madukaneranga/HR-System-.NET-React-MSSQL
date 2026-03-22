using HRManagement.API.Models.Domain;
using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _repo;
    private readonly ICacheService       _cache;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(
        IEmployeeRepository repo,
        ICacheService cache,
        ILogger<EmployeesController> logger)
    {
        _repo   = repo;
        _cache  = cache;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Policy = "AllRoles")]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _repo.GetAllAsync();
        var dtos = MapToDtos(employees);
        return Ok(ApiResponse<IEnumerable<EmployeeDto>>.Ok(dtos));
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = "AllRoles")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _repo.GetByIdAsync(id);
        if (employee is null)
            return NotFound(ApiResponse<object>.Fail($"We couldn’t locate employee #{id}. It may have been removed or the ID is incorrect."));

        return Ok(ApiResponse<EmployeeDto>.Ok(MapToDto(employee)));
    }

    [HttpPost]
    [Authorize(Policy = "AdminOrHR")]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName    = dto.FirstName.Trim(),
            LastName     = dto.LastName.Trim(),
            EmailAddress = dto.EmailAddress.Trim().ToLowerInvariant(),
            DateOfBirth  = dto.DateOfBirth,
            Salary       = dto.Salary
        };

        var (newId, isDuplicate) = await _repo.CreateAsync(employee);

        if (isDuplicate)
        {
            return Conflict(ApiResponse<object>.Fail(
                "This email is already in use by another employee. Please use a different email address."));
        }

        // Assign departments if any
        if (dto.DepartmentIds.Count > 0)
        {
            await _repo.AssignDepartmentsAsync(newId, dto.DepartmentIds);
        }

        // Invalidate report cache
        _cache.Remove(CacheKeys.EmployeeReport);

        _logger.LogInformation("Employee created: Id={Id}, Email={Email}", newId, employee.EmailAddress);
        return CreatedAtAction(nameof(GetById), new { id = newId },
            ApiResponse<object>.Ok(new { employeeId = newId }, "Employee created successfully."));
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOrHR")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeDto dto)
    {
        var employee = new Employee
        {
            EmployeeId   = id,
            FirstName    = dto.FirstName.Trim(),
            LastName     = dto.LastName.Trim(),
            EmailAddress = dto.EmailAddress.Trim().ToLowerInvariant(),
            DateOfBirth  = dto.DateOfBirth,
            Salary       = dto.Salary
        };

        var (rows, isDuplicate) = await _repo.UpdateAsync(employee);

        if (isDuplicate)
        {
            return Conflict(ApiResponse<object>.Fail(
                "This email is already registered with a different employee. Please confirm or choose another email."));
        }

        if (rows == 0)
        {
            return NotFound(ApiResponse<object>.Fail($"Employee #{id} could not be found. It may have already been removed."));
        }

        // Re-assign departments (replace strategy)
        await _repo.AssignDepartmentsAsync(id, dto.DepartmentIds);

        _cache.Remove(CacheKeys.Employee(id));
        _cache.Remove(CacheKeys.EmployeeReport);

        _logger.LogInformation("Employee updated: Id={Id}", id);
        return Ok(ApiResponse<object>.Ok(null!, "Employee profile updated successfully."));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var rows = await _repo.DeleteAsync(id);
        if (rows == 0)
            return NotFound(ApiResponse<object>.Fail($"Employee {id} not found."));

        _cache.Remove(CacheKeys.Employee(id));
        _cache.Remove(CacheKeys.EmployeeReport);

        _logger.LogInformation("Employee deleted: Id={Id}", id);
        return Ok(ApiResponse<object>.Ok(null!, "Employee record removed successfully."));
    }

    [HttpGet("{id:int}/departments")]
    [Authorize(Policy = "AllRoles")]
    public async Task<IActionResult> GetDepartments(int id)
    {
        var departments = await _repo.GetEmployeeDepartmentsAsync(id);
        var dtos = departments.Select(d => new DepartmentDto
        {
            DepartmentId   = d.DepartmentId,
            DepartmentCode = d.DepartmentCode,
            DepartmentName = d.DepartmentName
        });
        return Ok(ApiResponse<IEnumerable<DepartmentDto>>.Ok(dtos));
    }

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        EmployeeId    = e.EmployeeId,
        FirstName     = e.FirstName,
        LastName      = e.LastName,
        EmailAddress  = e.EmailAddress,
        DateOfBirth   = e.DateOfBirth,
        Age           = e.Age, // calculated by SP
        Salary        = e.Salary,
        CreatedAt     = e.CreatedAt,
        UpdatedAt     = e.UpdatedAt,
        Departments   = e.Departments,
        DepartmentIds = e.DepartmentIds
    };

    private static IEnumerable<EmployeeDto> MapToDtos(IEnumerable<Employee> employees)
        => employees.Select(MapToDto);
}
