namespace WalletFlow.Domain.Errors;

public sealed class FinancialErrors : DomainError
{
    private FinancialErrors(string code, string message) : base(code, message)
    {
    }

    public static readonly FinancialErrors AccountNotExists = new("Account.NotExists", "A conta não existe.");
    public static readonly FinancialErrors CategoryNotExists = new("Category.NotExists", "A categoria não existe.");
    public static readonly FinancialErrors TransactionNotExists = new("Transaction.NotExists", "A transação não existe.");
    public static readonly FinancialErrors AccountInactive = new("Account.Inactive", "A conta está desativada.");
    public static readonly FinancialErrors CategoryInactive = new("Category.Inactive", "A categoria está desativada.");
    public static readonly FinancialErrors CategoryTypeMismatch = new("Category.TypeMismatch", "A categoria não corresponde ao tipo da transação.");
    public static readonly FinancialErrors CategoryHasTransactions = new("Category.HasTransactions", "Não é possível alterar o tipo de uma categoria vinculada a transações.");
    public static readonly FinancialErrors AuthenticatedUserRequired = new("Auth.UserRequired", "Não foi possível identificar o usuário autenticado.");
    public static readonly FinancialErrors InvalidPeriod = new("Financial.InvalidPeriod", "A data inicial deve ser anterior à data final.");
    public static readonly FinancialErrors InvalidPagination = new("Financial.InvalidPagination", "Página deve ser válida e pageSize deve estar entre 1 e 100.");
    public static readonly FinancialErrors CategoryHierarchyCycle = new("Category.HierarchyCycle", "A hierarquia da categoria não pode conter ciclos.");
    public static readonly FinancialErrors CategorySelfReference = new("Category.SelfReference", "Uma categoria não pode ser pai de si mesma.");
    public static readonly FinancialErrors CategoryGlobalMutation = new("Category.GlobalMutation", "Categorias globais não podem ser alteradas ou desativadas.");
    public static readonly FinancialErrors InvalidAccountType = new("Account.InvalidType", "Tipo de conta inválido.");
    public static readonly FinancialErrors InvalidTransactionType = new("Transaction.InvalidType", "Tipo de transação inválido.");
    public static readonly FinancialErrors InvalidUser = new("User.Invalid", "Usuário inválido.");
    public static readonly FinancialErrors InvalidAccountName = new("Account.InvalidName", "O nome da conta deve conter entre 1 e 100 caracteres.");
    public static readonly FinancialErrors InvalidOpeningBalance = new("Account.InvalidOpeningBalance", "O saldo inicial deve ser positivo e compatível com a precisão monetária.");
    public static readonly FinancialErrors InvalidCategoryName = new("Category.InvalidName", "O nome da categoria deve conter entre 1 e 100 caracteres.");
    public static readonly FinancialErrors InvalidCategoryParent = new("Category.InvalidParent", "A categoria pai é inválida.");
    public static readonly FinancialErrors InvalidCategoryCode = new("Category.InvalidCode", "O código da categoria é inválido.");
    public static readonly FinancialErrors InvalidTransactionTitle = new("Transaction.InvalidTitle", "O título da transação deve conter entre 1 e 150 caracteres.");
    public static readonly FinancialErrors InvalidTransactionAmount = new("Transaction.InvalidAmount", "O valor da transação deve ser maior que zero e compatível com a precisão monetária.");
    public static readonly FinancialErrors InvalidTransactionReferences = new("Transaction.InvalidReferences", "Usuário, conta e categoria são obrigatórios.");
    public static readonly FinancialErrors InvalidTransactionDescription = new("Transaction.InvalidDescription", "A descrição deve conter no máximo 500 caracteres.");
    public static readonly FinancialErrors InvalidTransactionGroupName = new("TransactionGroup.InvalidName", "O nome do agrupamento deve conter entre 1 e 150 caracteres.");
    public static readonly FinancialErrors InvalidTransactionGroupDescription = new("TransactionGroup.InvalidDescription", "A descrição deve conter no máximo 500 caracteres.");
    public static readonly FinancialErrors TransactionGroupInvalidPeriod = new("TransactionGroup.InvalidPeriod", "A data inicial deve ser anterior à data final.");
    public static readonly FinancialErrors TransactionGroupNotExists = new("TransactionGroup.NotExists", "O agrupamento não existe.");
    public static readonly FinancialErrors TransactionGroupInactive = new("TransactionGroup.Inactive", "O agrupamento está inativo.");
    public static readonly FinancialErrors TransactionNotInGroup = new("Transaction.NotInGroup", "A transação não pertence a este agrupamento.");
}
