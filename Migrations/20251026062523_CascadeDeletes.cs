using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalWebSite.Migrations
{
    /// <inheritdoc />
    public partial class CascadeDeletes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddOns_OwnerProfiles_OwnerId",
                table: "AddOns");

            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_Units_UnitId",
                table: "CartItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Commissions_Sales_TransactionId",
                table: "Commissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DiscountRules_OwnerProfiles_OwnerId",
                table: "DiscountRules");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransactions_Units_UnitId",
                table: "InventoryTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Sales_SaleId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_Customers_CustomerId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_OwnerProfiles_OwnerId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_Sales_SaleId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_Units_UnitId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Units_UnitId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Units_OwnerProfiles_OwnerId",
                table: "Units");

            migrationBuilder.AddForeignKey(
                name: "FK_AddOns_OwnerProfiles_OwnerId",
                table: "AddOns",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_Units_UnitId",
                table: "CartItems",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Commissions_Sales_TransactionId",
                table: "Commissions",
                column: "TransactionId",
                principalTable: "Sales",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountRules_OwnerProfiles_OwnerId",
                table: "DiscountRules",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransactions_Units_UnitId",
                table: "InventoryTransactions",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Sales_SaleId",
                table: "Payments",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_Customers_CustomerId",
                table: "Receipts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_OwnerProfiles_OwnerId",
                table: "Receipts",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_Sales_SaleId",
                table: "Receipts",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_Units_UnitId",
                table: "Receipts",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Units_UnitId",
                table: "Sales",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Units_OwnerProfiles_OwnerId",
                table: "Units",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AddOns_OwnerProfiles_OwnerId",
                table: "AddOns");

            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_Units_UnitId",
                table: "CartItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Commissions_Sales_TransactionId",
                table: "Commissions");

            migrationBuilder.DropForeignKey(
                name: "FK_DiscountRules_OwnerProfiles_OwnerId",
                table: "DiscountRules");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryTransactions_Units_UnitId",
                table: "InventoryTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Sales_SaleId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_Customers_CustomerId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_OwnerProfiles_OwnerId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_Sales_SaleId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Receipts_Units_UnitId",
                table: "Receipts");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Units_UnitId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Units_OwnerProfiles_OwnerId",
                table: "Units");

            migrationBuilder.AddForeignKey(
                name: "FK_AddOns_OwnerProfiles_OwnerId",
                table: "AddOns",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_Units_UnitId",
                table: "CartItems",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Commissions_Sales_TransactionId",
                table: "Commissions",
                column: "TransactionId",
                principalTable: "Sales",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DiscountRules_OwnerProfiles_OwnerId",
                table: "DiscountRules",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryTransactions_Units_UnitId",
                table: "InventoryTransactions",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Sales_SaleId",
                table: "Payments",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_Customers_CustomerId",
                table: "Receipts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_OwnerProfiles_OwnerId",
                table: "Receipts",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_Sales_SaleId",
                table: "Receipts",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "TransactionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Receipts_Units_UnitId",
                table: "Receipts",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Units_UnitId",
                table: "Sales",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Units_OwnerProfiles_OwnerId",
                table: "Units",
                column: "OwnerId",
                principalTable: "OwnerProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
