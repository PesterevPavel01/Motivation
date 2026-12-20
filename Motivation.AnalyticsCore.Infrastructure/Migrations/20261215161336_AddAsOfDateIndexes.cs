using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Motivation.AnalyticsCore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAsOfDateIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_warehouse_transaction_AsOfDate",
                table: "warehouse_transaction",
                column: "AsOfDate");

            migrationBuilder.CreateIndex(
                name: "IX_receivables_AsOfDate",
                table: "receivables",
                column: "AsOfDate");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_balances_AsOfDate",
                table: "inventory_balances",
                column: "AsOfDate");

            migrationBuilder.CreateIndex(
                name: "IX_customer_transaction_AsOfDate",
                table: "customer_transaction",
                column: "AsOfDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_warehouse_transaction_AsOfDate",
                table: "warehouse_transaction");

            migrationBuilder.DropIndex(
                name: "IX_receivables_AsOfDate",
                table: "receivables");

            migrationBuilder.DropIndex(
                name: "IX_inventory_balances_AsOfDate",
                table: "inventory_balances");

            migrationBuilder.DropIndex(
                name: "IX_customer_transaction_AsOfDate",
                table: "customer_transaction");
        }
    }
}
