using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletFlow.Domain.Entities;

namespace WalletFlow.Infrastructure.Persistence.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);
        builder.Property(category => category.Name).IsRequired().HasMaxLength(100);
        builder.Property(category => category.Type).IsRequired();
        builder.Property(category => category.IsActive).HasDefaultValue(true);
        builder.HasOne<User>().WithMany().HasForeignKey(category => category.UserId)
            .OnDelete(DeleteBehavior.Cascade).IsRequired();
        builder.HasIndex(category => new { category.UserId, category.Name, category.Type });
    }
}
