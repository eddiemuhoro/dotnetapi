using dotnetapi.Data;
using dotnetapi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace dotnetapi.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/users").WithTags("Users");

        // Search users by email, username, or full name
        users.MapGet("/search", async (
            [FromQuery] string q,
            [FromQuery] int limit,
            ApplicationDbContext db) =>
        {
            var searchTerm = $"%{q}%";
            var results = await db.Users
                .Where(u =>
                    EF.Functions.ILike(u.Email, searchTerm) ||
                    EF.Functions.ILike(u.Username, searchTerm) ||
                    (u.FullName != null && EF.Functions.ILike(u.FullName, searchTerm)))
                .Take(limit)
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
                .ToListAsync();

            return Results.Ok(results);
        })
        .WithName("SearchUsers")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Search users by email, username, or full name";
            return operation;
        });

        // Get all users (with pagination)
        // TODO: Add authentication and role check for MANAGER/EXECUTIVE
        users.MapGet("/", async (
            [FromQuery] int skip,
            [FromQuery] int limit,
            ApplicationDbContext db) =>
        {
            // Note: Add authentication middleware and check:
            // if (currentUser.Role != UserRole.MANAGER && currentUser.Role != UserRole.EXECUTIVE)
            //     return Results.Forbid();

            var userList = await db.Users
                .Skip(skip)
                .Take(limit)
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
                .ToListAsync();

            return Results.Ok(userList);
        })
        .WithName("GetUsers")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Get all users (managers and executives only)";
            return operation;
        });

        // Get a specific user by ID
        users.MapGet("/{userId}", async (int userId, ApplicationDbContext db) =>
        {
            var user = await db.Users
                .Where(u => u.Id == userId)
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
        .WithName("GetUserById")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Get a specific user";
            return operation;
        });

        // Update a user
        // TODO: Add authentication and check: currentUser.Id == userId || currentUser.Role == EXECUTIVE
        users.MapPatch("/{userId}", async (
            int userId,
            UserUpdate userData,
            ApplicationDbContext db) =>
        {
            // Note: Add authentication check:
            // if (currentUser.Id != userId && currentUser.Role != UserRole.EXECUTIVE)
            //     return Results.Forbid();

            var user = await db.Users.FindAsync(userId);
            if (user == null)
            {
                return Results.NotFound(new { detail = "User not found" });
            }

            // Update only provided fields
            if (userData.Email != null) user.Email = userData.Email;
            if (userData.Username != null) user.Username = userData.Username;
            if (userData.FullName != null) user.FullName = userData.FullName;
            if (userData.Role != null) user.Role = userData.Role.Value;
            if (userData.IsActive != null) user.IsActive = userData.IsActive.Value;

            user.UpdatedAt = DateTime.UtcNow;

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

            return Results.Ok(response);
        })
        .WithName("UpdateUser")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Update a user (own profile or executives only)";
            return operation;
        });

        // Delete a user (executives only)
        // TODO: Add authentication and role check for EXECUTIVE
        users.MapDelete("/{userId}", async (int userId, ApplicationDbContext db) =>
        {
            // Note: Add authentication check:
            // if (currentUser.Role != UserRole.EXECUTIVE)
            //     return Results.Forbid();

            var user = await db.Users.FindAsync(userId);
            if (user == null)
            {
                return Results.NotFound(new { detail = "User not found" });
            }

            db.Users.Remove(user);
            await db.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteUser")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Delete a user (executives only)";
            return operation;
        });
    }
}
