using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Migrations
{
    /// <inheritdoc />
    public partial class add_calculation_points : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "calculation_numbers",
                table: "calculations",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 1L,
                column: "calculation_numbers",
                value: "2,3,5,6,10,11,13,18,19,20,21,22");

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 2L,
                column: "calculation_numbers",
                value: "2,3,4,5,6,7,8,10,17,19,20,22");

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 3L,
                column: "calculation_numbers",
                value: "1,2,3");

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 4L,
                column: "calculation_numbers",
                value: "1,2,3");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "calculation_numbers",
                table: "calculations");
        }
    }
}
