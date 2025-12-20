namespace Fluentie.Contracts.Responses;

public sealed record CourseResponse
{
    public required Guid Id { get; init; }
    public required string Language { get; set; }
    public required int ChapterCount { get; set; }
}