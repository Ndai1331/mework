using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v38 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodTypes_Users_UserId",
                table: "BloodTypes");

            migrationBuilder.DropIndex(
                name: "IX_BloodTypes_UserId",
                table: "BloodTypes");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BloodTypes");

            migrationBuilder.AlterColumn<string>(
                name: "CitizenIDNumber",
                table: "Users",
                type: "varchar(50)",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,0)");

            migrationBuilder.AddColumn<Guid>(
                name: "BloodTypeId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_BloodTypeId",
                table: "Users",
                column: "BloodTypeId",
                unique: true,
                filter: "[BloodTypeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationHistories_NotificationTemplateId",
                table: "NotificationHistories",
                column: "NotificationTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationHistories_UserId",
                table: "NotificationHistories",
                column: "UserId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Users_BloodTypes_BloodTypeId",
                table: "Users",
                column: "BloodTypeId",
                principalTable: "BloodTypes",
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

            migrationBuilder.DropForeignKey(
                name: "FK_Users_BloodTypes_BloodTypeId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_BloodTypeId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_NotificationHistories_NotificationTemplateId",
                table: "NotificationHistories");

            migrationBuilder.DropIndex(
                name: "IX_NotificationHistories_UserId",
                table: "NotificationHistories");

            migrationBuilder.DropColumn(
                name: "BloodTypeId",
                table: "Users");

            migrationBuilder.AlterColumn<decimal>(
                name: "CitizenIDNumber",
                table: "Users",
                type: "numeric(18,0)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "BloodTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BloodTypes_UserId",
                table: "BloodTypes",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_BloodTypes_Users_UserId",
                table: "BloodTypes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
