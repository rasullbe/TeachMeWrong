using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TeachMeWrong.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAiUsageLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GlobalAiUsages",
                columns: table => new
                {
                    GlobalAiUsageId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Provider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Window = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    WindowStartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Requests = table.Column<int>(type: "integer", nullable: false),
                    InputTokens = table.Column<int>(type: "integer", nullable: false),
                    OutputTokens = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalAiUsages", x => x.GlobalAiUsageId);
                });

            migrationBuilder.CreateTable(
                name: "UserAiUsagesDaily",
                columns: table => new
                {
                    UserAiUsageDailyId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    UtcDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OperationType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAiUsagesDaily", x => x.UserAiUsageDailyId);
                    table.ForeignKey(
                        name: "FK_UserAiUsagesDaily_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GlobalAiUsages_Provider_Window_WindowStartUtc",
                table: "GlobalAiUsages",
                columns: new[] { "Provider", "Window", "WindowStartUtc" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAiUsagesDaily_UserId_UtcDate_OperationType",
                table: "UserAiUsagesDaily",
                columns: new[] { "UserId", "UtcDate", "OperationType" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GlobalAiUsages");

            migrationBuilder.DropTable(
                name: "UserAiUsagesDaily");
        }
    }
}
