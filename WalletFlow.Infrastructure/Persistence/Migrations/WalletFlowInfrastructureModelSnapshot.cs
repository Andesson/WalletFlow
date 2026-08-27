using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WalletFlow.Infrastructure.Persistence.DbContext;

#nullable disable

namespace WalletFlow.Infrastructure.Persistence.Migrations
{
 [DbContext(typeof(AppDbContext))]
 partial class WalletFlowInfrastructureModelSnapshot : ModelSnapshot
 {
 protected override void BuildModel(ModelBuilder modelBuilder)
 {
 modelBuilder
 .HasAnnotation("ProductVersion", "EFCore9.0.0")
 .HasAnnotation("Relational:MaxIdentifierLength",64);

 modelBuilder.Entity("WalletFlow.Domain.Entities.User", b =>
 {
 b.Property<Guid>("Id")
 .ValueGeneratedOnAdd()
 .HasColumnType("char(36)");

 b.Property<string>("Email")
 .IsRequired()
 .HasMaxLength(200)
 .HasColumnType("varchar(200)");

 b.Property<string>("Name")
 .IsRequired()
 .HasMaxLength(200)
 .HasColumnType("varchar(200)");

 b.Property<string>("PasswordHash")
 .IsRequired()
 .HasColumnType("longtext");

 b.HasKey("Id");

 b.ToTable("Users");
 });

 modelBuilder.Entity("WalletFlow.Domain.Entities.Transaction", b =>
 {
 b.Property<Guid>("Id")
 .ValueGeneratedOnAdd()
 .HasColumnType("char(36)");

 b.Property<string>("Description")
 .HasMaxLength(500)
 .HasColumnType("varchar(500)");

 b.Property<decimal>("Amount")
 .HasColumnType("decimal(18,2)");

 b.Property<DateTime>("Date")
 .HasColumnType("datetime(6)");

 b.Property<bool>("IsRecurring")
 .HasColumnType("tinyint(1)")
 .HasDefaultValue(false);

 b.Property<string>("Title")
 .IsRequired()
 .HasMaxLength(150)
 .HasColumnType("varchar(150)");

 b.Property<int>("Type")
 .HasColumnType("int");

 b.Property<Guid>("UserId")
 .HasColumnType("char(36)");

 b.HasKey("Id");

 b.HasIndex("UserId");

 b.ToTable("Transactions");
 });

 modelBuilder.Entity("WalletFlow.Domain.Entities.Transaction", b =>
 {
 b.HasOne("WalletFlow.Domain.Entities.User", null)
 .WithMany("Transactions")
 .HasForeignKey("UserId")
 .OnDelete(DeleteBehavior.Cascade)
 .IsRequired();
 });
 }
 }
}
