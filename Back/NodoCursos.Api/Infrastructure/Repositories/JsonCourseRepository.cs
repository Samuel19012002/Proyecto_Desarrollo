using System.Text.Json;
using NodoCursos.Api.Domain.Entities;

namespace NodoCursos.Api.Infrastructure.Repositories;

public sealed class JsonCourseRepository : ICourseRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _mutex = new(1, 1);

    public JsonCourseRepository(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configuredPath = configuration["CourseStorage:FilePath"] ?? "Data/courses.json";
        _filePath = Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(environment.ContentRootPath, configuredPath);
    }

    public async Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            return (await ReadUnsafeAsync(cancellationToken)).Select(Clone).ToArray();
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            var course = (await ReadUnsafeAsync(cancellationToken)).FirstOrDefault(item => item.Id == id);
            return course is null ? null : Clone(course);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Course> AddAsync(Course course, CancellationToken cancellationToken)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            var courses = await ReadUnsafeAsync(cancellationToken);
            var stored = new Course
            {
                Id = courses.Count == 0 ? 1 : courses.Max(item => item.Id) + 1,
                Name = course.Name,
                Teacher = course.Teacher,
                IsActive = course.IsActive,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
            courses.Add(stored);
            await WriteUnsafeAsync(courses, cancellationToken);
            return Clone(stored);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<Course?> UpdateAsync(Course course, CancellationToken cancellationToken)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            var courses = await ReadUnsafeAsync(cancellationToken);
            var index = courses.FindIndex(item => item.Id == course.Id);
            if (index < 0)
            {
                return null;
            }

            courses[index] = Clone(course);
            await WriteUnsafeAsync(courses, cancellationToken);
            return Clone(course);
        }
        finally
        {
            _mutex.Release();
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await _mutex.WaitAsync(cancellationToken);
        try
        {
            var courses = await ReadUnsafeAsync(cancellationToken);
            var removed = courses.RemoveAll(item => item.Id == id) > 0;
            if (removed)
            {
                await WriteUnsafeAsync(courses, cancellationToken);
            }

            return removed;
        }
        finally
        {
            _mutex.Release();
        }
    }

    private async Task<List<Course>> ReadUnsafeAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            var seed = SeedCourses();
            await WriteUnsafeAsync(seed, cancellationToken);
            return seed;
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<Course>>(stream, JsonOptions, cancellationToken) ?? [];
    }

    private async Task WriteUnsafeAsync(List<Course> courses, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var temporaryPath = $"{_filePath}.tmp";
        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(stream, courses, JsonOptions, cancellationToken);
        }

        File.Move(temporaryPath, _filePath, true);
    }

    private static List<Course> SeedCourses()
    {
        var now = DateTimeOffset.UtcNow;
        return
        [
            CreateSeed(1, "Angular Avanzado", "Ing. Joel Benítez", true, now),
            CreateSeed(2, "ASP.NET Core API", "Ing. María Torres", true, now),
            CreateSeed(3, "Arquitectura Web", "Ing. Carlos Mena", false, now),
            CreateSeed(4, "Interfaces Modernas", "Ing. Ana López", true, now),
            CreateSeed(5, "Bases de Datos", "Ing. Daniel Ruiz", true, now),
            CreateSeed(6, "Pruebas de Software", "Ing. Laura Paz", false, now)
        ];
    }

    private static Course CreateSeed(int id, string name, string teacher, bool isActive, DateTimeOffset now) => new()
    {
        Id = id,
        Name = name,
        Teacher = teacher,
        IsActive = isActive,
        CreatedAt = now,
        UpdatedAt = now
    };

    private static Course Clone(Course course) => new()
    {
        Id = course.Id,
        Name = course.Name,
        Teacher = course.Teacher,
        IsActive = course.IsActive,
        CreatedAt = course.CreatedAt,
        UpdatedAt = course.UpdatedAt
    };
}
