using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed record LoginRequest(string Username, string Password);

public sealed class LoginUseCase(IAuthRepository authRepository, IUserSessionRepository userSessionRepository)
    : IUseCase<LoginRequest, AppUser>
{
    public async Task<AppUser> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
            throw new DomainValidationException("Informe o usuário.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new DomainValidationException("Informe a senha.");

        var user = await authRepository.LoginAsync(request.Username, request.Password, cancellationToken);
        await userSessionRepository.SaveCurrentUserAsync(user, cancellationToken);
        return user;
    }
}
