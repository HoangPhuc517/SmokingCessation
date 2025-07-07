using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmokingCessation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAchievementFeedbackDailyProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_Users_CoachId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_Feedbacks_CoachId",
                table: "Feedbacks");

            migrationBuilder.DropIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses");

            migrationBuilder.DropColumn(
                name: "CoachId",
                table: "Feedbacks");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Achievements",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Achievements");

            migrationBuilder.AddColumn<Guid>(
                name: "CoachId",
                table: "Feedbacks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Feedbacks_CoachId",
                table: "Feedbacks",
                column: "CoachId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyProgresses_UserId",
                table: "DailyProgresses",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_Users_CoachId",
                table: "Feedbacks",
                column: "CoachId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
