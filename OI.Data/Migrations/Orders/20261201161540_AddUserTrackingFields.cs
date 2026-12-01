using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OI.Data.Migrations.Orders;

/// <inheritdoc />
public partial class _20261201161540_AddUserTrackingFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CompletedBy",
            table: "Orders",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "CreatedBy",
            table: "Orders",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: false,
            defaultValue: "System");

        migrationBuilder.AddColumn<string>(
            name: "ModifiedBy",
            table: "Orders",
            type: "nvarchar(150)",
            maxLength: 150,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CompletedBy",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "CreatedBy",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "ModifiedBy",
            table: "Orders");
    }
}
