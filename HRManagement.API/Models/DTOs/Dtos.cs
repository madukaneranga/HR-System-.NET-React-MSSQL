namespace HRManagement.API.Models.DTOs;

public record AuthRequest(string Username, string Password);

public record AuthResponse(
    string Token,
    string Username,
    string Role,
    int    UserId,
    DateTime Expiry
);

public class DepartmentDto
{
    public int    DepartmentId   { get; set; }
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public DateTime CreatedAt   { get; set; }
}

public class CreateDepartmentDto
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
}

public class UpdateDepartmentDto
{
    public string DepartmentCode { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
}

public class EmployeeDto
{
    public int      EmployeeId    { get; set; }
    public string   FirstName     { get; set; } = string.Empty;
    public string   LastName      { get; set; } = string.Empty;
    public string   FullName      => $"{FirstName} {LastName}";
    public string   EmailAddress  { get; set; } = string.Empty;
    public DateTime DateOfBirth   { get; set; }
    public int      Age           { get; set; }
    public decimal  Salary        { get; set; }
    public DateTime CreatedAt     { get; set; }
    public DateTime? UpdatedAt    { get; set; }
    public string   Departments   { get; set; } = string.Empty;
    public string   DepartmentIds { get; set; } = string.Empty;
}

public class CreateEmployeeDto
{
    public string   FirstName        { get; set; } = string.Empty;
    public string   LastName         { get; set; } = string.Empty;
    public string   EmailAddress     { get; set; } = string.Empty;
    public DateTime DateOfBirth      { get; set; }
    public decimal  Salary           { get; set; }
    public List<int> DepartmentIds   { get; set; } = new();
}

public class UpdateEmployeeDto
{
    public string   FirstName        { get; set; } = string.Empty;
    public string   LastName         { get; set; } = string.Empty;
    public string   EmailAddress     { get; set; } = string.Empty;
    public DateTime DateOfBirth      { get; set; }
    public decimal  Salary           { get; set; }
    public List<int> DepartmentIds   { get; set; } = new();
}

public class EmployeeReportDto
{
    public int    EmployeeId      { get; set; }
    public string FullName        { get; set; } = string.Empty;
    public string EmailAddress    { get; set; } = string.Empty;
    public DateTime DateOfBirth   { get; set; }
    public int    Age             { get; set; }
    public decimal Salary         { get; set; }
    public string DepartmentInfo  { get; set; } = string.Empty;
    public int    DepartmentCount { get; set; }
}

public class UserDto
{
    public int    UserId    { get; set; }
    public string Username  { get; set; } = string.Empty;
    public bool   IsActive  { get; set; }
    public DateTime CreatedAt { get; set; }
    public int    RoleId    { get; set; }
    public string RoleName  { get; set; } = string.Empty;
}

public class CreateUserDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int    RoleId   { get; set; }
}

public class UpdateUserStatusDto
{
    public bool IsActive { get; set; }
}

public class RoleDto
{
    public int    RoleId   { get; set; }
    public string RoleName { get; set; } = string.Empty;
}

public class ApiResponse<T>
{
    public bool   Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T?     Data    { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Success")
        => new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message)
        => new() { Success = false, Message = message };
}
