using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOfferdddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OfferOrderId",
                table: "TreasuryTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfferOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemainingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    EmployeeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfferOrders_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OfferOrders_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TreasuryTransactions_OfferOrderId",
                table: "TreasuryTransactions",
                column: "OfferOrderId",
                unique: true,
                filter: "[OfferOrderId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OfferOrders_CompanyId",
                table: "OfferOrders",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_OfferOrders_EmployeeId",
                table: "OfferOrders",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TreasuryTransactions_OfferOrders_OfferOrderId",
                table: "TreasuryTransactions",
                column: "OfferOrderId",
                principalTable: "OfferOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TreasuryTransactions_OfferOrders_OfferOrderId",
                table: "TreasuryTransactions");

            migrationBuilder.DropTable(
                name: "OfferOrders");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropIndex(
                name: "IX_TreasuryTransactions_OfferOrderId",
                table: "TreasuryTransactions");

            migrationBuilder.DropColumn(
                name: "OfferOrderId",
                table: "TreasuryTransactions");
        }
    }
}
