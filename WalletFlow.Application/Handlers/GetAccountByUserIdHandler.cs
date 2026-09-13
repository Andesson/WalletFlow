using MediatR;
using WalletFlow.Application.DTOs.Responses;
using WalletFlow.Application.Querys;

namespace WalletFlow.Application.Handlers
{
    public class GetAccountByUserIdHandler : IRequestHandler<GetAccountByUserIdQuery, AccountResponse>
    {
        public Task<AccountResponse> Handle(GetAccountByUserIdQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
