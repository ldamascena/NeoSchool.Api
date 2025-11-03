using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using NeoSchool.Api.Features.Courses;
using NeoSchool.Api.Features.Enrollments;
using NeoSchool.Api.Features.Students;
using NeoSchool.Api.Features.Users;

namespace NeoSchool.Api.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }

        public DbSet<User> Users { get; init; }
        public DbSet<Student> Students { get; init; }
        public DbSet<Course> Courses { get; init; }
        public DbSet<Enrollment> Enrollments { get; init; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().ToCollection("users");
            modelBuilder.Entity<Student>().ToCollection("students");
            modelBuilder.Entity<Course>().ToCollection("courses");
            modelBuilder.Entity<Enrollment>().ToCollection("enrollments");
        }
    }
}
