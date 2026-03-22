namespace HRManagement.API.Models.Domain;

public class User
{
    public int      UserId       { get; set; }
    public string   Username     { get; set; } = string.Empty;
    public string   PasswordHash { get; set; } = string.Empty;
    public bool     IsActive     { get; set; }
    public DateTime CreatedAt    { get; set; }
    public int      RoleId       { get; set; }
    public string   RoleName     { get; set; } = string.Empty;
}
