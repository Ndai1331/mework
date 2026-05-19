using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v32 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodPressures_Users_PatientId",
                table: "BloodPressures");

            migrationBuilder.DropForeignKey(
                name: "FK_BMIs_Users_PatientId",
                table: "BMIs");

            migrationBuilder.DropForeignKey(
                name: "FK_GlycemicIndexs_Users_PatientId",
                table: "GlycemicIndexs");

            migrationBuilder.DropIndex(
                name: "IX_GlycemicIndexs_PatientId",
                table: "GlycemicIndexs");

            migrationBuilder.DropIndex(
                name: "IX_BMIs_PatientId",
                table: "BMIs");

            migrationBuilder.DropIndex(
                name: "IX_BloodPressures_PatientId",
                table: "BloodPressures");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "GlycemicIndexs");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "BMIs");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "BloodPressures");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PatientId",
                table: "GlycemicIndexs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PatientId",
                table: "BMIs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PatientId",
                table: "BloodPressures",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_GlycemicIndexs_PatientId",
                table: "GlycemicIndexs",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_BMIs_PatientId",
                table: "BMIs",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_BloodPressures_PatientId",
                table: "BloodPressures",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_BloodPressures_Users_PatientId",
                table: "BloodPressures",
                column: "PatientId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BMIs_Users_PatientId",
                table: "BMIs",
                column: "PatientId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GlycemicIndexs_Users_PatientId",
                table: "GlycemicIndexs",
                column: "PatientId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
