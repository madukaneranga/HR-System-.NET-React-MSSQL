using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepo;
    private readonly ITokenService   _tokenService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthRepository authRepo,
        ITokenService tokenService,
        ILogger<AuthController> logger)
    {
        _authRepo     = authRepo;
        _tokenService = tokenService;
        _logger       = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AuthResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(ApiResponse<object>.Fail("Username and password are required."));
        }

        // Normalize username
        var username = request.Username.Trim().ToLowerInvariant();
        var user     = await _authRepo.GetUserByUsernameAsync(username);

        // Validate user exists & active
        if (user is null || !user.IsActive)
        {
            _logger.LogWarning("Login failed for username: {Username}", username);
            return Unauthorized(ApiResponse<object>.Fail("We couldn’t find an active account with that username. Please check your credentials or ask your administrator for help."));
        }

        // Verify password hash (BCrypt)
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Invalid password attempt for username: {Username}", username);
            return Unauthorized(ApiResponse<object>.Fail("The password is incorrect. Please try again."));
        }

        var token  = _tokenService.GenerateToken(user);
        var expiry = _tokenService.GetExpiry();

        var response = new AuthResponse(
            Token:    token,
            Username: user.Username,
            Role:     user.RoleName,
            UserId:   user.UserId,
            Expiry:   expiry
        );

        _logger.LogInformation("User {Username} logged in successfully.", username);
        return Ok(ApiResponse<AuthResponse>.Ok(response, "Login successful."));
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(200)]
    public IActionResult GetCurrentUser()
    {
        var userId   = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var username = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        var role     = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        return Ok(ApiResponse<object>.Ok(new { UserId = userId, Username = username, Role = role }));
    }
}
