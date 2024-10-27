using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Anopin.TelegramBot.Database.Migrations
{
    /// <inheritdoc />
    public partial class Initial_postgresql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "analyses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    full_text = table.Column<string>(type: "text", nullable: false),
                    link = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analyses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "calculation_history",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    calculation_id = table.Column<long>(type: "bigint", nullable: false),
                    request_message = table.Column<string>(type: "text", nullable: true),
                    response_message = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calculation_history", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "calculations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "text", nullable: false),
                    quota_per_user = table.Column<int>(type: "integer", nullable: false),
                    calculation_numbers = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calculations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    chat_id = table.Column<long>(type: "bigint", nullable: false),
                    username = table.Column<string>(type: "text", nullable: true),
                    firstname = table.Column<string>(type: "text", nullable: true),
                    lastname = table.Column<string>(type: "text", nullable: true),
                    is_admin = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user", x => x.chat_id);
                });

            migrationBuilder.CreateTable(
                name: "user_balance_calculation",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    calculation_id = table.Column<long>(type: "bigint", nullable: false),
                    quota = table.Column<int>(type: "integer", nullable: false)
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
                table: "analyses",
                columns: new[] { "id", "full_text", "link", "name" },
                values: new object[,]
                {
                    { 1L, "Для совместимости нужны лишь ваши даты рождения.\n\nЭто краткий разбор о вашей паре, буквально один абзац подходите или нет друг другу. Также пропишу программы развода, разгула, бесплодия (если они будут).\n\n• Разбор делаю по 100% предоплате.\n• Срок готовности 1-2 дня.\n\nСтоимость 250 рублей", "t.me/anopinacolada", "Совместимость" },
                    { 2L, "Для годового прогноза нужна лишь твоя дата рождения.\n\nЭто описание одной главной энергии года, возможные положительные и отрицательные события, рекомендации.\n\n• Прогноз делаю по 100% предоплате.\n• Срок готовности 3-5 дней.\n• По запросу смотрю ближайшие годы беременности и замужества.\n\nСтоимость 590 рублей", "t.me/anopinacolada", "Годовой прогноз" },
                    { 3L, "Для разбора финансов нужна лишь твоя дата рождения.\n\nУзнаешь, как в прошлой жизни обращалась с финансами. Что сейчас блокирует получение финансов, почему не получается заработать больше, через что идут деньги, рекомендации по увеличению, личный фин.код. Пропишу программы миллионера или бедности (есть или нет)\n\n• Разбор делаю по 100% предоплате.\n• Срок готовности 3-5 дней.\n\nСтоимость 1000 рублей", "t.me/anopinacolada", "Финансы" },
                    { 4L, "Для разбора канала отношений (почему нет отношений) нужна лишь твоя дата рождения\n\nНапишу почему не получается построить отношения, опишу твоего идеального партнера, дам рекомендации для гармонизации отношений, опишу как раскрыть сексуальность, а также, ты узнаешь где и когда можешь встретить своего мужчину.\n\n• Разбор делаю по 100% предоплате.\n• Срок готовности 3-5 дней.\n\nСтоимость 1000 рублей", "t.me/anopinacolada", "Отношения" },
                    { 5L, "Для полной матрицы судьбы нужна лишь твоя дата рождения.\n\nВ описание разбора входит:\n\nхарактер (сильные и слабые стороны);\nкармический хвост (кем была в прошлой жизни и как сейчас это на тебя влияет);\nфинансы (откуда идут деньги, что блокирует их получение);\nталанты (твой потенциал);\nотношения (ошибки во взаимодействии с партнером, описание идеального партнера, что делать для гармонии отношений);\nпредназначение (личное и социальное);\nродовой квадрат (негативные программы рода, которые передались тебе);\nчего хочет твое сердце.\n\n• Данный разбор делаю по предоплате 1000 рублей\n• Срок готовности 3-7 дней.\n• По запросу смотрю ближайшие годы беременности и замужества.\n• Формат pdf\n• Файл около 35 листов + голосовая инструкция\n\nСтоимость 3000 рублей", "t.me/anopinacolada", "Полный разбор" },
                    { 6L, "Для разбора детской матрицы нужна дата рождения ребенка и имя.\n\nЧто входит в разбор:\n\nописание характера ребенка\nего таланты\nподходящие кружки и секции\nрекомендации для родителей\nдля чего ребенок пришел к вам (чему он научит вас)\nошибки, которых следует избегать при общении с ребенком\nгодовой детский прогноз\n\n\nСтоимость 1500 рублей", "t.me/anopinacolada", "Детская матрица" }
                });

            migrationBuilder.InsertData(
                table: "calculations",
                columns: new[] { "id", "calculation_numbers", "name", "quota_per_user" },
                values: new object[,]
                {
                    { 1L, "2,3,5,6,10,11,13,18,19,20,21,22", "Беременность", 3 },
                    { 2L, "2,3,4,5,6,7,8,10,17,19,20,22", "Замужество", 3 },
                    { 3L, "7,10,13,20,21,22", "Переезд", 3 },
                    { 4L, "1,3,4,6,20,14,15,11,10,21", "Карьера", 3 }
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
                name: "analyses");

            migrationBuilder.DropTable(
                name: "calculation_history");

            migrationBuilder.DropTable(
                name: "user_balance_calculation");

            migrationBuilder.DropTable(
                name: "calculations");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
