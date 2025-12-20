namespace Fluentie.Contracts.Requests;

public sealed record CourseRequest
{
    public required string Language { get; set; }
}