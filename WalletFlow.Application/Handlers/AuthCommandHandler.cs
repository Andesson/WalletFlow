using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.Application.Interfaces.Services;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Application.Handlers;

public sealed class AuthCommandHandler(
    IUserRepository _userRepository,
    IPasswordHasher _passwordHasher,
    ITokenService _tokenService)
    : IRequestHandler<AuthCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(
        AuthCommand request,
        CancellationToken ct)
    {
        var email = Email.Create(request.Email);

        var user = await _userRepository.GetByEmailAsync(
            email,
            ct);

        if (user is null)
            throw new DomainException(AuthErrors.INVALID_CREDENTIALS);

        var passwordValid = _passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!passwordValid)
            throw new DomainException(AuthErrors.INVALID_CREDENTIALS);

        var token = _tokenService.Generate(user);

        return new AuthResponse(token);
    }
}
