using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v44 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SentSign",
                table: "DocumentFiles",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WaittingSign",
                table: "DocumentFiles",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SentSign",
                table: "DocumentFiles");

            migrationBuilder.DropColumn(
                name: "WaittingSign",
                table: "DocumentFiles");
        }
    }
}
