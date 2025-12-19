namespace Fluentie.Application.Models;

public sealed class Course
{
    public required Guid Id { get; init; }
    public required string Language { get; set; }
    public required List<Chapter> Chapters { get; init; } = [];
}