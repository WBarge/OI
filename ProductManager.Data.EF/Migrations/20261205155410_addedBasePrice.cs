using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductManager.Data.EF.Migrations;

/// <inheritdoc />
public partial class _20261205155410_addedBasePrice : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "BasePrice",
            table: "Product",
            type: "decimal(10,2)",
            precision: 10,
            scale: 2,
            nullable: false,
            defaultValue: 0m);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "BasePrice",
            table: "Product");
    }
}
