using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.Application.DTOs;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Handlers;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = User.Create(
            request.Name,
            request.Email,
            request.Password);

        await _userRepository.AddAsync(user);
        await _unitOfWork.CommitAsync();

        return Result<Guid>.Success(user.Id);
    }
}
