using Fluentie.Application.Models;

namespace Fluentie.Application.Repositories;

public class ChapterRepository : IChapterRepository
{
    public Task<bool> CreateAsync(Chapter chapter, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<Chapter> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Chapter>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(Chapter chapter, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}