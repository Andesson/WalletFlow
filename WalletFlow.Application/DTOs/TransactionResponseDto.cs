
namespace WalletFlow.Application.DTOs
{
    public class TransactionResponseDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Amount { get; set; }
        public int Type { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public bool IsRecurring { get; set; }
    }
}
