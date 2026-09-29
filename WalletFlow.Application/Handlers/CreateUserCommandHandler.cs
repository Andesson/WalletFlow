using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.Application.DTOs;
using WalletFlow.Application.Interfaces;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Application.Handlers;

public sealed class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var passwordHash = _passwordHasher.Hash(
            request.Password);

        var user = User.Create(
            request.Name,
            Email.Create(request.Email),
            PasswordHash.Create(passwordHash));

        if (await _userRepository.ExistsAsync(
            user.Email,
            cancellationToken))
        {
            throw new InvalidOperationException(
                $"User with email '{user.Email}' already exists.");
        }

        await _userRepository.AddAsync(
            user,
            cancellationToken);

        await _unitOfWork.CommitAsync(
            cancellationToken);

        return user.Id;
    }
}
