using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.Domain.Entities;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Application.Handlers
{
    public class CreateAccountCommandHandler(
        IUserRepository userRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAccountCommand, Guid>
    {
        public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<AccountType>(request.Tipo, true, out var type) ||
                !Enum.GetNames<AccountType>().Contains(request.Tipo, StringComparer.OrdinalIgnoreCase))
                throw new DomainException(AccountErrors.InvalidType);

            var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken)
                ?? throw new DomainException(UserErrors.NotExists);
            var initialBalance = Money.Create(request.SaldoInicial, request.Moeda);
            var account = Account.Create(
                user,
                request.Nome,
                type,
                initialBalance.Amount);

            await accountRepository.AddAsync(account, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            return account.Id;
        }
    }
}
