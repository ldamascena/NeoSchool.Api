using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoSchool.Api.Infrastructure.Data;

namespace NeoSchool.Api.Features.Students
{
    public static class StudentEndpoints
    {
        public static void MapStudentEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/students")
                .WithTags("Students")
                .RequireAuthorization();

            group.MapGet("/", GetAllStudents).WithName("GetAllStudents").WithOpenApi();
            group.MapGet("/{id}", GetStudentById).WithName("GetStudentById").WithOpenApi();
            group.MapPost("/", CreateStudent).WithName("CreateStudent").WithOpenApi();
            group.MapPut("/{id}", UpdateStudent).WithName("UpdateStudent").WithOpenApi();
            group.MapDelete("/{id}", DeleteStudent).WithName("DeleteStudent").WithOpenApi();
        }

        private static async Task<IResult> GetAllStudents([FromServices] AppDbContext db)
        {
            var students = await db.Students.ToListAsync();
            return Results.Ok(students);
        }

        private static async Task<IResult> GetStudentById(string id, [FromServices] AppDbContext db)
        {
            var student = await db.Students.FindAsync(id);
            if (student == null) return Results.NotFound(new { message = "Student not found" });
            return Results.Ok(student);
        }

        private static async Task<IResult> CreateStudent([FromBody] Student student, [FromServices] AppDbContext db)
        {
            db.Students.Add(student);
            await db.SaveChangesAsync();
            return Results.Created($"/api/students/{student.Id}", student);
        }

        private static async Task<IResult> UpdateStudent(string id, [FromBody] Student input, [FromServices] AppDbContext db)
        {
            var student = await db.Students.FindAsync(id);
            if (student == null) return Results.NotFound(new { message = "Student not found" });

            student.Name = input.Name;
            student.Email = input.Email;
            student.BirthDate = input.BirthDate;
            student.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();
            return Results.Ok(student);
        }

        private static async Task<IResult> DeleteStudent(string id, [FromServices] AppDbContext db)
        {
            var student = await db.Students.FindAsync(id);
            if (student == null) return Results.NotFound(new { message = "Student not found" });

            db.Students.Remove(student);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }
    }
}
