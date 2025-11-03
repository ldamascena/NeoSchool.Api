using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;
using MongoDB.EntityFrameworkCore.Extensions;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Text;
using NeoSchool.Api.Infrastructure.Data;
using NeoSchool.Api.Features.Auth;
using NeoSchool.Api.Features.Users;
using Microsoft.EntityFrameworkCore;
using NeoSchool.Api.Features.Courses;
using NeoSchool.Api.Features.Enrollments;
using NeoSchool.Api.Features.Students;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "NeoSchool.API",
        Version = "v1",
        Description = ".NET 9 Minimal API with MongoDB, JWT, OpenTelemetry"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var mongoConnectionString = builder.Configuration.GetConnectionString("MongoDB")
    ?? "mongodb://localhost:27017";

var mongoClient = new MongoClient(mongoConnectionString);

// ✅ Apenas registra o DbContext — o provider faz o resto
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMongoDB(mongoClient, "mdb"); // use o nome real do banco
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? "your-super-secret-key-min-32-chars-long";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "NeoSchoolApiIssuer";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "NeoSchoolApiAudience";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("NeoSchool.Api"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter()
        .AddOtlpExporter(options =>
        {
            options.Endpoint = new Uri(builder.Configuration["OpenTelemetry:Endpoint"]
                ?? "http://localhost:4317");
        }));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => new
{
    message = "NeoSschool API com .NET 9",
    version = "1.0.0",
    features = new[]
    {
        "MongoDB + EF Core",
        "JWT Authentication",
        "Authorization",
        "OpenTelemetry",
        "Swagger/OpenAPI",
        "Vertical Slices",
        "Clean Architecture"
    }
}).WithName("GetRoot").WithOpenApi();

AuthEndpoints.MapAuthEndpoints(app);
UserEndpoints.MapUserEndpoints(app);
CourseEndpoints.MapCourseEndpoints(app);
EnrollmentEndpoints.MapEnrollmentEndpoints(app);
StudentEndpoints.MapStudentEndpoints(app);

app.Run();
