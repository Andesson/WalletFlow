using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletFlow.Domain.Entities;

namespace WalletFlow.Infrastructure.Persistence.Configurations;

public sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");
        builder.HasKey(transaction => transaction.Id);
        builder.Property(transaction => transaction.Title).IsRequired().HasMaxLength(150);
        builder.Property(transaction => transaction.Description).HasMaxLength(500);
        builder.Property(transaction => transaction.Amount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(transaction => transaction.Type).IsRequired();
        builder.Property(transaction => transaction.Date).IsRequired();
        builder.Property(transaction => transaction.OccurredAt).IsRequired();
        builder.Property(transaction => transaction.CreatedAt).IsRequired();
        builder.Property(transaction => transaction.UpdatedAt).IsRequired();
        builder.Property(transaction => transaction.IsRecurring).HasDefaultValue(false);
        builder.Property(transaction => transaction.IsDeleted).HasDefaultValue(false);
        builder.Property(transaction => transaction.UserId).IsRequired();
        builder.HasOne(transaction => transaction.User).WithMany()
            .HasForeignKey(transaction => transaction.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(transaction => transaction.Account).WithMany()
            .HasForeignKey(transaction => transaction.AccountId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(transaction => transaction.Category).WithMany()
            .HasForeignKey(transaction => transaction.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(transaction => new { transaction.UserId, transaction.OccurredAt });
        builder.HasIndex(transaction => transaction.AccountId);
        builder.HasOne<TransactionGroup>().WithMany()
            .HasForeignKey(transaction => transaction.GroupId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(transaction => transaction.CategoryId);
        builder.HasIndex(transaction => transaction.GroupId);
    }
}
