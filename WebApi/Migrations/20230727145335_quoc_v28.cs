using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v28 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "MedicalHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DiseaseName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Treatments = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Users_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_CreatedBy",
                table: "MedicalHistories",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_ModifiedBy",
                table: "MedicalHistories",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_PatientId",
                table: "MedicalHistories",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_UserId",
                table: "MedicalHistories",
                column: "UserId");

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


            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Code", "Name", "NormalizedName", "ConcurrencyStamp" },
                values: new object[,] { { new Guid("86B84DDA-F6A4-47E1-28B9-08DB8EBA999F"), "PATIENT", "PATIENT", "PATIENT", "f8700b67-8019-41da-8c1a-dc4855308914" } });
		}

        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropTable(
                name: "MedicalHistories");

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
    }
}
