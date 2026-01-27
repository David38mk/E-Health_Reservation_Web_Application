using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ehealth.Migrations
{
    /// <inheritdoc />
    public partial class Appoint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_DoctorAvailability_DoctorAvailabilityId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Patient_PatientId",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_DoctorAvailabilityId",
                table: "Appointment");

            migrationBuilder.AddColumn<int>(
                name: "PatientId1",
                table: "Appointment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_DoctorAvailabilityId",
                table: "Appointment",
                column: "DoctorAvailabilityId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_PatientId1",
                table: "Appointment",
                column: "PatientId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_DoctorAvailability_DoctorAvailabilityId",
                table: "Appointment",
                column: "DoctorAvailabilityId",
                principalTable: "DoctorAvailability",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Patient_PatientId",
                table: "Appointment",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Patient_PatientId1",
                table: "Appointment",
                column: "PatientId1",
                principalTable: "Patient",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_DoctorAvailability_DoctorAvailabilityId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Patient_PatientId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Patient_PatientId1",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_DoctorAvailabilityId",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_PatientId1",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "PatientId1",
                table: "Appointment");

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_DoctorAvailabilityId",
                table: "Appointment",
                column: "DoctorAvailabilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_DoctorAvailability_DoctorAvailabilityId",
                table: "Appointment",
                column: "DoctorAvailabilityId",
                principalTable: "DoctorAvailability",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Patient_PatientId",
                table: "Appointment",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
