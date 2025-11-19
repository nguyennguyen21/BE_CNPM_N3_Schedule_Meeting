// Endpoints/UserEndpoints.cs
using BE_Schedule.Data;
using BE_Schedule.Models.Entities;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BE_Schedule.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        // Thêm vào trong phương thức MapUserEndpoints
        app.MapGet("/api/health", () => Results.Ok(new { status = "Healthy", timestamp = DateTime.UtcNow }));
        var userGroup = app.MapGroup("/api/users");

        // GET all users — yêu cầu đăng nhập
        userGroup.MapGet("/", async (ApplicationDbContext context) =>

            await context.Users
                .Select(u => new { u.Id, u.Username, u.Fullname, u.Role })
                .ToListAsync())
            .RequireAuthorization();
            

        // GET by ID
        userGroup.MapGet("/{id:guid}", async (Guid id, ApplicationDbContext context) =>
        {
            var user = await context.Users.FindAsync(id);
            
            return user is null
                ? Results.NotFound(new { message = "User not found." })
                : Results.Ok(new { user.Id, user.Username, user.Fullname, user.Role });
        }).RequireAuthorization();

        // POST: Đăng ký người dùng mới
        userGroup.MapPost("/", async (CreateUserRequest request, ApplicationDbContext context) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Fullname) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(new { message = "Username, Fullname, and Password are required." });
            }

            if (await context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return Results.Conflict(new { message = "Username already exists." });
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                Fullname = request.Fullname,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), 
                Role = request.Role ?? "student",
                CreatedAt = DateTime.UtcNow
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return Results.Created($"/api/users/{user.Id}", new { user.Id, user.Username, user.Fullname, user.Role });
        });


        // Thêm ngay sau dòng map GET by ID hoặc ở cuối nhóm userGroup
        userGroup.MapGet("/me", async (HttpContext httpContext, ApplicationDbContext context) =>
        {
            var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                return Results.Unauthorized();

            var user = await context.Users.FindAsync(userId);
            if (user == null)
                return Results.NotFound(new { message = "User not found." });

            return Results.Ok(new
            {
                user.Id,
                user.Username,
                user.Fullname,
                user.Role
            });
        }).RequireAuthorization();
        // PUT: /api/users/{id}
        userGroup.MapPut("/{id:guid}", async (Guid id, User updatedUser, ApplicationDbContext context) =>
        {
            if (id != updatedUser.Id)
                return Results.BadRequest("User ID in URL does not match body.");

            var existingUser = await context.Users.FindAsync(id);
            if (existingUser is null)
                return Results.NotFound("Use r not found.");

            var usernameExists = await context.Users
                .AnyAsync(u => u.Username == updatedUser.Username && u.Id != id);
            if (usernameExists)
                return Results.Conflict("Username is already taken by another user.");

           
            // Tốt nhất: Tách endpoint đổi mật khẩu riêng, và yêu cầu mật khẩu cũ.

            existingUser.Username = updatedUser.Username;
            existingUser.Fullname = updatedUser.Fullname;
            existingUser.PasswordHash = updatedUser.PasswordHash; 
            existingUser.Role = updatedUser.Role;
            existingUser.UpdatedAt = DateTime.UtcNow;

            await context.SaveChangesAsync();
            return Results.NoContent();
        });

        // DELETE: /api/users/{id}
        userGroup.MapDelete("/{id:guid}", async (Guid id, ApplicationDbContext context) =>
        {
            var user = await context.Users.FindAsync(id);
            if (user is null)
                return Results.NotFound("User not found.");

            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return Results.NoContent();
        });

        // === AUTH: Login ===
        var authGroup = app.MapGroup("/api/auth");

        authGroup.MapPost("/login", async (LoginRequest login, ApplicationDbContext context, IConfiguration config) =>
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == login.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash)) 
            {
                
                return Results.Json(
                    new { message = "Invalid username or password." },
                    statusCode: 401
                );
            }

            var jwtKey = config["Jwt:Key"] ?? "ThisIsASuperSecureSecretKey32Bytes!";
            var token = GenerateJwtToken(user, jwtKey);

            return Results.Ok(new
            {
                user.Id,
                user.Username,
                user.Fullname,
                user.Role,
                token
            });
        });
    }

    private static string GenerateJwtToken(User user, string secretKey)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username ?? string.Empty),
            new Claim(ClaimTypes.Role, user.Role ?? "User")
        };

        var token = new JwtSecurityToken(
            expires: DateTime.UtcNow.AddHours(2),
            claims: claims,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    
}

// DTOs
public record CreateUserRequest(
    string Username,
    string Fullname,
    string Password,
    string? Role = null
);

public record LoginRequest(
    string Username,
    string Password
);