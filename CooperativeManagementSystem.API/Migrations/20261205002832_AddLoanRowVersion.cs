using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CooperativeManagementSystem.API.Migrations;

/// <inheritdoc />
public partial class _20261205002832_AddLoanRowVersion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<byte[]>(
            name: "RowVersion",
            table: "Loans",
            type: "rowversion",
            rowVersion: true,
            nullable: false,
            defaultValue: new byte[0]);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "RowVersion",
            table: "Loans");
    }
}
