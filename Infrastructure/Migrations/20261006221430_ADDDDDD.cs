using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ADDDDDD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorSchedules_DoctorClinics_DoctorClinicId",
                table: "DoctorSchedules");

            migrationBuilder.DropTable(
                name: "AppointmentMaterials");

            migrationBuilder.DropTable(
                name: "Materials");

            migrationBuilder.DropIndex(
                name: "IX_DoctorSchedules_DoctorClinicId",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "DoctorClinicId",
                table: "DoctorSchedules");

            migrationBuilder.DropColumn(
                name: "VisitType",
                table: "Appointments");

            migrationBuilder.AddColumn<string>(
                name: "MaterialsDescription",
                table: "Appointments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaterialsDescription",
                table: "Appointments");

            migrationBuilder.AddColumn<int>(
                name: "DoctorClinicId",
                table: "DoctorSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VisitType",
                table: "Appointments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AppointmentMaterials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    MaterialId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    UnitPriceAtUsage = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppointmentMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppointmentMaterials_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppointmentMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorSchedules_DoctorClinicId",
                table: "DoctorSchedules",
                column: "DoctorClinicId");

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentMaterials_AppointmentId_MaterialId",
                table: "AppointmentMaterials",
                columns: new[] { "AppointmentId", "MaterialId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AppointmentMaterials_MaterialId",
                table: "AppointmentMaterials",
                column: "MaterialId");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorSchedules_DoctorClinics_DoctorClinicId",
                table: "DoctorSchedules",
                column: "DoctorClinicId",
                principalTable: "DoctorClinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
