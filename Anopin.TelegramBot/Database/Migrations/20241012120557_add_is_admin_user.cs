using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Migrations
{
    /// <inheritdoc />
    public partial class add_is_admin_user : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_admin",
                table: "user",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_admin",
                table: "user");
        }
    }
}
