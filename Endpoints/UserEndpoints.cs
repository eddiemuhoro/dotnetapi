using dotnetapi.Models;

namespace dotnetapi.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/users", () =>
        {
            return new[] { new { Id = 1, Name = "John", Address = new { City = "New York", Zip = "10001" } }, new { Id = 2, Name = "Jane", Address = new { City = "Los Angeles", Zip = "90001" } } };
        })
        .WithName("GetUsers")
        .WithOpenApi();

        app.MapGet("/users/{id}", (int id) =>
        {
            return new { Id = id, Name = "John Doe" };
        })
        .WithName("GetUserById")
        .WithOpenApi();

        app.MapPost("/users", (User user) =>
        {
            // Process the user
            return Results.Created($"/users/{user.Id}", user);
        })
        .WithName("CreateUser")
        .WithOpenApi();

        app.MapPatch("/users/{id}", (int id, User user) =>
        {
            // Partial update logic
            return Results.Ok(user);
        })
        .WithName("PatchUser")
        .WithOpenApi();

        app.MapPut("/users/{id}", (int id, User user) =>
        {
            // Update logic
            return Results.Ok(user);
        })
        .WithName("UpdateUser")
        .WithOpenApi();

        app.MapDelete("/users/{id}", (int id) =>
        {
            // Delete logic
            return Results.NoContent();
        })
        .WithName("DeleteUser")
        .WithOpenApi();
    }
}
