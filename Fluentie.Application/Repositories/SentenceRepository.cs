using Fluentie.Application.Models;

namespace Fluentie.Application.Repositories;

public class SentenceRepository : ISentenceRepository
{
    public Task<IEnumerable<Sentence>> GetByChapterIdAsync(Guid chapterId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Sentence?> GetByIdAsync(Guid sentenceId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(Guid chapterId, string text, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateTextAsync(Guid sentenceId, string text, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task SetMarkedForReviewAsync(Guid sentenceId, bool markedForReview, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(Guid sentenceId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}