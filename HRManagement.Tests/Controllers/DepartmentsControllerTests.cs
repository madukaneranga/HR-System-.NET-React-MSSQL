using FluentAssertions;
using HRManagement.API.Controllers;
using HRManagement.API.Models.Domain;
using HRManagement.API.Models.DTOs;
using HRManagement.API.Repositories.Interfaces;
using HRManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HRManagement.Tests.Controllers;

public class DepartmentsControllerTests
{
    private readonly Mock<IDepartmentRepository>        _repoMock  = new();
    private readonly Mock<ICacheService>                _cacheMock = new();
    private readonly Mock<ILogger<DepartmentsController>> _logMock = new();

    private DepartmentsController CreateController() =>
        new(_repoMock.Object, _cacheMock.Object, _logMock.Object);

    private void SetupCacheMiss<T>(string key)
    {
        T? val = default;
        _cacheMock
            .Setup(c => c.TryGet<T>(key, out val))
            .Returns(false);
    }

    [Fact]
    public async Task GetAll_ReturnsDepartments_WhenNotCached()
    {
        // Arrange
        SetupCacheMiss<IEnumerable<DepartmentDto>>(CacheKeys.Departments);

        var departments = new List<Department>
        {
            new() { DepartmentId = 1, DepartmentCode = "ENG", DepartmentName = "Engineering", CreatedAt = DateTime.UtcNow },
            new() { DepartmentId = 2, DepartmentCode = "HR",  DepartmentName = "Human Resources", CreatedAt = DateTime.UtcNow }
        };

        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(departments);
        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var ok   = (OkObjectResult)result;
        var resp = ok.Value as ApiResponse<IEnumerable<DepartmentDto>>;
        resp.Should().NotBeNull();
        resp!.Success.Should().BeTrue();
        resp.Data.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ReturnsCached_WhenCacheHit()
    {
        // Arrange
        var cached = new List<DepartmentDto>
        {
            new() { DepartmentId = 1, DepartmentCode = "ENG", DepartmentName = "Engineering" }
        };

        IEnumerable<DepartmentDto>? outVal = cached;
        _cacheMock
            .Setup(c => c.TryGet<IEnumerable<DepartmentDto>>(CacheKeys.Departments, out outVal))
            .Returns(true);

        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        _repoMock.Verify(r => r.GetAllAsync(), Times.Never);
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        // Arrange
        SetupCacheMiss<DepartmentDto>(CacheKeys.Department(99));
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Department?)null);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(99);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        // Arrange
        SetupCacheMiss<DepartmentDto>(CacheKeys.Department(1));
        _repoMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Department { DepartmentId = 1, DepartmentCode = "ENG", DepartmentName = "Engineering" });

        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task Create_ReturnsCreated_WhenValid()
    {
        // Arrange
        _repoMock.Setup(r => r.CreateAsync("ENG", "Engineering"))
                 .ReturnsAsync((5, false));

        var controller = CreateController();
        var dto = new CreateDepartmentDto { DepartmentCode = "ENG", DepartmentName = "Engineering" };

        // Act
        var result = await controller.Create(dto);

        // Assert
        result.Should().BeOfType<CreatedAtActionResult>();
    }

    [Fact]
    public async Task Create_ReturnsConflict_WhenDuplicateCode()
    {
        // Arrange
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<string>(), It.IsAny<string>()))
                 .ReturnsAsync((-1, true));

        var controller = CreateController();
        var dto = new CreateDepartmentDto { DepartmentCode = "ENG", DepartmentName = "Engineering" };

        // Act
        var result = await controller.Create(dto);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenNotExists()
    {
        // Arrange
        _repoMock.Setup(r => r.DeleteAsync(99)).ReturnsAsync(0);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(99);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Delete_ReturnsOk_WhenDeleted()
    {
        // Arrange
        _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(1);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(1);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        _cacheMock.Verify(c => c.Remove(CacheKeys.Departments), Times.Once);
    }
}
