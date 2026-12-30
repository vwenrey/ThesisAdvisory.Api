namespace ThesisAdvisory.Api.Entities;

public static class Roles
{
    public const string Student = "Student";
    public const string Advisor = "Advisor";
    public const string Admin = "Admin";
}

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Student;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}