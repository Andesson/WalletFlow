using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletFlow.Domain.Entities;

namespace WalletFlow.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);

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
