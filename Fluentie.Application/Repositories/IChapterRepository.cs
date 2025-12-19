using Fluentie.Application.Models;

namespace Fluentie.Application.Repositories;

public interface IChapterRepository
{
    Task<bool> CreateAsync(Chapter chapter, CancellationToken cancellationToken = default);
    Task<Chapter> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Chapter>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Chapter chapter, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByIdAsync(Guid id, CancellationToken cancellationToken = default);
}