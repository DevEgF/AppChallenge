using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface IAuthRepository
{
    Task<AppUser> LoginAsync(string username, string password, CancellationToken cancellationToken = default);
}
