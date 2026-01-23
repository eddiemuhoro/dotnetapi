using System.ComponentModel.DataAnnotations;

namespace dotnetapi.Models;

public enum UserRole
{
    EMPLOYEE,
    MANAGER,
    EXECUTIVE
}

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Username { get; set; } = string.Empty;

    public string? FullName { get; set; }

    [Required]
    public string HashedPassword { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; } = UserRole.EMPLOYEE;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

public record UserResponse(
    int Id,
    string Email,
    string Username,
    string? FullName,
    UserRole Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);

public record UserUpdate(
    string? Email,
    string? Username,
    string? FullName,
    UserRole? Role,
    bool? IsActive
);

public record UserCreate(
    string Email,
    string Username,
    string? FullName,
    string Password,
    UserRole Role = UserRole.EMPLOYEE
);

public record Token(
    string AccessToken,
    string TokenType
);

public record LoginRequest(
    string Username,
    string Password
);
