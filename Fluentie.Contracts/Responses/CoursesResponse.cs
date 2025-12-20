namespace Fluentie.Contracts.Responses;

public sealed record CoursesResponse
{
    public required IEnumerable<CourseResponse> Items { get; init; } =  Enumerable.Empty<CourseResponse>();}