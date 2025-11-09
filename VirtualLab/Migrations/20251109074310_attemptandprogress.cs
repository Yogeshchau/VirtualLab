using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VirtualLab.Migrations
{
    /// <inheritdoc />
    public partial class attemptandprogress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StepId",
                table: "Progress",
                newName: "stepid");

            migrationBuilder.RenameColumn(
                name: "Correct",
                table: "Progress",
                newName: "correct");

            migrationBuilder.RenameColumn(
                name: "Answer",
                table: "Progress",
                newName: "answer");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Attempt",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "StartedAt",
                table: "Attempt",
                newName: "startedAt");

            migrationBuilder.RenameColumn(
                name: "Score",
                table: "Attempt",
                newName: "score");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "stepid",
                table: "Progress",
                newName: "StepId");

            migrationBuilder.RenameColumn(
                name: "correct",
                table: "Progress",
                newName: "Correct");

            migrationBuilder.RenameColumn(
                name: "answer",
                table: "Progress",
                newName: "Answer");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "Attempt",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "startedAt",
                table: "Attempt",
                newName: "StartedAt");

            migrationBuilder.RenameColumn(
                name: "score",
                table: "Attempt",
                newName: "Score");
        }
    }
}
