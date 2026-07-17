using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class SimulatedAuthRepository(TimeSpan? simulatedDelay = null) : IAuthRepository
{
    private readonly TimeSpan _delay = simulatedDelay ?? TimeSpan.FromSeconds(1.2);

    public async Task<AppUser> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        await Task.Delay(_delay, cancellationToken);
        return new AppUser(username);
    }
}
