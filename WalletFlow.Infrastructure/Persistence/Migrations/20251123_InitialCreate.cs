using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WalletFlow.Infrastructure.Persistence.DbContext;

#nullable disable

namespace WalletFlow.Infrastructure.Persistence.Migrations
{
 [ExcludeFromCodeCoverage]
 [DbContext(typeof(AppDbContext))]
 [Migration("20251123_InitialCreate")]
 public partial class InitialCreate : Migration
 {
 protected override void Up(MigrationBuilder migrationBuilder)
 {
 migrationBuilder.CreateTable(
 name: "Users",
 columns: table => new
 {
 Id = table.Column<Guid>(type: "char(36)", nullable: false),
 Name = table.Column<string>(type: "varchar(200)", maxLength:200, nullable: false),
 Email = table.Column<string>(type: "varchar(200)", maxLength:200, nullable: false),
 PasswordHash = table.Column<string>(type: "longtext", nullable: false)
 },
 constraints: table =>
 {
 table.PrimaryKey("PK_Users", x => x.Id);
 });

 migrationBuilder.CreateTable(
 name: "Transactions",
 columns: table => new
 {
 Id = table.Column<Guid>(type: "char(36)", nullable: false),
 Title = table.Column<string>(type: "varchar(150)", maxLength:150, nullable: false),
 Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
 Type = table.Column<int>(type: "int", nullable: false),
 Description = table.Column<string>(type: "varchar(500)", maxLength:500, nullable: true),
 Date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
 IsRecurring = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
 UserId = table.Column<Guid>(type: "char(36)", nullable: false)
 },
 constraints: table =>
 {
 table.PrimaryKey("PK_Transactions", x => x.Id);
 table.ForeignKey(
 name: "FK_Transactions_Users_UserId",
 column: x => x.UserId,
 principalTable: "Users",
 principalColumn: "Id",
 onDelete: ReferentialAction.Cascade);
 });

 migrationBuilder.CreateIndex(
 name: "IX_Transactions_UserId",
 table: "Transactions",
 column: "UserId");
 }

 protected override void Down(MigrationBuilder migrationBuilder)
 {
 migrationBuilder.DropTable(
 name: "Transactions");

 migrationBuilder.DropTable(
 name: "Users");
 }
 }
}
