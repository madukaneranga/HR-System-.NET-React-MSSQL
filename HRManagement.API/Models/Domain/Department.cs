namespace HRManagement.API.Models.Domain;

public class Department
{
    public int      DepartmentId   { get; set; }
    public string   DepartmentCode { get; set; } = string.Empty;
    public string   DepartmentName { get; set; } = string.Empty;
    public DateTime CreatedAt      { get; set; }
}
