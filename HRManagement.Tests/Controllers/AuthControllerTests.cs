using FluentAssertions;
using HRManagement.API.Controllers;
using HRManagement.API.Models.Domain;
using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Xunit;
using Moq;

namespace HRManagement.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthRepository>  _authRepoMock  = new();
    private readonly Mock<ITokenService>    _tokenMock     = new();
    private readonly Mock<ILogger<AuthController>> _logMock = new();

    private AuthController CreateController() =>
        new(_authRepoMock.Object, _tokenMock.Object, _logMock.Object);

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        // Arrange
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123", 4);
        var user = new User
        {
            UserId       = 1,
            Username     = "admin",
            PasswordHash = passwordHash,
            IsActive     = true,
            RoleId       = 1,
            RoleName     = "Admin"
        };

        _authRepoMock
            .Setup(r => r.GetUserByUsernameAsync("admin"))
            .ReturnsAsync(user);

        _tokenMock
            .Setup(t => t.GenerateToken(It.IsAny<User>()))
            .Returns("mock.jwt.token");

        _tokenMock
            .Setup(t => t.GetExpiry())
            .Returns(DateTime.UtcNow.AddHours(8));

        var controller = CreateController();

        // Act
        var result = await controller.Login(new AuthRequest("admin", "Admin@123"));

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var ok   = (OkObjectResult)result;
        var resp = ok.Value as ApiResponse<AuthResponse>;
        resp.Should().NotBeNull();
        resp!.Success.Should().BeTrue();
        resp.Data!.Token.Should().Be("mock.jwt.token");
        resp.Data.Username.Should().Be("admin");
        resp.Data.Role.Should().Be("Admin");
    }

    [Fact]
    public async Task Login_UserNotFound_ReturnsUnauthorized()
    {
        // Arrange
        _authRepoMock
            .Setup(r => r.GetUserByUsernameAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        var controller = CreateController();

        // Act
        var result = await controller.Login(new AuthRequest("unknown", "pass"));

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        var user = new User
        {
            UserId       = 1,
            Username     = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct_pass", 4),
            IsActive     = true,
            RoleName     = "Admin"
        };

        _authRepoMock
            .Setup(r => r.GetUserByUsernameAsync("admin"))
            .ReturnsAsync(user);

        var controller = CreateController();

        // Act
        var result = await controller.Login(new AuthRequest("admin", "wrong_pass"));

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_InactiveUser_ReturnsUnauthorized()
    {
        // Arrange
        var user = new User
        {
            UserId   = 2,
            Username = "inactive",
            IsActive = false,
            RoleName = "User",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pass", 4)
        };

        _authRepoMock
            .Setup(r => r.GetUserByUsernameAsync("inactive"))
            .ReturnsAsync(user);

        var controller = CreateController();

        // Act
        var result = await controller.Login(new AuthRequest("inactive", "pass"));

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Login_EmptyCredentials_ReturnsBadRequest()
    {
        // Arrange
        var controller = CreateController();

        // Act
        var result = await controller.Login(new AuthRequest("", ""));

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
    }
}
