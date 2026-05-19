using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v34 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotificationTemplates_Posts_PostId",
                table: "NotificationTemplates");

            migrationBuilder.DropIndex(
                name: "IX_NotificationTemplates_PostId",
                table: "NotificationTemplates");

            migrationBuilder.AddColumn<string>(
                name: "UrlRef",
                table: "NotificationTemplates",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlRef",
                table: "NotificationTemplates");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_PostId",
                table: "NotificationTemplates",
                column: "PostId");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationTemplates_Posts_PostId",
                table: "NotificationTemplates",
                column: "PostId",
                principalTable: "Posts",
                principalColumn: "Id");
        }
    }
}
