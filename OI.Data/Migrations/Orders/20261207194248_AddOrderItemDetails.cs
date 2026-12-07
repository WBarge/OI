using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OI.Data.Migrations.Orders;

/// <inheritdoc />
public partial class _20261207194248_AddOrderItemDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrderItemCharacteristic",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductCharacteristicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItemCharacteristic", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderItemCharacteristic_OrderItems_OrderItemId",
                    column: x => x.OrderItemId,
                    principalTable: "OrderItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "OrderItemOptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductOptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                OptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItemOptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderItemOptions_OrderItems_OrderItemId",
                    column: x => x.OrderItemId,
                    principalTable: "OrderItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderItemCharacteristic_OrderItemId",
            table: "OrderItemCharacteristic",
            column: "OrderItemId");

        migrationBuilder.CreateIndex(
            name: "IX_OrderItemOptions_OrderItemId",
            table: "OrderItemOptions",
            column: "OrderItemId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderItemCharacteristic");

        migrationBuilder.DropTable(
            name: "OrderItemOptions");
    }
}
