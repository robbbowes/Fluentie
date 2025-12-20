using Fluentie.Application.Models;

namespace Fluentie.Application.Repositories;

public interface ISentenceRepository
{
    Task<IEnumerable<Sentence>> GetByChapterIdAsync(Guid chapterId, CancellationToken cancellationToken = default);
    Task<Sentence?> GetByIdAsync(Guid sentenceId, CancellationToken cancellationToken = default);
    Task AddAsync(Guid chapterId, string text, CancellationToken cancellationToken = default);
    Task UpdateTextAsync(Guid sentenceId, string text, CancellationToken cancellationToken = default);
    Task SetMarkedForReviewAsync(Guid sentenceId, bool markedForReview, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid sentenceId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}