using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAlternativeCalculation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "alternative_name",
                table: "calculations",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 1L,
                column: "alternative_name",
                value: null);

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 2L,
                column: "alternative_name",
                value: null);

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 3L,
                column: "alternative_name",
                value: null);

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 4L,
                column: "alternative_name",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "alternative_name",
                table: "calculations");
        }
    }
}
