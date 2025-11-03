using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoSchool.Api.Infrastructure.Data;

namespace NeoSchool.Api.Features.Users;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        group.MapGet("/", GetAllUsers)
            .WithName("GetAllUsers")
            .WithOpenApi();

        group.MapGet("/{id}", GetUserById)
            .WithName("GetUserById")
            .WithOpenApi();

        group.MapGet("/me", GetCurrentUser)
            .WithName("GetCurrentUser")
            .WithOpenApi();
    }

    private static async Task<IResult> GetAllUsers(
        [FromServices] AppDbContext db)
    {
        var users = await db.Users
            .Select(u => new
            {
                u.Id,
                u.Email,
                u.Name,
                u.Role,
                u.CreatedAt
            })
            .ToListAsync();

        return Results.Ok(users);
    }

    private static async Task<IResult> GetUserById(
        string id,
        [FromServices] AppDbContext db)
    {
        var user = await db.Users.FindAsync(id);

        if (user == null)
            return Results.NotFound(new { message = "Usuário não encontrado" });

        return Results.Ok(new
        {
            user.Id,
            user.Email,
            user.Name,
            user.Role,
            user.CreatedAt
        });
    }

    private static async Task<IResult> GetCurrentUser(
        HttpContext context,
        [FromServices] AppDbContext db)
    {
        var userId = context.User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userId))
            return Results.Unauthorized();

        var user = await db.Users.FindAsync(userId);

        if (user == null)
            return Results.NotFound(new { message = "Usuário não encontrado" });

        return Results.Ok(new
        {
            user.Id,
            user.Email,
            user.Name,
            user.Role,
            user.CreatedAt
        });
    }
}
