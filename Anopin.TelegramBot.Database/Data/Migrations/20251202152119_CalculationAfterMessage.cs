using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Data.Migrations
{
    /// <inheritdoc />
    public partial class CalculationAfterMessage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "after_message",
                table: "calculations",
                type: "character varying(1024)",
                maxLength: 1024,
                defaultValue: null,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "after_message",
                table: "calculations");
        }
    }
}
