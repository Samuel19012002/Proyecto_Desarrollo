using NodoCursos.Api.Domain.Entities;

namespace NodoCursos.Api.Infrastructure.Repositories;

public interface ICourseRepository
{
    Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken);
    Task<Course?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Course> AddAsync(Course course, CancellationToken cancellationToken);
    Task<Course?> UpdateAsync(Course course, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
