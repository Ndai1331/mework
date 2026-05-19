using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v30 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AppConfigs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Conditions",
                table: "AppConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookAPIKey",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookAppName",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookAppSecret",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FacebookEnable",
                table: "AppConfigs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FacebookPixel",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleAPIKey",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleAnalytic",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleAppName",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleClientId",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GoogleClientSecret",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GoogleEnable",
                table: "AppConfigs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "HeaderCode",
                table: "AppConfigs",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Introduction",
                table: "AppConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Latitude",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Longitude",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryColor",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryColor",
                table: "AppConfigs",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeoDescription",
                table: "AppConfigs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeoKeyword",
                table: "AppConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SeoTitle",
                table: "AppConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Terms",
                table: "AppConfigs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "NotificationHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NotificationTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SendDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificationTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    NotificationType = table.Column<int>(type: "int", nullable: false),
                    PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NotificationTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NotificationTemplates_StaticFiles_ImageId",
                        column: x => x.ImageId,
                        principalTable: "StaticFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationTemplates_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_NotificationTemplates_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_CreatedBy",
                table: "NotificationTemplates",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_ImageId",
                table: "NotificationTemplates",
                column: "ImageId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationTemplates_ModifiedBy",
                table: "NotificationTemplates",
                column: "ModifiedBy");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NotificationHistories");

            migrationBuilder.DropTable(
                name: "NotificationTemplates");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Conditions",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookAPIKey",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookAppName",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookAppSecret",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookEnable",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "FacebookPixel",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "GoogleAPIKey",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "GoogleAnalytic",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "GoogleAppName",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "GoogleClientId",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "GoogleClientSecret",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "GoogleEnable",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "HeaderCode",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Introduction",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "PrimaryColor",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "SecondaryColor",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "SeoDescription",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "SeoKeyword",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "SeoTitle",
                table: "AppConfigs");

            migrationBuilder.DropColumn(
                name: "Terms",
                table: "AppConfigs");
        }
    }
}
