using MediatR;
using WalletFlow.Application.DTOs.Responses;

namespace WalletFlow.Application.Querys
{
    public sealed record GetAccountByUserIdQuery(Guid? UserId) : IRequest<AccountResponse>;
}
