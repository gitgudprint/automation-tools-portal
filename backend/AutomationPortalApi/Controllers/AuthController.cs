using AutomationPortalApi.Data;
using AutomationPortalApi.Dtos;
using AutomationPortalApi.Entities;
using AutomationPortalApi.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutomationPortalApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    TokenService tokenService,
    ILogger<AuthController> logger) : ControllerBase
{
    private static readonly string DummyPasswordHash = new PasswordHasher<User>().HashPassword(new User(), "dummy-password");

    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Username == request.Username))
        {
            return UsernameTaken(request.Username);
        }

        var user = new User { Username = request.Username, Role = Roles.User };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return UsernameTaken(request.Username);
        }

        logger.LogInformation("User {Username} terdaftar dengan id {UserId}.", user.Username, user.Id);

        return StatusCode(StatusCodes.Status201Created, new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        var passwordHash = user?.PasswordHash ?? DummyPasswordHash;
        var passwordOk = passwordHasher.VerifyHashedPassword(user ?? new User(), passwordHash, request.Password)
            != PasswordVerificationResult.Failed;

        if (user is null || !passwordOk)
        {
            logger.LogWarning("Login gagal untuk username {Username}.", request.Username);

            return Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Login gagal",
                detail: "Username atau password salah.");
        }

        var (token, expiresAt) = tokenService.CreateToken(user);
        logger.LogInformation("User {Username} login.", user.Username);

        return new LoginResponse
        {
            AccessToken = token,
            ExpiresAt = expiresAt,
            Username = user.Username,
            Role = user.Role
        };
    }

    private ObjectResult UsernameTaken(string username) => Problem(
        statusCode: StatusCodes.Status409Conflict,
        title: "Username sudah dipakai",
        detail: $"Username '{username}' sudah terdaftar. Pilih username lain.");
}
