using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureCustomUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventAttendeeRegistrations_Users_UserId",
                table: "EventAttendeeRegistrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "CustomUsers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomUsers",
                table: "CustomUsers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventAttendeeRegistrations_CustomUsers_UserId",
                table: "EventAttendeeRegistrations",
                column: "UserId",
                principalTable: "CustomUsers",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventAttendeeRegistrations_CustomUsers_UserId",
                table: "EventAttendeeRegistrations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomUsers",
                table: "CustomUsers");

            migrationBuilder.RenameTable(
                name: "CustomUsers",
                newName: "Users");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventAttendeeRegistrations_Users_UserId",
                table: "EventAttendeeRegistrations",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}
