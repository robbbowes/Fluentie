namespace Fluentie.Application.Models;

public sealed class Sentence
{
    public required Guid Id { get; init; }
    public required string Text { get; set; }
    public required bool MarkedForReview { get; set; } = false;
}