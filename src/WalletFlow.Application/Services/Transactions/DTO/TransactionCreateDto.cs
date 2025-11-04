
namespace WalletFlow.Application.Services.Transactions.DTO
{
    public class TransactionCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public int Type { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool IsRecurring { get; set; }
        public Guid UserId { get; set; }
    }
}
