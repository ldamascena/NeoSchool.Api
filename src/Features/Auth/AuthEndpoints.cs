using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoSchool.Api.Features.Users;
using NeoSchool.Api.Infrastructure.Data;

namespace NeoSchool.Api.Features.Auth
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/auth")
                .WithTags("Authentication");

            group.MapPost("/register", Register)
                .WithName("Register")
                .WithOpenApi();

            group.MapPost("/login", Login)
                .WithName("Login")
                .WithOpenApi();
        }

        private static async Task<IResult> Register(
            [FromBody] RegisterRequest request,
            [FromServices] AppDbContext db,
            [FromServices] IPasswordHasher passwordHasher,
            [FromServices] IJwtTokenGenerator tokenGenerator)
        {
            var validator = new RegisterValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return Results.BadRequest(new
                {
                    message = "Dados inválidos",
                    errors = validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
                });

            var existingUser = await db.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (existingUser != null)
                return Results.BadRequest(new { message = "Email já está em uso" });

            var user = new User
            {
                Email = request.Email,
                Name = request.Name,
                PasswordHash = passwordHasher.HashPassword(request.Password),
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            var token = tokenGenerator.GenerateToken(user);

            return Results.Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.Email,
                    user.Name,
                    user.Role
                }
            });
        }

        private static async Task<IResult> Login(
            [FromBody] LoginRequest request,
            [FromServices] AppDbContext db,
            [FromServices] IPasswordHasher passwordHasher,
            [FromServices] IJwtTokenGenerator tokenGenerator)
        {
            var validator = new LoginValidator();
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return Results.BadRequest(new
                {
                    message = "Dados inválidos",
                    errors = validationResult.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
                });

            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                return Results.Unauthorized();

            var token = tokenGenerator.GenerateToken(user);

            return Results.Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.Email,
                    user.Name,
                    user.Role
                }
            });
        }
    }

    public record RegisterRequest(string Email, string Password, string Name);
    public record LoginRequest(string Email, string Password);

    public class RegisterValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        }
    }

    public class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty();
        }
    }
}
