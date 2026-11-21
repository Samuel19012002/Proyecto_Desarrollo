using System.ComponentModel.DataAnnotations;

namespace NodoCursos.Api.Contracts.Courses;

public sealed record SaveCourseRequest(
    [param: Required, StringLength(100, MinimumLength = 3)] string Name,
    [param: Required, StringLength(100, MinimumLength = 3)] string Teacher,
    bool IsActive);
