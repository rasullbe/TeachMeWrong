using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TeachMeWrong.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddBackendAuthoritativeFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AchievementNotificationsEnabled",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowFriendRequests",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Users",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmailNotificationsEnabled",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EmailVerifiedAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExperiencePoints",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "FriendRequestNotificationsEnabled",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ProfileIsPublic",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "ShowEmailToFriends",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ExpectedStdout",
                table: "ProjectSubmissions",
                type: "character varying(16384)",
                maxLength: 16384,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "ProjectSubmissions",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceCode",
                table: "ProjectSubmissions",
                type: "character varying(200000)",
                maxLength: 200000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TestStdin",
                table: "ProjectSubmissions",
                type: "character varying(16384)",
                maxLength: 16384,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TimeoutMs",
                table: "ProjectSubmissions",
                type: "integer",
                nullable: false,
                defaultValue: 10000);

            migrationBuilder.AddColumn<long>(
                name: "CodeExecutionRunId",
                table: "AutomatedCheckRuns",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccountTokens",
                columns: table => new
                {
                    AccountTokenId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    TokenType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UsedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountTokens", x => x.AccountTokenId);
                    table.ForeignKey(
                        name: "FK_AccountTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperienceAwards",
                columns: table => new
                {
                    ExperienceAwardId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SourceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SourceId = table.Column<long>(type: "bigint", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    AwardedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperienceAwards", x => x.ExperienceAwardId);
                    table.ForeignKey(
                        name: "FK_ExperienceAwards_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Friendships",
                columns: table => new
                {
                    FriendshipId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RequesterId = table.Column<long>(type: "bigint", nullable: false),
                    AddresseeId = table.Column<long>(type: "bigint", nullable: false),
                    LowUserId = table.Column<long>(type: "bigint", nullable: false),
                    HighUserId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RespondedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Friendships", x => x.FriendshipId);
                    table.ForeignKey(
                        name: "FK_Friendships_Users_AddresseeId",
                        column: x => x.AddresseeId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Friendships_Users_RequesterId",
                        column: x => x.RequesterId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLearningDirections",
                columns: table => new
                {
                    UserLearningDirectionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Direction = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLearningDirections", x => x.UserLearningDirectionId);
                    table.ForeignKey(
                        name: "FK_UserLearningDirections_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AutomatedCheckRuns_CodeExecutionRunId",
                table: "AutomatedCheckRuns",
                column: "CodeExecutionRunId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountTokens_TokenHash",
                table: "AccountTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountTokens_UserId_TokenType_ExpiresAt",
                table: "AccountTokens",
                columns: new[] { "UserId", "TokenType", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ExperienceAwards_UserId_SourceType_SourceId",
                table: "ExperienceAwards",
                columns: new[] { "UserId", "SourceType", "SourceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_AddresseeId_Status",
                table: "Friendships",
                columns: new[] { "AddresseeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_LowUserId_HighUserId",
                table: "Friendships",
                columns: new[] { "LowUserId", "HighUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Friendships_RequesterId_Status",
                table: "Friendships",
                columns: new[] { "RequesterId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_UserLearningDirections_UserId_Direction",
                table: "UserLearningDirections",
                columns: new[] { "UserId", "Direction" },
                unique: true);

            // Backfill from existing data and seed the ledger so no historical award is paid twice.
            migrationBuilder.Sql("""
                INSERT INTO "ExperienceAwards" ("UserId", "SourceType", "SourceId", "Points", "Reason", "AwardedAt")
                SELECT ua."UserId", 'Achievement', ua."AchievementId", a."ExperienceReward",
                       'Backfill: existing achievement ' || a."Name", COALESCE(ua."EarnedAt", NOW())
                FROM "UserAchievements" ua
                JOIN "Achievements" a ON a."AchievementId" = ua."AchievementId"
                WHERE a."ExperienceReward" > 0
                ON CONFLICT ("UserId", "SourceType", "SourceId") DO NOTHING;

                INSERT INTO "ExperienceAwards" ("UserId", "SourceType", "SourceId", "Points", "Reason", "AwardedAt")
                SELECT ea."UserId", 'ExerciseAssessment', ea."ExerciseAttemptId", 50,
                       'Backfill: passed exercise assessment', COALESCE(ass."AssessedAt", NOW())
                FROM "ExerciseAssessments" ass
                JOIN "ExerciseAttempts" ea ON ea."ExerciseAttemptId" = ass."ExerciseAttemptId"
                WHERE ass."Passed" = TRUE
                ON CONFLICT ("UserId", "SourceType", "SourceId") DO NOTHING;

                INSERT INTO "ExperienceAwards" ("UserId", "SourceType", "SourceId", "Points", "Reason", "AwardedAt")
                SELECT ps."UserId", 'ProjectEvaluation', ps."ProjectSubmissionId", 250,
                       'Backfill: passed project evaluation', COALESCE(fpe."EvaluatedAt", NOW())
                FROM "FinalProjectEvaluations" fpe
                JOIN "ProjectSubmissions" ps ON ps."ProjectSubmissionId" = fpe."ProjectSubmissionId"
                WHERE fpe."Passed" = TRUE
                ON CONFLICT ("UserId", "SourceType", "SourceId") DO NOTHING;

                UPDATE "Users" AS u
                SET "ExperiencePoints" = COALESCE(
                    (SELECT SUM(aw."Points") FROM "ExperienceAwards" aw WHERE aw."UserId" = u."UserId"), 0);
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_AutomatedCheckRuns_CodeExecutionRuns_CodeExecutionRunId",
                table: "AutomatedCheckRuns",
                column: "CodeExecutionRunId",
                principalTable: "CodeExecutionRuns",
                principalColumn: "CodeExecutionRunId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutomatedCheckRuns_CodeExecutionRuns_CodeExecutionRunId",
                table: "AutomatedCheckRuns");

            migrationBuilder.DropTable(
                name: "AccountTokens");

            migrationBuilder.DropTable(
                name: "ExperienceAwards");

            migrationBuilder.DropTable(
                name: "Friendships");

            migrationBuilder.DropTable(
                name: "UserLearningDirections");

            migrationBuilder.DropIndex(
                name: "IX_AutomatedCheckRuns_CodeExecutionRunId",
                table: "AutomatedCheckRuns");

            migrationBuilder.DropColumn(
                name: "AchievementNotificationsEnabled",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AllowFriendRequests",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailNotificationsEnabled",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailVerifiedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ExperiencePoints",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FriendRequestNotificationsEnabled",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ProfileIsPublic",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ShowEmailToFriends",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ExpectedStdout",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "Language",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "SourceCode",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "TestStdin",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "TimeoutMs",
                table: "ProjectSubmissions");

            migrationBuilder.DropColumn(
                name: "CodeExecutionRunId",
                table: "AutomatedCheckRuns");
        }
    }
}
