using NodoCursos.Api.Contracts.Courses;

namespace NodoCursos.Api.Application.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<CourseResponse>> GetAllAsync(string? search, CancellationToken cancellationToken);
    Task<CourseResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CourseResponse> CreateAsync(SaveCourseRequest request, CancellationToken cancellationToken);
    Task<CourseResponse?> UpdateAsync(int id, SaveCourseRequest request, CancellationToken cancellationToken);
    Task<CourseResponse?> UpdateStatusAsync(int id, bool isActive, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
