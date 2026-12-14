using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletFlow.Domain.Aggregates;

namespace WalletFlow.Infrastructure.Persistence.Configurations;

public sealed class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");
        builder.HasKey(account => account.Id);
        builder.Property(account => account.Name).IsRequired().HasMaxLength(100);
        builder.Property(account => account.Type).IsRequired();
        builder.Property(account => account.Balance).HasColumnName("Balance").HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(account => account.IsActive).HasDefaultValue(true);
        builder.HasOne(account => account.User)
            .WithMany()
            .HasForeignKey(account => account.UserId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
        builder.HasIndex(account => new { account.UserId, account.Name });
    }
}
