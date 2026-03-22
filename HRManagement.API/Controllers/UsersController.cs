using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "AdminOnly")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repo;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserRepository repo, ILogger<UsersController> logger)
    {
        _repo   = repo;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _repo.GetAllAsync();
        var dtos  = users.Select(u => new UserDto
        {
            UserId    = u.UserId,
            Username  = u.Username,
            IsActive  = u.IsActive,
            CreatedAt = u.CreatedAt,
            RoleId    = u.RoleId,
            RoleName  = u.RoleName
        });
        return Ok(ApiResponse<IEnumerable<UserDto>>.Ok(dtos));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user is null) return NotFound(ApiResponse<object>.Fail($"We couldn’t find user #{id}. It might have been deleted."));

        return Ok(ApiResponse<UserDto>.Ok(new UserDto
        {
            UserId    = user.UserId,
            Username  = user.Username,
            IsActive  = user.IsActive,
            CreatedAt = user.CreatedAt,
            RoleId    = user.RoleId,
            RoleName  = user.RoleName
        }));
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 11);
        var username     = dto.Username.Trim().ToLowerInvariant();

        var (newId, isDuplicate) = await _repo.CreateAsync(username, passwordHash, dto.RoleId);

        if (isDuplicate)
        {
            return Conflict(ApiResponse<object>.Fail($"That username is already taken. Please choose another one."));
        }

        _logger.LogInformation("Admin created user: {Username}, Role: {RoleId}", username, dto.RoleId);
        return CreatedAtAction(nameof(GetById), new { id = newId },
            ApiResponse<object>.Ok(new { userId = newId }, "User created successfully."));
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateUserStatusDto dto)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user is null) return NotFound(ApiResponse<object>.Fail($"User {id} not found."));

        await _repo.UpdateStatusAsync(id, dto.IsActive);

        _logger.LogInformation("User {UserId} status changed to {IsActive}", id, dto.IsActive);
        return Ok(ApiResponse<object>.Ok(null!, $"User has been {(dto.IsActive ? "activated" : "deactivated")} successfully."));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user is null) return NotFound(ApiResponse<object>.Fail($"User {id} not found."));

        if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(ApiResponse<object>.Fail("The system owner account cannot be deleted for safety reasons."));
        }

        await _repo.DeleteAsync(id);
        _logger.LogInformation("User deleted: Id={UserId}", id);
        return Ok(ApiResponse<object>.Ok(null!, "User deleted successfully."));
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _repo.GetRolesAsync();
        var dtos  = roles.Select(r => new RoleDto { RoleId = r.RoleId, RoleName = r.RoleName });
        return Ok(ApiResponse<IEnumerable<RoleDto>>.Ok(dtos));
    }
}
