using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Data.Migrations
{
    /// <inheritdoc />
    public partial class update_notification_customs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "value",
                table: "custom_elements");

            migrationBuilder.AddColumn<string>(
                name: "element_value",
                table: "notification_custom_elements",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "key_name",
                table: "custom_elements",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "value_description",
                table: "custom_elements",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "value_name",
                table: "custom_elements",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "element_value",
                table: "notification_custom_elements");

            migrationBuilder.DropColumn(
                name: "key_name",
                table: "custom_elements");

            migrationBuilder.DropColumn(
                name: "value_description",
                table: "custom_elements");

            migrationBuilder.DropColumn(
                name: "value_name",
                table: "custom_elements");

            migrationBuilder.AddColumn<string>(
                name: "value",
                table: "custom_elements",
                type: "character varying(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");
        }
    }
}
