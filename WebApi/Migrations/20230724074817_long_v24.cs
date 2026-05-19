using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v24 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Countrys_Users_UserId",
                table: "Countrys");

            migrationBuilder.DropForeignKey(
                name: "FK_Districts_Users_UserId",
                table: "Districts");

            migrationBuilder.DropForeignKey(
                name: "FK_Provinces_Users_UserId",
                table: "Provinces");

            migrationBuilder.DropForeignKey(
                name: "FK_Wards_Users_UserId",
                table: "Wards");

            migrationBuilder.DropIndex(
                name: "IX_Wards_UserId",
                table: "Wards");

            migrationBuilder.DropIndex(
                name: "IX_Provinces_UserId",
                table: "Provinces");

            migrationBuilder.DropIndex(
                name: "IX_Districts_UserId",
                table: "Districts");

            migrationBuilder.DropIndex(
                name: "IX_Countrys_UserId",
                table: "Countrys");

			migrationBuilder.DropColumn(
                name: "UserId",
                table: "Wards");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Provinces");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Districts");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Countrys");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "CitizenIDNumber",
                table: "Users",
                type: "numeric(18,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "CountryId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CountryId1",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DependsId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DistrictId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPatient",
                table: "Users",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PatientCode",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ProvinceId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Relationship",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "UserDependId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WardId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WardId1",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Functions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Operation = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppHistories_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BloodPressures",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "ntext", nullable: true),
                    HATTMin = table.Column<int>(type: "int", nullable: false),
                    HATTMax = table.Column<int>(type: "int", nullable: false),
                    HATTrMin = table.Column<int>(type: "int", nullable: false),
                    HATTrMax = table.Column<int>(type: "int", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BloodPressures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BloodPressures_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BloodPressures_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BMIs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "ntext", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    Min = table.Column<int>(type: "int", nullable: false),
                    Max = table.Column<int>(type: "int", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BMIs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BMIs_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BMIs_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GlycemicIndexs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "ntext", nullable: true),
                    BeforeEating = table.Column<bool>(type: "bit", nullable: false),
                    Min = table.Column<int>(type: "int", nullable: false),
                    Max = table.Column<int>(type: "int", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlycemicIndexs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GlycemicIndexs_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GlycemicIndexs_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PostCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ParentCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SeoTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeoKeyword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeoDescription = table.Column<string>(type: "ntext", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsHighLight = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibled = table.Column<bool>(type: "bit", nullable: false),
                    ImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostCategories_StaticFiles_ImageId",
                        column: x => x.ImageId,
                        principalTable: "StaticFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PostCategories_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PostCategories_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebBanners",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BannerUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BannerType = table.Column<int>(type: "int", nullable: false),
                    ButtonText = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    UrlRef = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibled = table.Column<bool>(type: "bit", nullable: false),
                    WebsiteBannerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MobileBannerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebBanners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebBanners_StaticFiles_MobileBannerId",
                        column: x => x.MobileBannerId,
                        principalTable: "StaticFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebBanners_StaticFiles_WebsiteBannerId",
                        column: x => x.WebsiteBannerId,
                        principalTable: "StaticFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebBanners_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebBanners_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebMenus",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    MenuType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    MenuSuffix = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ParentMenuId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SeoTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeoKeyword = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SeoDescription = table.Column<string>(type: "ntext", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibled = table.Column<bool>(type: "bit", nullable: false),
                    ImageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebMenus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebMenus_StaticFiles_ImageId",
                        column: x => x.ImageId,
                        principalTable: "StaticFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebMenus_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebMenus_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Posts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    PostCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SeoTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeoKeyword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeoDescription = table.Column<string>(type: "ntext", nullable: true),
                    SortDescription = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true),
                    Description = table.Column<string>(type: "ntext", nullable: true),
                    Views = table.Column<int>(type: "int", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsHighLight = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibled = table.Column<bool>(type: "bit", nullable: false),
                    PictureId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Posts_PostCategories_PostCategoryId",
                        column: x => x.PostCategoryId,
                        principalTable: "PostCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Posts_StaticFiles_PictureId",
                        column: x => x.PictureId,
                        principalTable: "StaticFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Posts_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Posts_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

			migrationBuilder.CreateIndex(
                name: "IX_Users_CountryId",
                table: "Users",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CountryId1",
                table: "Users",
                column: "CountryId1",
                unique: true,
                filter: "[CountryId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DistrictId",
                table: "Users",
                column: "DistrictId",
                unique: true,
                filter: "[DistrictId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_ProvinceId",
                table: "Users",
                column: "ProvinceId",
                unique: true,
                filter: "[ProvinceId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserDependId",
                table: "Users",
                column: "UserDependId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_WardId",
                table: "Users",
                column: "WardId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_WardId1",
                table: "Users",
                column: "WardId1",
                unique: true,
                filter: "[WardId1] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AppHistories_UserId",
                table: "AppHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BloodPressures_CreatedBy",
                table: "BloodPressures",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BloodPressures_ModifiedBy",
                table: "BloodPressures",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BMIs_CreatedBy",
                table: "BMIs",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BMIs_ModifiedBy",
                table: "BMIs",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GlycemicIndexs_CreatedBy",
                table: "GlycemicIndexs",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GlycemicIndexs_ModifiedBy",
                table: "GlycemicIndexs",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PostCategories_CreatedBy",
                table: "PostCategories",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_PostCategories_ImageId",
                table: "PostCategories",
                column: "ImageId");

            migrationBuilder.CreateIndex(
                name: "IX_PostCategories_ModifiedBy",
                table: "PostCategories",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_CreatedBy",
                table: "Posts",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_ModifiedBy",
                table: "Posts",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_PictureId",
                table: "Posts",
                column: "PictureId");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_PostCategoryId",
                table: "Posts",
                column: "PostCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_WebBanners_CreatedBy",
                table: "WebBanners",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WebBanners_MobileBannerId",
                table: "WebBanners",
                column: "MobileBannerId");

            migrationBuilder.CreateIndex(
                name: "IX_WebBanners_ModifiedBy",
                table: "WebBanners",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WebBanners_WebsiteBannerId",
                table: "WebBanners",
                column: "WebsiteBannerId");

            migrationBuilder.CreateIndex(
                name: "IX_WebMenus_CreatedBy",
                table: "WebMenus",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WebMenus_ImageId",
                table: "WebMenus",
                column: "ImageId");

            migrationBuilder.CreateIndex(
                name: "IX_WebMenus_ModifiedBy",
                table: "WebMenus",
                column: "ModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Countrys_CountryId",
                table: "Users",
                column: "CountryId",
                principalTable: "Countrys",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Countrys_CountryId1",
                table: "Users",
                column: "CountryId1",
                principalTable: "Countrys",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Districts_DistrictId",
                table: "Users",
                column: "DistrictId",
                principalTable: "Districts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Provinces_ProvinceId",
                table: "Users",
                column: "ProvinceId",
                principalTable: "Provinces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_UserDependId",
                table: "Users",
                column: "UserDependId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Wards_WardId",
                table: "Users",
                column: "WardId",
                principalTable: "Wards",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Wards_WardId1",
                table: "Users",
                column: "WardId1",
                principalTable: "Wards",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Countrys_CountryId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Countrys_CountryId1",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Districts_DistrictId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Provinces_ProvinceId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_UserDependId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Wards_WardId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Wards_WardId1",
                table: "Users");

            migrationBuilder.DropTable(
                name: "AppHistories");

            migrationBuilder.DropTable(
                name: "BloodPressures");

            migrationBuilder.DropTable(
                name: "BMIs");

            migrationBuilder.DropTable(
                name: "GlycemicIndexs");

            migrationBuilder.DropTable(
                name: "Posts");

            migrationBuilder.DropTable(
                name: "WebBanners");

            migrationBuilder.DropTable(
                name: "WebMenus");

            migrationBuilder.DropTable(
                name: "PostCategories");

            migrationBuilder.DropIndex(
                name: "IX_Users_CountryId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_CountryId1",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_DistrictId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_ProvinceId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserDependId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_WardId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_WardId1",
                table: "Users");

			migrationBuilder.DropColumn(
                name: "Address",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CitizenIDNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CountryId1",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DependsId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsPatient",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PatientCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ProvinceId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Relationship",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UserDependId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "WardId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "WardId1",
                table: "Users");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Wards",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Provinces",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Districts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "Countrys",
                type: "uniqueidentifier",
                nullable: true);

			migrationBuilder.CreateIndex(
                name: "IX_Wards_UserId",
                table: "Wards",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Provinces_UserId",
                table: "Provinces",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_UserId",
                table: "Districts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Countrys_UserId",
                table: "Countrys",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Countrys_Users_UserId",
                table: "Countrys",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Districts_Users_UserId",
                table: "Districts",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Provinces_Users_UserId",
                table: "Provinces",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Wards_Users_UserId",
                table: "Wards",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
