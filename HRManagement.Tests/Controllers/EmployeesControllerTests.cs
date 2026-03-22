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

public class EmployeesControllerTests
{
    private readonly Mock<IEmployeeRepository>          _repoMock  = new();
    private readonly Mock<ICacheService>                _cacheMock = new();
    private readonly Mock<ILogger<EmployeesController>> _logMock   = new();

    private EmployeesController CreateController() =>
        new(_repoMock.Object, _cacheMock.Object, _logMock.Object);

    private static Employee SampleEmployee(int id = 1) => new()
    {
        EmployeeId   = id,
        FirstName    = "John",
        LastName     = "Doe",
        EmailAddress = "john.doe@example.com",
        DateOfBirth  = new DateTime(1990, 5, 15),
        Salary       = 75000m,
        Age          = 35,
        Departments  = "Engineering",
        DepartmentIds = "1",
        CreatedAt    = DateTime.UtcNow
    };

    [Fact]
    public async Task GetAll_ReturnsOk_WithEmployeeList()
    {
        // Arrange
        _repoMock.Setup(r => r.GetAllAsync())
                 .ReturnsAsync(new List<Employee> { SampleEmployee() });

        var controller = CreateController();

        // Act
        var result = await controller.GetAll();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var ok   = (OkObjectResult)result;
        var resp = ok.Value as ApiResponse<IEnumerable<EmployeeDto>>;
        resp!.Data.Should().HaveCount(1);
        resp.Data!.First().FirstName.Should().Be("John");
    }

    [Fact]
    public async Task GetById_ReturnsEmployee_WhenExists()
    {
        // Arrange
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(SampleEmployee(1));
        var controller = CreateController();

        // Act
        var result = await controller.GetById(1);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        // Arrange
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Employee?)null);
        var controller = CreateController();

        // Act
        var result = await controller.GetById(99);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Create_ReturnsCreated_WithDepartmentAssignment()
    {
        // Arrange
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Employee>()))
                 .ReturnsAsync((10, false));

        _repoMock.Setup(r => r.AssignDepartmentsAsync(10, It.IsAny<IEnumerable<int>>()))
                 .Returns(Task.CompletedTask);

        var controller = CreateController();
        var dto = new CreateEmployeeDto
        {
            FirstName     = "Jane",
            LastName      = "Smith",
            EmailAddress  = "jane@example.com",
            DateOfBirth   = new DateTime(1995, 3, 20),
            Salary        = 50000m,
            DepartmentIds = new List<int> { 1, 2 }
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        result.Should().BeOfType<CreatedAtActionResult>();
        _repoMock.Verify(r => r.AssignDepartmentsAsync(10, It.IsAny<IEnumerable<int>>()), Times.Once);
    }

    [Fact]
    public async Task Create_ReturnsConflict_WhenDuplicateEmail()
    {
        // Arrange
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Employee>()))
                 .ReturnsAsync((-1, true));

        var controller = CreateController();
        var dto = new CreateEmployeeDto
        {
            FirstName    = "Jane",
            LastName     = "Smith",
            EmailAddress = "duplicate@example.com",
            DateOfBirth  = new DateTime(1995, 3, 20),
            Salary       = 50000m
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task Delete_ReturnsOk_AndInvalidatesCache()
    {
        // Arrange
        _repoMock.Setup(r => r.DeleteAsync(1)).ReturnsAsync(1);
        var controller = CreateController();

        // Act
        var result = await controller.Delete(1);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        _cacheMock.Verify(c => c.Remove(CacheKeys.EmployeeReport), Times.Once);
    }

    [Fact]
    public async Task GetAll_MapsAgeFromDomainModel()
    {
        // Arrange — verify Age from SP is passed through correctly
        var emp = SampleEmployee();
        emp.Age = 33;
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new[] { emp });

        var controller = CreateController();

        // Act
        var result = await controller.GetAll();
        var ok     = (OkObjectResult)result;
        var resp   = ok.Value as ApiResponse<IEnumerable<EmployeeDto>>;

        // Assert
        resp!.Data!.First().Age.Should().Be(33);
    }
}
