using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface IUserSessionRepository
{
    Task SaveCurrentUserAsync(AppUser user, CancellationToken cancellationToken = default);

    Task<AppUser?> GetCurrentUserAsync(CancellationToken cancellationToken = default);
}
