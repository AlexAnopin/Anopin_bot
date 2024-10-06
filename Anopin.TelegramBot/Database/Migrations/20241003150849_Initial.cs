using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Anopin.TelegramBot.Database.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "calculations",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    quota_per_user = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calculations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    chat_id = table.Column<long>(type: "INTEGER", nullable: false),
                    username = table.Column<string>(type: "TEXT", nullable: true),
                    firstname = table.Column<string>(type: "TEXT", nullable: true),
                    lastname = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.chat_id);
                });

            migrationBuilder.CreateTable(
                name: "user_balance_calculation",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    user_id = table.Column<long>(type: "INTEGER", nullable: false),
                    calculation_id = table.Column<long>(type: "INTEGER", nullable: false),
                    quota = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_balance_calculation", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_balance_calculation_calculations_calculation_id",
                        column: x => x.calculation_id,
                        principalTable: "calculations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_user_balance_calculation_user_user_id",
                        column: x => x.user_id,
                        principalTable: "user",
                        principalColumn: "chat_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "calculations",
                columns: new[] { "id", "name", "quota_per_user" },
                values: new object[,]
                {
                    { 1L, "Беременность", 3 },
                    { 2L, "Замужество", 3 },
                    { 3L, "Переезд", 3 },
                    { 4L, "Карьера", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_user_balance_calculation_calculation_id",
                table: "user_balance_calculation",
                column: "calculation_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_balance_calculation_user_id",
                table: "user_balance_calculation",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_balance_calculation");

            migrationBuilder.DropTable(
                name: "calculations");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
