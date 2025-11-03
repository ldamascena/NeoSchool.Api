using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NeoSchool.Api.Infrastructure.Data;

namespace NeoSchool.Api.Features.Courses
{
    public static class CourseEndpoints
    {
        public static void MapCourseEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/courses")
                .WithTags("Courses")
                .RequireAuthorization();

            group.MapGet("/", GetAllCourses).WithName("GetAllCourses").WithOpenApi();
            group.MapGet("/{id}", GetCourseById).WithName("GetCourseById").WithOpenApi();
            group.MapPost("/", CreateCourse).WithName("CreateCourse").WithOpenApi();
            group.MapPut("/{id}", UpdateCourse).WithName("UpdateCourse").WithOpenApi();
            group.MapDelete("/{id}", DeleteCourse).WithName("DeleteCourse").WithOpenApi();
        }

        private static async Task<IResult> GetAllCourses([FromServices] AppDbContext db)
        {
            var courses = await db.Courses.ToListAsync();
            return Results.Ok(courses);
        }

        private static async Task<IResult> GetCourseById(string id, [FromServices] AppDbContext db)
        {
            var course = await db.Courses.FindAsync(id);
            if (course == null) return Results.NotFound(new { message = "Course not found" });
            return Results.Ok(course);
        }

        private static async Task<IResult> CreateCourse([FromBody] Course course, [FromServices] AppDbContext db)
        {
            db.Courses.Add(course);
            await db.SaveChangesAsync();
            return Results.Created($"/api/courses/{course.Id}", course);
        }

        private static async Task<IResult> UpdateCourse(string id, [FromBody] Course input, [FromServices] AppDbContext db)
        {
            var course = await db.Courses.FindAsync(id);
            if (course == null) return Results.NotFound(new { message = "Course not found" });

            course.Name = input.Name;
            course.Description = input.Description;
            course.DurationInWeeks = input.DurationInWeeks;
            course.UpdatedAt = DateTime.UtcNow;

            await db.SaveChangesAsync();
            return Results.Ok(course);
        }

        private static async Task<IResult> DeleteCourse(string id, [FromServices] AppDbContext db)
        {
            var course = await db.Courses.FindAsync(id);
            if (course == null) return Results.NotFound(new { message = "Course not found" });

            db.Courses.Remove(course);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }
    }
}
