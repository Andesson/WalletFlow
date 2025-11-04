using FluentValidation;
using static WalletFlow.Domain.Errors.DomainError;

namespace WalletFlow.Application.Validators
{
    public static class ValidatorExtensions
    {
        public static bool TryValidate<T>(
            this IValidator<T> validator,
            T instance,
            out ValidationError? error)
        {
            error = null;
            var result = validator.Validate(instance);
            if (!result.IsValid)
            {
                var firstError = result.Errors.First();
                error = new ValidationError(firstError.ErrorMessage);
                return true;
            }
            return false;
        }
    }
}
