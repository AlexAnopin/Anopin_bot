using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Anopin.TelegramBot.Database.Data.Migrations
{
    /// <inheritdoc />
    public partial class history_indexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "response_message",
                table: "calculation_history",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "request_message",
                table: "calculation_history",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_calculation_history_calculation_id",
                table: "calculation_history",
                column: "calculation_id");

            migrationBuilder.CreateIndex(
                name: "IX_calculation_history_user_id",
                table: "calculation_history",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_calculation_history_calculations_calculation_id",
                table: "calculation_history",
                column: "calculation_id",
                principalTable: "calculations",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_calculation_history_user_user_id",
                table: "calculation_history",
                column: "user_id",
                principalTable: "user",
                principalColumn: "chat_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_calculation_history_calculations_calculation_id",
                table: "calculation_history");

            migrationBuilder.DropForeignKey(
                name: "FK_calculation_history_user_user_id",
                table: "calculation_history");

            migrationBuilder.DropIndex(
                name: "IX_calculation_history_calculation_id",
                table: "calculation_history");

            migrationBuilder.DropIndex(
                name: "IX_calculation_history_user_id",
                table: "calculation_history");

            migrationBuilder.AlterColumn<string>(
                name: "response_message",
                table: "calculation_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "request_message",
                table: "calculation_history",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(64)",
                oldMaxLength: 64,
                oldNullable: true);
        }
    }
}
