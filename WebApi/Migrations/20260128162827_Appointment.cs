using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    /// <inheritdoc />
    public partial class Appointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Appointments_AppointmentId",
                schema: "identity",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Timeslots_TimeSlotId",
                schema: "identity",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Patients_Appointments_AppointmentId",
                schema: "identity",
                table: "Patients");

            migrationBuilder.DropForeignKey(
                name: "FK_Timeslots_Appointments_AppointmentId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_Timeslots_AppointmentId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_Patients_AppointmentId",
                schema: "identity",
                table: "Patients");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_AppointmentId",
                schema: "identity",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_TimeSlotId",
                schema: "identity",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "AppointmentId",
                schema: "identity",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "AppointmentId",
                schema: "identity",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "TimeSlotId",
                schema: "identity",
                table: "Doctors");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "identity",
                table: "Patients",
                newName: "PatientName");

            migrationBuilder.RenameColumn(
                name: "Name",
                schema: "identity",
                table: "Doctors",
                newName: "DoctorName");

            migrationBuilder.RenameColumn(
                name: "ClinicId",
                schema: "identity",
                table: "Appointments",
                newName: "Appointment_Description");

            migrationBuilder.AlterColumn<string>(
                name: "DoctorId",
                schema: "identity",
                table: "Timeslots",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AppointmentId",
                schema: "identity",
                table: "Timeslots",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PatientId",
                schema: "identity",
                table: "Timeslots",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "PatientId",
                schema: "identity",
                table: "Appointments",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DoctorId",
                schema: "identity",
                table: "Appointments",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Timeslots_AppointmentId",
                schema: "identity",
                table: "Timeslots",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Timeslots_DoctorId",
                schema: "identity",
                table: "Timeslots",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId",
                schema: "identity",
                table: "Appointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                schema: "identity",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Doctors_DoctorId",
                schema: "identity",
                table: "Appointments",
                column: "DoctorId",
                principalSchema: "identity",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Patients_PatientId",
                schema: "identity",
                table: "Appointments",
                column: "PatientId",
                principalSchema: "identity",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Timeslots_Appointments_AppointmentId",
                schema: "identity",
                table: "Timeslots",
                column: "AppointmentId",
                principalSchema: "identity",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Timeslots_Doctors_DoctorId",
                schema: "identity",
                table: "Timeslots",
                column: "DoctorId",
                principalSchema: "identity",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Doctors_DoctorId",
                schema: "identity",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Patients_PatientId",
                schema: "identity",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Timeslots_Appointments_AppointmentId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.DropForeignKey(
                name: "FK_Timeslots_Doctors_DoctorId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_Timeslots_AppointmentId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_Timeslots_DoctorId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_DoctorId",
                schema: "identity",
                table: "Appointments");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_PatientId",
                schema: "identity",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "PatientId",
                schema: "identity",
                table: "Timeslots");

            migrationBuilder.RenameColumn(
                name: "PatientName",
                schema: "identity",
                table: "Patients",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "DoctorName",
                schema: "identity",
                table: "Doctors",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Appointment_Description",
                schema: "identity",
                table: "Appointments",
                newName: "ClinicId");

            migrationBuilder.AlterColumn<string>(
                name: "DoctorId",
                schema: "identity",
                table: "Timeslots",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "AppointmentId",
                schema: "identity",
                table: "Timeslots",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "AppointmentId",
                schema: "identity",
                table: "Patients",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppointmentId",
                schema: "identity",
                table: "Doctors",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TimeSlotId",
                schema: "identity",
                table: "Doctors",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PatientId",
                schema: "identity",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "DoctorId",
                schema: "identity",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Timeslots_AppointmentId",
                schema: "identity",
                table: "Timeslots",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_AppointmentId",
                schema: "identity",
                table: "Patients",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_AppointmentId",
                schema: "identity",
                table: "Doctors",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_TimeSlotId",
                schema: "identity",
                table: "Doctors",
                column: "TimeSlotId");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Appointments_AppointmentId",
                schema: "identity",
                table: "Doctors",
                column: "AppointmentId",
                principalSchema: "identity",
                principalTable: "Appointments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Timeslots_TimeSlotId",
                schema: "identity",
                table: "Doctors",
                column: "TimeSlotId",
                principalSchema: "identity",
                principalTable: "Timeslots",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Patients_Appointments_AppointmentId",
                schema: "identity",
                table: "Patients",
                column: "AppointmentId",
                principalSchema: "identity",
                principalTable: "Appointments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Timeslots_Appointments_AppointmentId",
                schema: "identity",
                table: "Timeslots",
                column: "AppointmentId",
                principalSchema: "identity",
                principalTable: "Appointments",
                principalColumn: "Id");
        }
    }
}
