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
        builder.Property(category => category.Id)
            .HasColumnType("char(36)")
            .HasCharSet("ascii");
        builder.Property(category => category.UserId)
            .HasColumnType("char(36)")
            .HasCharSet("ascii");
        builder.Property(category => category.Name).IsRequired().HasMaxLength(100);
        builder.Property(category => category.Code).IsRequired().HasMaxLength(100);
        builder.Property(category => category.Type).IsRequired();
        builder.Property(category => category.IsActive).HasDefaultValue(true);
        builder.Property(category => category.IsSystem).HasDefaultValue(false);
        builder.Property(category => category.CreatedAt).IsRequired();
        builder.Property(category => category.UpdatedAt).IsRequired();
        builder.HasOne<User>().WithMany().HasForeignKey(category => category.UserId)
            .OnDelete(DeleteBehavior.Cascade).IsRequired(false);
        builder.HasOne<Category>().WithMany().HasForeignKey(category => category.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict).IsRequired(false);
        builder.HasIndex(category => category.Code).IsUnique();
        builder.HasIndex(category => new { category.UserId, category.Name, category.Type });
    }
}
