using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferddhhdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryTransactions_OfferOrders_OfferOrderId",
                table: "TreasuryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TreasuryTransactions_OfferOrderId",
                table: "TreasuryTransactions");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "OfferOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransactions_OfferOrderId",
                table: "TreasuryTransactions",
                column: "OfferOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryTransactions_OfferOrders_OfferOrderId",
                table: "TreasuryTransactions",
                column: "OfferOrderId",
                principalTable: "OfferOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryTransactions_OfferOrders_OfferOrderId",
                table: "TreasuryTransactions");

            migrationBuilder.DropIndex(
                name: "IX_TreasuryTransactions_OfferOrderId",
                table: "TreasuryTransactions");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "OfferOrders");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransactions_OfferOrderId",
                table: "TreasuryTransactions",
                column: "OfferOrderId",
                unique: true,
                filter: "[OfferOrderId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryTransactions_OfferOrders_OfferOrderId",
                table: "TreasuryTransactions",
                column: "OfferOrderId",
                principalTable: "OfferOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
