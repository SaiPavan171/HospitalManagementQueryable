using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HospitalManagementQueryable.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Doctor",
                columns: new[] { "Id", "ClinicLocation", "CreatedAt", "ExperienceYears", "MaxDailyAppointments", "Name", "Specialization", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "MG Road, Bengaluru", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), 12, 15, "Dr.Ananya Rao", "Cardiology", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 2, "Indiranagar, Bengaluru", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), 8, 10, "Dr. Vikram Sharma", "Orthopedics", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local) }
                });

            migrationBuilder.InsertData(
                table: "Patient",
                columns: new[] { "Id", "CreatedAt", "DoctorId", "Email", "FirstName", "IsActive", "LastName", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), 1, "rohan.mehta@example.com", "Rohan", true, "Mehta", 987654321, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 2, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), 1, "priya.nair@example.com", "Priya", true, "Nair", 917654321, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local) }
                });

            migrationBuilder.InsertData(
                table: "Appointment",
                columns: new[] { "Id", "CheckInAt", "CompletedAt", "CreatedAt", "Date", "Description", "DoctorId", "FeedbackRating", "IsResolved", "PatientId", "ResolutionNotes", "StartedAt", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), "Routine heart check-up and ECG", 1, 0, false, 1, "Pending consultation", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), "Scheduled", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local) },
                    { 2, new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), "Follow-up for knee pain treatment", 2, 0, false, 2, "Pending consultation", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local), "Scheduled", new DateTime(2026, 3, 3, 0, 0, 0, 0, DateTimeKind.Local) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Appointment",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appointment",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Patient",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Patient",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Doctor",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
