using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CooperativeManagementSystem.API.Migrations;

/// <inheritdoc />
public partial class _20261206111436_AddIdempotencyKeyToLoanRepayment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<decimal>(
            name: "InterestRate",
            table: "Loans",
            type: "decimal(5,2)",
            precision: 5,
            scale: 2,
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(18,2)");

        migrationBuilder.AddColumn<string>(
            name: "IdempotencyKey",
            table: "LoanRepayments",
            type: "nvarchar(450)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_LoanRepayments_IdempotencyKey",
            table: "LoanRepayments",
            column: "IdempotencyKey",
            unique: true,
            filter: "[IdempotencyKey] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_LoanRepayments_IdempotencyKey",
            table: "LoanRepayments");

        migrationBuilder.DropColumn(
            name: "IdempotencyKey",
            table: "LoanRepayments");

        migrationBuilder.AlterColumn<decimal>(
            name: "InterestRate",
            table: "Loans",
            type: "decimal(18,2)",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(5,2)",
            oldPrecision: 5,
            oldScale: 2);
    }
}
