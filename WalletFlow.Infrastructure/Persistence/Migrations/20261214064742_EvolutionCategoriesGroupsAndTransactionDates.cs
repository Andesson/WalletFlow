using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WalletFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    [ExcludeFromCodeCoverage]
    public partial class EvolutionCategoriesGroupsAndTransactionDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND COLUMN_NAME = 'CreatedAt'), 'SELECT 1', 'ALTER TABLE `Transactions` ADD `CreatedAt` datetime(6) NOT NULL DEFAULT ''0001-01-01 00:00:00'''); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND COLUMN_NAME = 'GroupId'), 'SELECT 1', 'ALTER TABLE `Transactions` ADD `GroupId` char(36) NULL'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND COLUMN_NAME = 'OccurredAt'), 'SELECT 1', 'ALTER TABLE `Transactions` ADD `OccurredAt` datetime(6) NOT NULL DEFAULT ''0001-01-01 00:00:00'''); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND COLUMN_NAME = 'UpdatedAt'), 'SELECT 1', 'ALTER TABLE `Transactions` ADD `UpdatedAt` datetime(6) NOT NULL DEFAULT ''0001-01-01 00:00:00'''); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND CONSTRAINT_NAME = 'FK_Categories_Users_UserId'), 'ALTER TABLE `Categories` DROP FOREIGN KEY `FK_Categories_Users_UserId`', 'SELECT 1'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Categories",
                type: "char(36)",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "char(36)");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND COLUMN_NAME = 'Code'), 'SELECT 1', 'ALTER TABLE `Categories` ADD `Code` varchar(100) CHARACTER SET utf8mb4 NOT NULL DEFAULT '''''''''); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND COLUMN_NAME = 'CreatedAt'), 'SELECT 1', 'ALTER TABLE `Categories` ADD `CreatedAt` datetime(6) NOT NULL DEFAULT ''0001-01-01 00:00:00'''); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND COLUMN_NAME = 'IsSystem'), 'SELECT 1', 'ALTER TABLE `Categories` ADD `IsSystem` tinyint(1) NOT NULL DEFAULT FALSE'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND COLUMN_NAME = 'ParentCategoryId'), 'SELECT 1', 'ALTER TABLE `Categories` ADD `ParentCategoryId` char(36) NULL'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND COLUMN_NAME = 'UpdatedAt'), 'SELECT 1', 'ALTER TABLE `Categories` ADD `UpdatedAt` datetime(6) NOT NULL DEFAULT ''0001-01-01 00:00:00'''); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("UPDATE Transactions SET OccurredAt = Date, CreatedAt = Date, UpdatedAt = Date WHERE OccurredAt = '0001-01-01 00:00:00' OR CreatedAt = '0001-01-01 00:00:00' OR UpdatedAt = '0001-01-01 00:00:00';");
            migrationBuilder.Sql("UPDATE Categories SET Code = CONCAT('legacy-', LOWER(HEX(Id))) WHERE Code = '' OR Code IS NULL; UPDATE Categories SET CreatedAt = UTC_TIMESTAMP(), UpdatedAt = UTC_TIMESTAMP() WHERE CreatedAt = '0001-01-01 00:00:00' OR UpdatedAt = '0001-01-01 00:00:00';");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND CONSTRAINT_NAME = 'FK_Transactions_TransactionGroups_GroupId'), 'ALTER TABLE `Transactions` DROP FOREIGN KEY `FK_Transactions_TransactionGroups_GroupId`', 'SELECT 1'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("ALTER TABLE `Transactions` MODIFY COLUMN `GroupId` char(36) NULL;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND CONSTRAINT_NAME = 'FK_Categories_Categories_ParentCategoryId'), 'ALTER TABLE `Categories` DROP FOREIGN KEY `FK_Categories_Categories_ParentCategoryId`', 'SELECT 1'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND CONSTRAINT_NAME = 'FK_Transactions_Categories_CategoryId'), 'ALTER TABLE `Transactions` DROP FOREIGN KEY `FK_Transactions_Categories_CategoryId`', 'SELECT 1'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("ALTER TABLE `Transactions` MODIFY COLUMN `CategoryId` char(36) NULL;");
            migrationBuilder.Sql("ALTER TABLE `Categories` MODIFY COLUMN `Id` char(36) NOT NULL;");
            migrationBuilder.Sql("ALTER TABLE `Categories` MODIFY COLUMN `ParentCategoryId` char(36) NULL;");

            migrationBuilder.Sql("CREATE TABLE IF NOT EXISTS `TransactionGroups` (`Id` char(36) NOT NULL, `UserId` char(36) NOT NULL, `Name` varchar(150) CHARACTER SET utf8mb4 NOT NULL, `Description` varchar(500) CHARACTER SET utf8mb4 NULL, `StartDate` datetime(6) NULL, `EndDate` datetime(6) NULL, `IsActive` tinyint(1) NOT NULL DEFAULT TRUE, `CreatedAt` datetime(6) NOT NULL, `UpdatedAt` datetime(6) NOT NULL, CONSTRAINT `PK_TransactionGroups` PRIMARY KEY (`Id`), CONSTRAINT `FK_TransactionGroups_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`Id`) ON DELETE CASCADE) CHARACTER SET=utf8mb4;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND INDEX_NAME = 'IX_Transactions_GroupId'), 'SELECT 1', 'CREATE INDEX `IX_Transactions_GroupId` ON `Transactions` (`GroupId`)'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND INDEX_NAME = 'IX_Categories_Code'), 'SELECT 1', 'CREATE UNIQUE INDEX `IX_Categories_Code` ON `Categories` (`Code`)'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND INDEX_NAME = 'IX_Categories_ParentCategoryId'), 'SELECT 1', 'CREATE INDEX `IX_Categories_ParentCategoryId` ON `Categories` (`ParentCategoryId`)'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.STATISTICS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'TransactionGroups' AND INDEX_NAME = 'IX_TransactionGroups_UserId_IsActive'), 'SELECT 1', 'CREATE INDEX `IX_TransactionGroups_UserId_IsActive` ON `TransactionGroups` (`UserId`, `IsActive`)'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");

            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Categories' AND CONSTRAINT_NAME = 'FK_Categories_Categories_ParentCategoryId'), 'SELECT 1', 'ALTER TABLE `Categories` ADD CONSTRAINT `FK_Categories_Categories_ParentCategoryId` FOREIGN KEY (`ParentCategoryId`) REFERENCES `Categories` (`Id`) ON DELETE RESTRICT'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND CONSTRAINT_NAME = 'FK_Transactions_TransactionGroups_GroupId'), 'SELECT 1', 'ALTER TABLE `Transactions` ADD CONSTRAINT `FK_Transactions_TransactionGroups_GroupId` FOREIGN KEY (`GroupId`) REFERENCES `TransactionGroups` (`Id`) ON DELETE SET NULL'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
            migrationBuilder.Sql("SET @sql = IF(EXISTS(SELECT 1 FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND TABLE_NAME = 'Transactions' AND CONSTRAINT_NAME = 'FK_Transactions_Categories_CategoryId'), 'SELECT 1', 'ALTER TABLE `Transactions` ADD CONSTRAINT `FK_Transactions_Categories_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Categories` (`Id`) ON DELETE RESTRICT'); PREPARE stmt FROM @sql; EXECUTE stmt; DEALLOCATE PREPARE stmt;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Categories_ParentCategoryId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_TransactionGroups_GroupId",
                table: "Transactions");

            migrationBuilder.DropTable(
                name: "TransactionGroups");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_GroupId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Code",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Categories_ParentCategoryId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OccurredAt",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "IsSystem",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "ParentCategoryId",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Categories");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "Categories",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci",
                oldClrType: typeof(Guid),
                oldType: "char(36)",
                oldNullable: true)
                .OldAnnotation("Relational:Collation", "ascii_general_ci");
        }
    }
}
