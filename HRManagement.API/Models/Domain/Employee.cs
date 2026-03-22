namespace HRManagement.API.Models.Domain;

public class Employee
{
    public int      EmployeeId    { get; set; }
    public string   FirstName     { get; set; } = string.Empty;
    public string   LastName      { get; set; } = string.Empty;
    public string   EmailAddress  { get; set; } = string.Empty;
    public DateTime DateOfBirth   { get; set; }
    public decimal  Salary        { get; set; }
    public DateTime CreatedAt     { get; set; }
    public DateTime? UpdatedAt    { get; set; }

    // Computed dynamically from SP or frontend
    public int Age { get; set; }

    // Joined/aggregated fields
    public string Departments   { get; set; } = string.Empty;
    public string DepartmentIds { get; set; } = string.Empty;
}
