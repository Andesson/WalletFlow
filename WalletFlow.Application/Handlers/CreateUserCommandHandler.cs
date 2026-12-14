using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Application.Interfaces.Services;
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
        var email = Email.Create(request.Email);
        if (await _userRepository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            throw new DomainException(UserErrors.EmailAlreadyExists);
        }

        var passwordHash = PasswordHash.Create(
            _passwordHasher.Hash(request.Password));
        var user = User.Create(request.Name, email, passwordHash);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.CommitAsync(cancellationToken);

        return user.Id;
    }
}
