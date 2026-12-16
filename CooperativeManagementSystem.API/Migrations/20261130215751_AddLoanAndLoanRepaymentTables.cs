using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CooperativeManagementSystem.API.Migrations;

/// <inheritdoc />
public partial class _20261130215751_AddLoanAndLoanRepaymentTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Loans",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MemberId = table.Column<int>(type: "int", nullable: false),
                LoanAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                InterestRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                RepaymentPeriodMonths = table.Column<int>(type: "int", nullable: false),
                ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Loans", x => x.Id);
                table.ForeignKey(
                    name: "FK_Loans_Members_MemberId",
                    column: x => x.MemberId,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "LoanRepayments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                LoanId = table.Column<int>(type: "int", nullable: false),
                AmountPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                PaymentReference = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_LoanRepayments", x => x.Id);
                table.ForeignKey(
                    name: "FK_LoanRepayments_Loans_LoanId",
                    column: x => x.LoanId,
                    principalTable: "Loans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_LoanRepayments_LoanId",
            table: "LoanRepayments",
            column: "LoanId");

        migrationBuilder.CreateIndex(
            name: "IX_Loans_MemberId",
            table: "Loans",
            column: "MemberId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LoanRepayments");

        migrationBuilder.DropTable(
            name: "Loans");
    }
}
