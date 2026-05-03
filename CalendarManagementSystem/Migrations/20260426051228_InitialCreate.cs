using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalendarManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsGroup = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RemindBeforeMinutes = table.Column<int>(type: "int", nullable: false),
                    UserId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Users_UserId1",
                        column: x => x.UserId1,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GroupMeetings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupMeetings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupMeetings_Appointments_Id",
                        column: x => x.Id,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reminders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RemindTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reminders_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reminders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Participants",
                columns: table => new
                {
                    GroupMeetingId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Participants", x => new { x.UserId, x.GroupMeetingId });
                    table.ForeignKey(
                        name: "FK_Participants_GroupMeetings_GroupMeetingId",
                        column: x => x.GroupMeetingId,
                        principalTable: "GroupMeetings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Participants_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Username" },
                values: new object[,]
                {
                    { 1, "Võ Thị Nhân" },
                    { 2, "Nguyễn Thị Mai Trang" },
                    { 3, "Hoàng Điệp Tiên" }
                });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "Id", "EndTime", "IsGroup", "Location", "Name", "RemindBeforeMinutes", "StartTime", "UserId", "UserId1" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 27, 11, 0, 0, 0, DateTimeKind.Unspecified), false, "Phòng máy khu C", "Học lập trình .NET", 15, new DateTime(2026, 4, 27, 7, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 2, new DateTime(2026, 4, 28, 16, 0, 0, 0, DateTimeKind.Unspecified), true, "Thư viện tầng 3", "Review Database PBL3", 30, new DateTime(2026, 4, 28, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 3, new DateTime(2026, 4, 29, 11, 30, 0, 0, DateTimeKind.Unspecified), false, "Phòng máy khu B", "Vẽ đường cong B-Spline", 15, new DateTime(2026, 4, 29, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 4, new DateTime(2026, 4, 30, 10, 30, 0, 0, DateTimeKind.Unspecified), true, "Khu tự học khu C", "Họp nhóm Anh văn", 15, new DateTime(2026, 4, 30, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, null },
                    { 10, new DateTime(2026, 4, 30, 14, 0, 0, 0, DateTimeKind.Unspecified), true, "Online qua Google Meet", "Học nhóm Web nâng cao", 15, new DateTime(2026, 4, 30, 13, 0, 0, 0, DateTimeKind.Unspecified), 2, null }
                });

            migrationBuilder.InsertData(
                table: "GroupMeetings",
                column: "Id",
                value: 10);

            migrationBuilder.InsertData(
                table: "Reminders",
                columns: new[] { "Id", "AppointmentId", "IsRead", "RemindTime", "UserId" },
                values: new object[,]
                {
                    { 1, 1, false, new DateTime(2026, 4, 27, 6, 45, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 2, false, new DateTime(2026, 4, 28, 13, 30, 0, 0, DateTimeKind.Unspecified), 1 }
                });

            migrationBuilder.InsertData(
                table: "Participants",
                columns: new[] { "GroupMeetingId", "UserId", "Id" },
                values: new object[] { 10, 2, 0 });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_UserId",
                table: "Appointments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_UserId1",
                table: "Appointments",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Participants_GroupMeetingId",
                table: "Participants",
                column: "GroupMeetingId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_AppointmentId",
                table: "Reminders",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Reminders_UserId",
                table: "Reminders",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Participants");

            migrationBuilder.DropTable(
                name: "Reminders");

            migrationBuilder.DropTable(
                name: "GroupMeetings");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
