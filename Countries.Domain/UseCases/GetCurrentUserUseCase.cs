using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed class GetCurrentUserUseCase(IUserSessionRepository userSessionRepository) : IUseCase<AppUser?>
{
    public Task<AppUser?> ExecuteAsync(CancellationToken cancellationToken = default) =>
        userSessionRepository.GetCurrentUserAsync(cancellationToken);
}
