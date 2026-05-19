using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v38 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotificationHistories_NotificationTemplates_NotificationTemplateId",
                table: "NotificationHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationHistories_Users_UserId",
                table: "NotificationHistories");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "NotificationHistories",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "NotificationTemplateId",
                table: "NotificationHistories",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "NotificationHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PushNotificationType",
                table: "NotificationHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "NotificationHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "NotificationHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationHistories_NotificationTemplates_NotificationTemplateId",
                table: "NotificationHistories",
                column: "NotificationTemplateId",
                principalTable: "NotificationTemplates",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationHistories_Users_UserId",
                table: "NotificationHistories",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotificationHistories_NotificationTemplates_NotificationTemplateId",
                table: "NotificationHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationHistories_Users_UserId",
                table: "NotificationHistories");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "NotificationHistories");

            migrationBuilder.DropColumn(
                name: "PushNotificationType",
                table: "NotificationHistories");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "NotificationHistories");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "NotificationHistories");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "NotificationHistories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "NotificationTemplateId",
                table: "NotificationHistories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationHistories_NotificationTemplates_NotificationTemplateId",
                table: "NotificationHistories",
                column: "NotificationTemplateId",
                principalTable: "NotificationTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationHistories_Users_UserId",
                table: "NotificationHistories",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
