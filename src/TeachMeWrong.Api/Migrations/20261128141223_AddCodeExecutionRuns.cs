using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TeachMeWrong.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCodeExecutionRuns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CodeExecutionRuns",
                columns: table => new
                {
                    CodeExecutionRunId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Language = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Code = table.Column<string>(type: "text", nullable: false),
                    Stdin = table.Column<string>(type: "character varying(16384)", maxLength: 16384, nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ExitCode = table.Column<int>(type: "integer", nullable: false),
                    Stdout = table.Column<string>(type: "character varying(131072)", maxLength: 131072, nullable: false),
                    Stderr = table.Column<string>(type: "character varying(131072)", maxLength: 131072, nullable: false),
                    Details = table.Column<string>(type: "character varying(4096)", maxLength: 4096, nullable: false),
                    Runner = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TimeoutMs = table.Column<int>(type: "integer", nullable: false),
                    DurationMs = table.Column<long>(type: "bigint", nullable: false),
                    RequestedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeExecutionRuns", x => x.CodeExecutionRunId);
                    table.ForeignKey(
                        name: "FK_CodeExecutionRuns_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CodeExecutionRuns_UserId_RequestedAt",
                table: "CodeExecutionRuns",
                columns: new[] { "UserId", "RequestedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CodeExecutionRuns");
        }
    }
}
