using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v25 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.AddColumn<Guid>(
                name: "ImageId",
                table: "DoctorInfos",
                type: "uniqueidentifier",
                nullable: true);

			migrationBuilder.CreateIndex(
                name: "IX_DoctorInfos_ImageId",
                table: "DoctorInfos",
                column: "ImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorInfos_StaticFiles_ImageId",
                table: "DoctorInfos",
                column: "ImageId",
                principalTable: "StaticFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorInfos_StaticFiles_ImageId",
                table: "DoctorInfos");

            migrationBuilder.DropIndex(
                name: "IX_DoctorInfos_ImageId",
                table: "DoctorInfos");

			migrationBuilder.DropColumn(
                name: "ImageId",
                table: "DoctorInfos");
		}
    }
}
