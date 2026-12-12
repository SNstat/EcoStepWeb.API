using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoStepWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class ApiChangesAfterFunctionalityMerge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxParticipants",
                table: "Activities");

            migrationBuilder.RenameColumn(
                name: "UserRole",
                table: "Users",
                newName: "IsAdmin");

            migrationBuilder.AddColumn<string>(
                name: "ActivationCode",
                table: "Activities",
                type: "TEXT",
                maxLength: 8,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivationCode",
                table: "Activities");

            migrationBuilder.RenameColumn(
                name: "IsAdmin",
                table: "Users",
                newName: "UserRole");

            migrationBuilder.AddColumn<int>(
                name: "MaxParticipants",
                table: "Activities",
                type: "INTEGER",
                nullable: true);
        }
    }
}
