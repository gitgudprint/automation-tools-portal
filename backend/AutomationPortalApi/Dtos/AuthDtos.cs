using System.ComponentModel.DataAnnotations;

namespace AutomationPortalApi.Dtos;

public class RegisterRequest
{
    [Required(ErrorMessage = "Username wajib diisi.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Username harus 3 sampai 30 karakter.")]
    [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "Username hanya boleh huruf, angka, dan garis bawah.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password harus 8 sampai 100 karakter.")]
    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required(ErrorMessage = "Username wajib diisi.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class UserResponse
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
