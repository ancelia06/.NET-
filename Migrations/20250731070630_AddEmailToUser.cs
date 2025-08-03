using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contact_CodeFirst.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Contacts",
                newName: "ContactName");

            migrationBuilder.RenameColumn(
                name: "DetailValue",
                table: "ContactDetails",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "DetailType",
                table: "ContactDetails",
                newName: "Email");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "ContactName",
                table: "Contacts",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "ContactDetails",
                newName: "DetailValue");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "ContactDetails",
                newName: "DetailType");
        }
    }
}
