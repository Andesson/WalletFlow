
using WalletFlow.Domain.Enums;

namespace WalletFlow.Domain.Entities
{
    public class Transaction
    {
        protected Transaction() { }

        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsRecurring { get; set; }

        public Guid UserId { get; set; } 
        public User User { get; set; } = null!;

        public static Transaction Create(
            string title,
            string description,
            decimal amount,
            TransactionType type,
            DateTime date,
            Guid userId,
            bool isRecurring = false)
        {
            return new Transaction
            {
                Id = Guid.NewGuid(),
                Title = title,
                Description = description,
                Amount = amount,
                Type = type,
                Date = date,
                UserId = userId,
                IsRecurring = isRecurring
            };
        }

        public void Update(
            string title,
            string description,
            decimal amount,
            TransactionType type,
            DateTime date,
            bool isRecurring)
        {
            Title = title;
            Description = description;
            Amount = amount;
            Type = type;
            Date = date;
            IsRecurring = isRecurring;
        }

    }
}
