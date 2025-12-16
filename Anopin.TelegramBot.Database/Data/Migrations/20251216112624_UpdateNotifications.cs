using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Anopin.TelegramBot.Database.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notification_custom_elements");

            migrationBuilder.DropTable(
                name: "custom_elements");

            migrationBuilder.DropColumn(
                name: "content",
                table: "notifications");

            migrationBuilder.AddColumn<int>(
                name: "type",
                table: "notifications",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "notification_contents",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    notification_id = table.Column<long>(type: "bigint", nullable: false),
                    content_data = table.Column<string>(type: "character varying(25000)", maxLength: 25000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification_contents", x => x.id);
                    table.ForeignKey(
                        name: "FK_notification_contents_notifications_notification_id",
                        column: x => x.notification_id,
                        principalTable: "notifications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notification_elements",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    notification_id = table.Column<long>(type: "bigint", nullable: false),
                    element_value = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification_elements", x => x.id);
                    table.ForeignKey(
                        name: "FK_notification_elements_notifications_notification_id",
                        column: x => x.notification_id,
                        principalTable: "notifications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notification_contents_notification_id",
                table: "notification_contents",
                column: "notification_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_notification_elements_notification_id",
                table: "notification_elements",
                column: "notification_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notification_contents");

            migrationBuilder.DropTable(
                name: "notification_elements");

            migrationBuilder.DropColumn(
                name: "type",
                table: "notifications");

            migrationBuilder.AddColumn<string>(
                name: "content",
                table: "notifications",
                type: "character varying(3000)",
                maxLength: 3000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "custom_elements",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    key = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    key_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    value_description = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    value_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_custom_elements", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "notification_custom_elements",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    custom_element_id = table.Column<long>(type: "bigint", nullable: false),
                    notification_id = table.Column<long>(type: "bigint", nullable: false),
                    element_value = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification_custom_elements", x => x.id);
                    table.ForeignKey(
                        name: "FK_notification_custom_elements_custom_elements_custom_element~",
                        column: x => x.custom_element_id,
                        principalTable: "custom_elements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notification_custom_elements_notifications_notification_id",
                        column: x => x.notification_id,
                        principalTable: "notifications",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notification_custom_elements_custom_element_id",
                table: "notification_custom_elements",
                column: "custom_element_id");

            migrationBuilder.CreateIndex(
                name: "IX_notification_custom_elements_notification_id",
                table: "notification_custom_elements",
                column: "notification_id");
        }
    }
}
