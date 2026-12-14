using FluentValidation;
using WalletFlow.Application.Commands;
using WalletFlow.Domain.Enums;
using WalletFlow.Domain.Errors;

namespace WalletFlow.Application.Validators;

public sealed class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(command => command.Nome).NotEmpty().WithMessage(AccountErrors.InvalidName.Code);
        RuleFor(command => command.Tipo)
            .Must(type => type is not null && Enum.GetNames<AccountType>().Contains(type, StringComparer.OrdinalIgnoreCase))
            .WithMessage(AccountErrors.InvalidType.Code);
        RuleFor(command => command.Moeda).NotEmpty().WithMessage(AccountErrors.InvalidCurrency.Code);
        RuleFor(command => command.SaldoInicial).GreaterThanOrEqualTo(0).WithMessage(AccountErrors.InvalidInitialBalance.Code);
    }
}
