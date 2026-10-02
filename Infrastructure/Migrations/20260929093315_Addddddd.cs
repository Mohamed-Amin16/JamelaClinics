using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Addddddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TreasuryTransactionId",
                table: "DoctorWalletTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoctorWalletTransactions_TreasuryTransactionId",
                table: "DoctorWalletTransactions",
                column: "TreasuryTransactionId",
                unique: true,
                filter: "[TreasuryTransactionId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransactions_TreasuryTransactions_TreasuryTransactionId",
                table: "DoctorWalletTransactions",
                column: "TreasuryTransactionId",
                principalTable: "TreasuryTransactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransactions_TreasuryTransactions_TreasuryTransactionId",
                table: "DoctorWalletTransactions");

            migrationBuilder.DropIndex(
                name: "IX_DoctorWalletTransactions_TreasuryTransactionId",
                table: "DoctorWalletTransactions");

            migrationBuilder.DropColumn(
                name: "TreasuryTransactionId",
                table: "DoctorWalletTransactions");
        }
    }
}
