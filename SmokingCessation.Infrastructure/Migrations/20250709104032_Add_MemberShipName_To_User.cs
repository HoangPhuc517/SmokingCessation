using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmokingCessation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_MemberShipName_To_User : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MemberShipName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MemberShipName",
                table: "Users");
        }
    }
}
