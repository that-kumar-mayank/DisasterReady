using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DisasterReady.Migrations
{
    /// <inheritdoc />
    public partial class AddLearningHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AttemptKey",
                table: "QuizAttempts",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryBreakdownJson",
                table: "QuizAttempts",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ScenarioAttempts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TotalStages = table.Column<int>(type: "INTEGER", nullable: false),
                    CorrectDecisions = table.Column<int>(type: "INTEGER", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false),
                    Accuracy = table.Column<int>(type: "INTEGER", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AttemptKey = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScenarioAttempts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_AttemptKey",
                table: "QuizAttempts",
                column: "AttemptKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScenarioAttempts_AttemptKey",
                table: "ScenarioAttempts",
                column: "AttemptKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScenarioAttempts_UserId",
                table: "ScenarioAttempts",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ScenarioAttempts");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_AttemptKey",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "AttemptKey",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "CategoryBreakdownJson",
                table: "QuizAttempts");
        }
    }
}
