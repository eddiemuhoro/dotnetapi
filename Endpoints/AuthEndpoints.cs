using dotnetapi.Data;
using dotnetapi.Models;
using dotnetapi.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace dotnetapi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/auth").WithTags("Authentication");

        // Register a new user
        auth.MapPost("/register", async (
            UserCreate userData,
            ApplicationDbContext db,
            AuthService authService) =>
        {
            // Check if user exists
            var existingUser = await db.Users
                .Where(u => u.Email == userData.Email || u.Username == userData.Username)
                .FirstOrDefaultAsync();

            if (existingUser != null)
            {
                return Results.BadRequest(new { detail = "Email or username already registered" });
            }

            // Create new user
            var user = new User
            {
                Email = userData.Email,
                Username = userData.Username,
                FullName = userData.FullName,
                Role = userData.Role,
                HashedPassword = authService.GetPasswordHash(userData.Password)
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            var response = new UserResponse(
                user.Id,
                user.Email,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive,
                user.CreatedAt,
                user.UpdatedAt
            );

            return Results.Created($"/users/{user.Id}", response);
        })
        .WithName("Register")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Register a new user";
            return operation;
        });

        // Login and get access token
        auth.MapPost("/login", async (
            LoginRequest loginData,
            ApplicationDbContext db,
            AuthService authService) =>
        {
            // Find user by username or email
            var user = await db.Users
                .Where(u => u.Username == loginData.Username || u.Email == loginData.Username)
                .FirstOrDefaultAsync();

            if (user == null || !authService.VerifyPassword(loginData.Password, user.HashedPassword))
            {
                return Results.Json(
                    new { detail = "Incorrect username or password" },
                    statusCode: 401
                );
            }

            if (!user.IsActive)
            {
                return Results.Json(
                    new { detail = "Inactive user account" },
                    statusCode: 403
                );
            }

            // Create access token
            var accessToken = authService.CreateAccessToken(new Dictionary<string, string>
            {
                { "sub", user.Id.ToString() },
                { "email", user.Email }
            });

            var response = new Token(accessToken, "bearer");
            return Results.Ok(response);
        })
        .WithName("Login")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Login and get access token";
            return operation;
        });

        // Get current user information
        auth.MapGet("/me", async (
            HttpContext httpContext,
            ApplicationDbContext db) =>
        {
            var userId = httpContext.User.FindFirst("sub")?.Value;

            if (userId == null)
            {
                return Results.Unauthorized();
            }

            var user = await db.Users
                .Where(u => u.Id == int.Parse(userId))
                .Select(u => new UserResponse(
                    u.Id,
                    u.Email,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive,
                    u.CreatedAt,
                    u.UpdatedAt
                ))
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return Results.NotFound(new { detail = "User not found" });
            }

            return Results.Ok(user);
        })
        .WithName("GetCurrentUser")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Get current user information";
            return operation;
        })
        .RequireAuthorization();
    }
}
