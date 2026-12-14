using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletFlow.Domain.Entities;

namespace WalletFlow.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        internal const string EmailUniqueIndexName = "IX_Users_Email";

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                .HasColumnType("char(36)")
                .HasCharSet("ascii");

            builder.Property(u => u.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.OwnsOne(x => x.Email,
                email =>
                {
                    email.Property(x => x.Value)
                        .HasColumnName("Email")
                        .HasMaxLength(200)
                        .IsRequired();
                    email.HasIndex(x => x.Value)
                        .IsUnique()
                        .HasDatabaseName(EmailUniqueIndexName);
                });

            builder.OwnsOne(x => x.PasswordHash,
                passwordHash =>
                {
                    passwordHash.Property(x => x.Value)
                        .HasColumnName("PasswordHash")
                        .HasMaxLength(200)
                        .IsRequired();
                });
        }
    }
}
