namespace NodoCursos.Api.Contracts.Courses;

public sealed record CourseResponse(
    int Id,
    string Name,
    string Teacher,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
