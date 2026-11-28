using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeachMeWrong.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCurriculumSourceKeysAndAiLocale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LearningPathId",
                table: "Topics",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LearningPathTopicOrder",
                table: "Topics",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Locale",
                table: "LessonMaterials",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LearningPathId",
                table: "CourseModules",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LearningPathModuleOrder",
                table: "CourseModules",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LatencyMs",
                table: "AiOperationLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Locale",
                table: "AiOperationLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Operation",
                table: "AiOperationLogs",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provider",
                table: "AiOperationLogs",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Topics_LearningPathId_LearningPathTopicOrder",
                table: "Topics",
                columns: new[] { "LearningPathId", "LearningPathTopicOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseModules_LearningPathId_LearningPathModuleOrder",
                table: "CourseModules",
                columns: new[] { "LearningPathId", "LearningPathModuleOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Topics_LearningPathId_LearningPathTopicOrder",
                table: "Topics");

            migrationBuilder.DropIndex(
                name: "IX_CourseModules_LearningPathId_LearningPathModuleOrder",
                table: "CourseModules");

            migrationBuilder.DropColumn(
                name: "LearningPathId",
                table: "Topics");

            migrationBuilder.DropColumn(
                name: "LearningPathTopicOrder",
                table: "Topics");

            migrationBuilder.DropColumn(
                name: "Locale",
                table: "LessonMaterials");

            migrationBuilder.DropColumn(
                name: "LearningPathId",
                table: "CourseModules");

            migrationBuilder.DropColumn(
                name: "LearningPathModuleOrder",
                table: "CourseModules");

            migrationBuilder.DropColumn(
                name: "LatencyMs",
                table: "AiOperationLogs");

            migrationBuilder.DropColumn(
                name: "Locale",
                table: "AiOperationLogs");

            migrationBuilder.DropColumn(
                name: "Operation",
                table: "AiOperationLogs");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "AiOperationLogs");
        }
    }
}
