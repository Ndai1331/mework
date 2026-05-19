using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class v3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartDay",
                table: "Projects",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "EndDay",
                table: "Projects",
                newName: "EndDate");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "Projects",
                newName: "StartDay");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "Projects",
                newName: "EndDay");
        }
    }
}
