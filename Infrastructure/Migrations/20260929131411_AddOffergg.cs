using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOffergg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SpecialOfferBooking_Appointments_AppointmentId",
                table: "SpecialOfferBooking");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecialOfferBooking_Employees_EmployeeId",
                table: "SpecialOfferBooking");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecialOfferBooking_SpecialOffer_SpecialOfferId",
                table: "SpecialOfferBooking");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpecialOfferBooking",
                table: "SpecialOfferBooking");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpecialOffer",
                table: "SpecialOffer");

            migrationBuilder.RenameTable(
                name: "SpecialOfferBooking",
                newName: "SpecialOfferBookings");

            migrationBuilder.RenameTable(
                name: "SpecialOffer",
                newName: "SpecialOffers");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialOfferBooking_SpecialOfferId",
                table: "SpecialOfferBookings",
                newName: "IX_SpecialOfferBookings_SpecialOfferId");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialOfferBooking_EmployeeId",
                table: "SpecialOfferBookings",
                newName: "IX_SpecialOfferBookings_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialOfferBooking_AppointmentId",
                table: "SpecialOfferBookings",
                newName: "IX_SpecialOfferBookings_AppointmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpecialOfferBookings",
                table: "SpecialOfferBookings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpecialOffers",
                table: "SpecialOffers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialOfferBookings_Appointments_AppointmentId",
                table: "SpecialOfferBookings",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialOfferBookings_Employees_EmployeeId",
                table: "SpecialOfferBookings",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialOfferBookings_SpecialOffers_SpecialOfferId",
                table: "SpecialOfferBookings",
                column: "SpecialOfferId",
                principalTable: "SpecialOffers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SpecialOfferBookings_Appointments_AppointmentId",
                table: "SpecialOfferBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecialOfferBookings_Employees_EmployeeId",
                table: "SpecialOfferBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecialOfferBookings_SpecialOffers_SpecialOfferId",
                table: "SpecialOfferBookings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpecialOffers",
                table: "SpecialOffers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SpecialOfferBookings",
                table: "SpecialOfferBookings");

            migrationBuilder.RenameTable(
                name: "SpecialOffers",
                newName: "SpecialOffer");

            migrationBuilder.RenameTable(
                name: "SpecialOfferBookings",
                newName: "SpecialOfferBooking");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialOfferBookings_SpecialOfferId",
                table: "SpecialOfferBooking",
                newName: "IX_SpecialOfferBooking_SpecialOfferId");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialOfferBookings_EmployeeId",
                table: "SpecialOfferBooking",
                newName: "IX_SpecialOfferBooking_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_SpecialOfferBookings_AppointmentId",
                table: "SpecialOfferBooking",
                newName: "IX_SpecialOfferBooking_AppointmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpecialOffer",
                table: "SpecialOffer",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SpecialOfferBooking",
                table: "SpecialOfferBooking",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialOfferBooking_Appointments_AppointmentId",
                table: "SpecialOfferBooking",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialOfferBooking_Employees_EmployeeId",
                table: "SpecialOfferBooking",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialOfferBooking_SpecialOffer_SpecialOfferId",
                table: "SpecialOfferBooking",
                column: "SpecialOfferId",
                principalTable: "SpecialOffer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
