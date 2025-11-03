using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoSchool.Api.Infrastructure.Data;

namespace NeoSchool.Api.Features.Enrollments
{
    public static class EnrollmentEndpoints
    {
        public static void MapEnrollmentEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/enrollments")
                .WithTags("Enrollments")
                .RequireAuthorization();

            group.MapGet("/", GetAllEnrollments).WithName("GetAllEnrollments").WithOpenApi();
            group.MapPost("/", CreateEnrollment).WithName("CreateEnrollment").WithOpenApi();
        }

        private static async Task<IResult> GetAllEnrollments([FromServices] AppDbContext db)
        {
            var enrollments = await db.Enrollments
                .Include(e => e.StudentId)
                .Include(e => e.CourseId)
                .ToListAsync();
            return Results.Ok(enrollments);
        }

        private static async Task<IResult> CreateEnrollment([FromBody] Enrollment enrollment, [FromServices] AppDbContext db)
        {
            // opcional: validar se StudentId e CourseId existem
            db.Enrollments.Add(enrollment);
            await db.SaveChangesAsync();
            return Results.Created($"/api/enrollments/{enrollment.Id}", enrollment);
        }
    }
}
