using MediatR;
using WalletFlow.Application.DTOs.Responses;
using WalletFlow.Application.Querys;
using WalletFlow.Domain.Repositories;

namespace WalletFlow.Application.Handlers
{
    public class GetAccountByUserIdHandler(
        IAccountRepository accountRepository
    ) 
    : IRequestHandler<GetAccountByUserIdQuery, AccountResponse>
    {
        public Task<AccountResponse> Handle(GetAccountByUserIdQuery request, CancellationToken cancellationToken)
        {
            return accountRepository.GetAccountByUserIdAsync(request.UserId!.Value, cancellationToken)
                .ContinueWith(task =>
                {
                    var account = task.Result;

                    if (account is null)
                    {
                        throw new KeyNotFoundException($"Account not found for userId: {request.UserId!.Value}");
                    }

                    return new AccountResponse(
                        account.Id,
                        account.UserId,
                        account.InitialBalance.Amount);
                }, cancellationToken);
        }
    }
}
