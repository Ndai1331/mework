using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
	public partial class quoc_v26 : Migration
	{
		protected override void Up(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.CreateTable(
				name: "DoctorSpecialties",
				columns: table => new
				{
					Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
					DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
					SpecialtyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
					ODX = table.Column<int>(type: "int", nullable: false),
					IsDeleted = table.Column<bool>(type: "bit", nullable: false),
					IsDefault = table.Column<bool>(type: "bit", nullable: false),
					IsVisibled = table.Column<bool>(type: "bit", nullable: false),
					CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
					ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
					CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
					ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
				},
				constraints: table =>
				{
					table.PrimaryKey("PK_DoctorSpecialties", x => x.Id);
					table.ForeignKey(
						name: "FK_DoctorSpecialties_Specialties_SpecialtyId",
						column: x => x.SpecialtyId,
						principalTable: "Specialties",
						principalColumn: "Id",
						onDelete: ReferentialAction.Restrict);
					table.ForeignKey(
						name: "FK_DoctorSpecialties_Users_CreatedBy",
						column: x => x.CreatedBy,
						principalTable: "Users",
						principalColumn: "Id",
						onDelete: ReferentialAction.Restrict);
					table.ForeignKey(
						name: "FK_DoctorSpecialties_Users_DoctorId",
						column: x => x.DoctorId,
						principalTable: "Users",
						principalColumn: "Id",
						onDelete: ReferentialAction.Cascade);
					table.ForeignKey(
						name: "FK_DoctorSpecialties_Users_ModifiedBy",
						column: x => x.ModifiedBy,
						principalTable: "Users",
						principalColumn: "Id",
						onDelete: ReferentialAction.Restrict);
				});

			migrationBuilder.CreateIndex(
				name: "IX_DoctorSpecialties_CreatedBy",
				table: "DoctorSpecialties",
				column: "CreatedBy");

			migrationBuilder.CreateIndex(
				name: "IX_DoctorSpecialties_DoctorId",
				table: "DoctorSpecialties",
				column: "DoctorId");

			migrationBuilder.CreateIndex(
				name: "IX_DoctorSpecialties_ModifiedBy",
				table: "DoctorSpecialties",
				column: "ModifiedBy");

			migrationBuilder.CreateIndex(
				name: "IX_DoctorSpecialties_SpecialtyId",
				table: "DoctorSpecialties",
				column: "SpecialtyId");
		}

		protected override void Down(MigrationBuilder migrationBuilder)
		{
			migrationBuilder.DropTable(
				name: "DoctorSpecialties");
		}
	}
}
