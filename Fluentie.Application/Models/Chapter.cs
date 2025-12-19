namespace Fluentie.Application.Models;

public sealed class Chapter
{
    public required Guid Id { get; init; }
    public required List<Sentence> Sentences { get; init; } = [];
    public required string AudioFilePath { get; set; }
}