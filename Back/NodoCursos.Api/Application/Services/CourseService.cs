using NodoCursos.Api.Application.Interfaces;
using NodoCursos.Api.Contracts.Courses;
using NodoCursos.Api.Domain.Entities;
using NodoCursos.Api.Infrastructure.Repositories;

namespace NodoCursos.Api.Application.Services;

public sealed class CourseService(ICourseRepository repository) : ICourseService
{
    public async Task<IReadOnlyList<CourseResponse>> GetAllAsync(string? search, CancellationToken cancellationToken)
    {
        var courses = await repository.GetAllAsync(cancellationToken);
        var normalizedSearch = search?.Trim();

        return courses
            .Where(course => string.IsNullOrWhiteSpace(normalizedSearch)
                || course.Id.ToString().Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                || course.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                || course.Teacher.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase))
            .OrderBy(course => course.Id)
            .Select(Map)
            .ToArray();
    }

    public async Task<CourseResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var course = await repository.GetByIdAsync(id, cancellationToken);
        return course is null ? null : Map(course);
    }

    public async Task<CourseResponse> CreateAsync(SaveCourseRequest request, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var course = new Course
        {
            Id = 0,
            Name = request.Name.Trim(),
            Teacher = request.Teacher.Trim(),
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        return Map(await repository.AddAsync(course, cancellationToken));
    }

    public async Task<CourseResponse?> UpdateAsync(int id, SaveCourseRequest request, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.Name = request.Name.Trim();
        existing.Teacher = request.Teacher.Trim();
        existing.IsActive = request.IsActive;
        existing.UpdatedAt = DateTimeOffset.UtcNow;

        var updated = await repository.UpdateAsync(existing, cancellationToken);
        return updated is null ? null : Map(updated);
    }

    public async Task<CourseResponse?> UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken)
    {
        var existing = await repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        existing.IsActive = isActive;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        var updated = await repository.UpdateAsync(existing, cancellationToken);
        return updated is null ? null : Map(updated);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        repository.DeleteAsync(id, cancellationToken);

    private static CourseResponse Map(Course course) => new(
        course.Id,
        course.Name,
        course.Teacher,
        course.IsActive,
        course.CreatedAt,
        course.UpdatedAt);
}
