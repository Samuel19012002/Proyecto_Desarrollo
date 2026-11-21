namespace NodoCursos.Api.Domain.Entities;

public sealed class Course
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public required string Teacher { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; set; }
}
