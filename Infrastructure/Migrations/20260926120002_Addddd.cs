using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Addddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransaction_Appointments_AppointmentId",
                table: "DoctorWalletTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransaction_Doctors_DoctorId",
                table: "DoctorWalletTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransaction_Employees_EmployeeId",
                table: "DoctorWalletTransaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorWalletTransaction",
                table: "DoctorWalletTransaction");

            migrationBuilder.RenameTable(
                name: "DoctorWalletTransaction",
                newName: "DoctorWalletTransactions");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorWalletTransaction_EmployeeId",
                table: "DoctorWalletTransactions",
                newName: "IX_DoctorWalletTransactions_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorWalletTransaction_DoctorId",
                table: "DoctorWalletTransactions",
                newName: "IX_DoctorWalletTransactions_DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorWalletTransaction_AppointmentId",
                table: "DoctorWalletTransactions",
                newName: "IX_DoctorWalletTransactions_AppointmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorWalletTransactions",
                table: "DoctorWalletTransactions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransactions_Appointments_AppointmentId",
                table: "DoctorWalletTransactions",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransactions_Doctors_DoctorId",
                table: "DoctorWalletTransactions",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransactions_Employees_EmployeeId",
                table: "DoctorWalletTransactions",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransactions_Appointments_AppointmentId",
                table: "DoctorWalletTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransactions_Doctors_DoctorId",
                table: "DoctorWalletTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_DoctorWalletTransactions_Employees_EmployeeId",
                table: "DoctorWalletTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DoctorWalletTransactions",
                table: "DoctorWalletTransactions");

            migrationBuilder.RenameTable(
                name: "DoctorWalletTransactions",
                newName: "DoctorWalletTransaction");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorWalletTransactions_EmployeeId",
                table: "DoctorWalletTransaction",
                newName: "IX_DoctorWalletTransaction_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorWalletTransactions_DoctorId",
                table: "DoctorWalletTransaction",
                newName: "IX_DoctorWalletTransaction_DoctorId");

            migrationBuilder.RenameIndex(
                name: "IX_DoctorWalletTransactions_AppointmentId",
                table: "DoctorWalletTransaction",
                newName: "IX_DoctorWalletTransaction_AppointmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DoctorWalletTransaction",
                table: "DoctorWalletTransaction",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransaction_Appointments_AppointmentId",
                table: "DoctorWalletTransaction",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransaction_Doctors_DoctorId",
                table: "DoctorWalletTransaction",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorWalletTransaction_Employees_EmployeeId",
                table: "DoctorWalletTransaction",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
