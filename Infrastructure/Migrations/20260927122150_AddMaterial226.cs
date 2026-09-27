using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaterial226 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TreasuryTransactions_AppointmentId",
                table: "TreasuryTransactions");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransactions_AppointmentId",
                table: "TreasuryTransactions",
                column: "AppointmentId",
                unique: true,
                filter: "[AppointmentId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TreasuryTransactions_AppointmentId",
                table: "TreasuryTransactions");

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransactions_AppointmentId",
                table: "TreasuryTransactions",
                column: "AppointmentId");
        }
    }
}
