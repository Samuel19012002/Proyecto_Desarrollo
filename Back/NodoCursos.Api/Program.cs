using NodoCursos.Api.Application.Interfaces;
using NodoCursos.Api.Application.Services;
using NodoCursos.Api.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ICourseRepository, JsonCourseRepository>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddCors(options =>
{
    var configuredOrigin = builder.Configuration["AllowedOrigins:FrontEnd"] ?? "http://localhost:4200";
    options.AddPolicy("FrontEnd", policy =>
        policy.WithOrigins(configuredOrigin, "http://127.0.0.1:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("FrontEnd");
app.MapControllers();

app.Run();

public partial class Program;
