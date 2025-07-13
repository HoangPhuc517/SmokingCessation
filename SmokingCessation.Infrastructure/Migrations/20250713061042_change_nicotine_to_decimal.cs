using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmokingCessation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class change_nicotine_to_decimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nicotine",
                table: "SmokingProfiles",
                newName: "Nicotine_Old");
            migrationBuilder.AddColumn<decimal>(
                name: "Nicotine",
                table: "SmokingProfiles",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);
            migrationBuilder.Sql(@"
        UPDATE SmokingProfiles
        SET Nicotine = 
            CASE 
                WHEN Nicotine_Old = 'Low' THEN 0.60
                WHEN Nicotine_Old = 'Medium' THEN 1.00
                WHEN Nicotine_Old = 'High' THEN 1.30
                ELSE 0.00
            END
    ");
            migrationBuilder.DropColumn(
                name: "Nicotine_Old",
                table: "SmokingProfiles");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Nicotine_Old",
                table: "SmokingProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
            migrationBuilder.Sql(@"
        UPDATE SmokingProfiles
        SET Nicotine_Old = 
            CASE 
                WHEN Nicotine = 0.60 THEN 'Low'
                WHEN Nicotine = 1.00 THEN 'Medium'
                WHEN Nicotine = 1.30 THEN 'High'
                ELSE NULL
            END
    ");
            migrationBuilder.DropColumn(
                name: "Nicotine",
                table: "SmokingProfiles");
            migrationBuilder.RenameColumn(
                name: "Nicotine_Old",
                table: "SmokingProfiles",
                newName: "Nicotine");
        }

    }
}
