using MediatR;
using WalletFlow.Application.Commands;
using WalletFlow.Domain.Aggregates;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;
using WalletFlow.Domain.Repositories;
using WalletFlow.Domain.ValueObjects;

namespace WalletFlow.Application.Handlers
{
    public class CreateAccountCommandHandler(
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAccountCommand, Guid>
    {
        public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<AccountType>(request.Tipo, true, out var type) ||
                !Enum.GetNames<AccountType>().Contains(request.Tipo, StringComparer.OrdinalIgnoreCase))
                throw new DomainException(AccountErrors.InvalidType);

            var account = Account.Create(
                request.UserId,
                request.Nome,
                type,
                Money.Create(request.SaldoInicial, request.Moeda));

            await accountRepository.AddAsync(account, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            return account.Id;
        }
    }
}
