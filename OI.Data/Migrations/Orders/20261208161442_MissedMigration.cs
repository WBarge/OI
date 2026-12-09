using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OI.Data.Migrations.Orders;

/// <inheritdoc />
public partial class _20261208161442_MissedMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "OrderCounters",
            keyColumn: "Id",
            keyValue: new Guid("c0ffee00-1234-5678-abcd-ef0123456789"),
            column: "NextOrderNumber",
            value: 10);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "OrderCounters",
            keyColumn: "Id",
            keyValue: new Guid("c0ffee00-1234-5678-abcd-ef0123456789"),
            column: "NextOrderNumber",
            value: 1000);
    }
}
