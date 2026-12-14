using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletFlow.Domain.Entities;

namespace WalletFlow.Infrastructure.Persistence.Configurations;

public sealed class TransactionGroupConfiguration : IEntityTypeConfiguration<TransactionGroup>
{
    public void Configure(EntityTypeBuilder<TransactionGroup> builder)
    {
        builder.ToTable("TransactionGroups");
        builder.HasKey(group => group.Id);
        builder.Property(group => group.UserId).IsRequired();
        builder.Property(group => group.Name).IsRequired().HasMaxLength(150);
        builder.Property(group => group.Description).HasMaxLength(500);
        builder.Property(group => group.IsActive).HasDefaultValue(true);
        builder.Property(group => group.CreatedAt).IsRequired();
        builder.Property(group => group.UpdatedAt).IsRequired();
        builder.HasOne<User>().WithMany().HasForeignKey(group => group.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(group => new { group.UserId, group.IsActive });
    }
}
