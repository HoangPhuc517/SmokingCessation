using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmokingCessation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditTheRelationshipBetweenDailyprogressAndUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses");

            migrationBuilder.CreateIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses");

            migrationBuilder.CreateIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses",
                column: "UserId",
                unique: true);
        }
    }
}
