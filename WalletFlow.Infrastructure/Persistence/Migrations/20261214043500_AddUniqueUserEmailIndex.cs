using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WalletFlow.Infrastructure.Persistence.DbContext;

#nullable disable

namespace WalletFlow.Infrastructure.Persistence.Migrations;

[ExcludeFromCodeCoverage]
[DbContext(typeof(AppDbContext))]
[Migration("20261214043500_AddUniqueUserEmailIndex")]
public sealed class AddUniqueUserEmailIndex : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Users_Email",
            table: "Users",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Users_Email",
            table: "Users");
    }
}
