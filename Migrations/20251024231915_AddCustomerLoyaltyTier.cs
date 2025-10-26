using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalWebSite.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerLoyaltyTier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoyaltyTier",
                table: "Customers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoyaltyTier",
                table: "Customers");
        }
    }
}
