using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Migrations
{
    /// <inheritdoc />
    public partial class add_history : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "calculation_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    user_id = table.Column<long>(type: "INTEGER", nullable: false),
                    calculation_id = table.Column<long>(type: "INTEGER", nullable: false),
                    request_message = table.Column<string>(type: "TEXT", nullable: false),
                    response_message = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calculation_history", x => x.id);
                });

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 3L,
                column: "calculation_numbers",
                value: "7,10,13,20,21,22");

            migrationBuilder.UpdateData(
                table: "calculations",
                keyColumn: "id",
                keyValue: 4L,
                column: "calculation_numbers",
                value: "1,3,4,6,20,14,15,11,10,21");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "calculation_history");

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
    }
}
