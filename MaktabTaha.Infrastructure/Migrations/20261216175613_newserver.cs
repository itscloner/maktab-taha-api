using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class newserver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Area",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AreaName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Area", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bank",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BankName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bank", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CaseStage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseStageDesc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseStage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CaseType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CharityMainRole",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CharityMainRoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharityMainRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CharityReferralSource",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CharityReferralSourceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CharityReferralSource", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DependancyStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DependencyStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DependancyStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DonorType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonorTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DonorType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationLevel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EducationLevelName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationLevel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EducationStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmploymantStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmploymentStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmploymantStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gender",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gender", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoodWorkType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodWorkTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodWorkType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HouseHeadStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HHType = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseHeadStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HousingStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HousingStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HousingStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Job",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Job", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ManagerTasvibStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagerTasvibStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaritalStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaritalStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaritalStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MohagheghIdea",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MohagheghIdea", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Nationality",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationality", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrphanStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrphanStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrphanStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permissions_Permissions_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Permissions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PhysicalStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhysicalStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhysicalStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrivatenessStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrivatenessStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrivatenessStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Province",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProvinceCode = table.Column<int>(type: "int", nullable: false),
                    ProvinceName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Province", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Relation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelationName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Relation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Religon",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReligonName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Religon", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestTypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsContinuous = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsSystemAdmin = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skill",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SkillName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skill", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TasvibStatus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TasvibStatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UnemploymentReason",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnemploymentReasonName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnemploymentReason", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "City",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityCode = table.Column<int>(type: "int", nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProvinceId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_City", x => x.Id);
                    table.ForeignKey(
                        name: "FK_City_Province_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Province",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastEntry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Donor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Firstname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FatherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NickName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NationalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShenasnamehNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BirthProvinceId = table.Column<int>(type: "int", nullable: false),
                    BirthCityId = table.Column<int>(type: "int", nullable: false),
                    NationalityId = table.Column<int>(type: "int", nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: false),
                    ReligonId = table.Column<int>(type: "int", nullable: false),
                    DonorTypeId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    EducationLevelId = table.Column<int>(type: "int", nullable: false),
                    EducationStatusId = table.Column<int>(type: "int", nullable: false),
                    EducationMajor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HomePhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    JobPhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HouseProvinceId = table.Column<int>(type: "int", nullable: false),
                    HouseCityId = table.Column<int>(type: "int", nullable: false),
                    HomeAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    JobAddress = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CharityMainRoleId = table.Column<int>(type: "int", nullable: false),
                    CharityJoinDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReferrerId = table.Column<int>(type: "int", nullable: true),
                    CharityReferralSourceId = table.Column<int>(type: "int", nullable: false),
                    AvailableServices = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Donor_CharityMainRole_CharityMainRoleId",
                        column: x => x.CharityMainRoleId,
                        principalTable: "CharityMainRole",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_CharityReferralSource_CharityReferralSourceId",
                        column: x => x.CharityReferralSourceId,
                        principalTable: "CharityReferralSource",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_City_BirthCityId",
                        column: x => x.BirthCityId,
                        principalTable: "City",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_City_HouseCityId",
                        column: x => x.HouseCityId,
                        principalTable: "City",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_DonorType_DonorTypeId",
                        column: x => x.DonorTypeId,
                        principalTable: "DonorType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Donor_ReferrerId",
                        column: x => x.ReferrerId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_EducationLevel_EducationLevelId",
                        column: x => x.EducationLevelId,
                        principalTable: "EducationLevel",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_EducationStatus_EducationStatusId",
                        column: x => x.EducationStatusId,
                        principalTable: "EducationStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Gender_GenderId",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Job_JobId",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_MaritalStatus_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalTable: "MaritalStatus",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Nationality_NationalityId",
                        column: x => x.NationalityId,
                        principalTable: "Nationality",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Province_BirthProvinceId",
                        column: x => x.BirthProvinceId,
                        principalTable: "Province",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Province_HouseProvinceId",
                        column: x => x.HouseProvinceId,
                        principalTable: "Province",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Donor_Religon_ReligonId",
                        column: x => x.ReligonId,
                        principalTable: "Religon",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Person",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NickName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FatherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MotherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HomeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ShenasnamehNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShenasnamehSeries = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BirthProvinceId = table.Column<int>(type: "int", nullable: false),
                    BirthCityId = table.Column<int>(type: "int", nullable: false),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: false),
                    NationalityId = table.Column<int>(type: "int", nullable: false),
                    ReligonId = table.Column<int>(type: "int", nullable: false),
                    JobId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    Interest = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Wish = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DependancyStatusId = table.Column<int>(type: "int", nullable: false),
                    EducationStatusId = table.Column<int>(type: "int", nullable: false),
                    EducationLevelId = table.Column<int>(type: "int", nullable: false),
                    AverageScore = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    OrphanStatusId = table.Column<int>(type: "int", nullable: false),
                    Income = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncomeDesc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PhysicalStatusId = table.Column<int>(type: "int", nullable: false),
                    SicknessType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmploymentStatusId = table.Column<int>(type: "int", nullable: false),
                    UnemploymentReasonId = table.Column<int>(type: "int", nullable: false),
                    SadatStatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Person", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Person_CaseType_SadatStatusId",
                        column: x => x.SadatStatusId,
                        principalTable: "CaseType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Person_City_BirthCityId",
                        column: x => x.BirthCityId,
                        principalTable: "City",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Person_DependancyStatus_DependancyStatusId",
                        column: x => x.DependancyStatusId,
                        principalTable: "DependancyStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_EducationLevel_EducationLevelId",
                        column: x => x.EducationLevelId,
                        principalTable: "EducationLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_EducationStatus_EducationStatusId",
                        column: x => x.EducationStatusId,
                        principalTable: "EducationStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_EmploymantStatus_EmploymentStatusId",
                        column: x => x.EmploymentStatusId,
                        principalTable: "EmploymantStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_Gender_GenderId",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_Job_JobId",
                        column: x => x.JobId,
                        principalTable: "Job",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_MaritalStatus_MaritalStatusId",
                        column: x => x.MaritalStatusId,
                        principalTable: "MaritalStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_Nationality_NationalityId",
                        column: x => x.NationalityId,
                        principalTable: "Nationality",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_OrphanStatus_OrphanStatusId",
                        column: x => x.OrphanStatusId,
                        principalTable: "OrphanStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_PhysicalStatus_PhysicalStatusId",
                        column: x => x.PhysicalStatusId,
                        principalTable: "PhysicalStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_Province_BirthProvinceId",
                        column: x => x.BirthProvinceId,
                        principalTable: "Province",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_Religon_ReligonId",
                        column: x => x.ReligonId,
                        principalTable: "Religon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_Skill_SkillId",
                        column: x => x.SkillId,
                        principalTable: "Skill",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_UnemploymentReason_UnemploymentReasonId",
                        column: x => x.UnemploymentReasonId,
                        principalTable: "UnemploymentReason",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Request",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequestDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    ClientFirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClientLastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NationalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    HouseHeadStatusId = table.Column<int>(type: "int", nullable: false),
                    GenderId = table.Column<int>(type: "int", nullable: false),
                    RefererId = table.Column<int>(type: "int", nullable: false),
                    NationaltyId = table.Column<int>(type: "int", nullable: false),
                    ProvinceId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HomeNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    ReligonId = table.Column<int>(type: "int", nullable: false),
                    RequestStatusId = table.Column<int>(type: "int", nullable: false),
                    StatusReason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ApproveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OfficerDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Attachment = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Request", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Request_Area_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_City_CityId",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_Donor_RefererId",
                        column: x => x.RefererId,
                        principalTable: "Donor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_Gender_GenderId",
                        column: x => x.GenderId,
                        principalTable: "Gender",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Request_HouseHeadStatus_HouseHeadStatusId",
                        column: x => x.HouseHeadStatusId,
                        principalTable: "HouseHeadStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_Nationality_NationaltyId",
                        column: x => x.NationaltyId,
                        principalTable: "Nationality",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_Province_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Province",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_Religon_ReligonId",
                        column: x => x.ReligonId,
                        principalTable: "Religon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_RequestStatus_RequestStatusId",
                        column: x => x.RequestStatusId,
                        principalTable: "RequestStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Request_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseBNF",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    CaseTypeId = table.Column<int>(type: "int", nullable: false),
                    PrivatenessStatusId = table.Column<int>(type: "int", nullable: false),
                    HouseHeadStatusId = table.Column<int>(type: "int", nullable: false),
                    ReferrerId = table.Column<int>(type: "int", nullable: false),
                    ProvinceId = table.Column<int>(type: "int", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    AddressDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreaId = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HomeNumber = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AccountName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: false),
                    BankBranchName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BankBranchCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IBAN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CaseStageId = table.Column<int>(type: "int", nullable: false),
                    ActiveStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseBNF", x => x.Id);
                    table.UniqueConstraint("AK_CaseBNF_CaseNumber", x => x.CaseNumber);
                    table.ForeignKey(
                        name: "FK_CaseBNF_Area_AreaId",
                        column: x => x.AreaId,
                        principalTable: "Area",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_Bank_BankId",
                        column: x => x.BankId,
                        principalTable: "Bank",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_CaseStage_CaseStageId",
                        column: x => x.CaseStageId,
                        principalTable: "CaseStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_CaseType_CaseTypeId",
                        column: x => x.CaseTypeId,
                        principalTable: "CaseType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_City_CityId",
                        column: x => x.CityId,
                        principalTable: "City",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_Donor_ReferrerId",
                        column: x => x.ReferrerId,
                        principalTable: "Donor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_HouseHeadStatus_HouseHeadStatusId",
                        column: x => x.HouseHeadStatusId,
                        principalTable: "HouseHeadStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_PrivatenessStatus_PrivatenessStatusId",
                        column: x => x.PrivatenessStatusId,
                        principalTable: "PrivatenessStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_Province_ProvinceId",
                        column: x => x.ProvinceId,
                        principalTable: "Province",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseBNF_Request_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Request",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CasePerson",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    RelationId = table.Column<int>(type: "int", nullable: false),
                    IsDependent = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CasePerson", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CasePerson_CaseBNF_CaseId",
                        column: x => x.CaseId,
                        principalTable: "CaseBNF",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CasePerson_Person_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Person",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CasePerson_Relation_RelationId",
                        column: x => x.RelationId,
                        principalTable: "Relation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Moshavereh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MoshaverehDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    ClientRequestDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MoshaverId = table.Column<int>(type: "int", nullable: false),
                    MoshaverIdea = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MoshaverExplaination = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Moshavereh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Moshavereh_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Moshavereh_Donor_MoshaverId",
                        column: x => x.MoshaverId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OnvaniPage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    HelpMoney = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreateDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    MoshaverIdea = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeadOfWorkingGroupId = table.Column<int>(type: "int", nullable: false),
                    MoshaverId = table.Column<int>(type: "int", nullable: false),
                    TasvibStatusId = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    TasvibReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ApproveDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerTasvibStatusId = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OnvaniPage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OnvaniPage_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OnvaniPage_Donor_HeadOfWorkingGroupId",
                        column: x => x.HeadOfWorkingGroupId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OnvaniPage_Donor_MoshaverId",
                        column: x => x.MoshaverId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OnvaniPage_ManagerTasvibStatus_ManagerTasvibStatusId",
                        column: x => x.ManagerTasvibStatusId,
                        principalTable: "ManagerTasvibStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OnvaniPage_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OnvaniPage_TasvibStatus_TasvibStatusId",
                        column: x => x.TasvibStatusId,
                        principalTable: "TasvibStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tahghigh",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TahghighDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MoshaverehId = table.Column<int>(type: "int", nullable: false),
                    ClientDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FirstMohagheghId = table.Column<int>(type: "int", nullable: false),
                    SecondMohagheghId = table.Column<int>(type: "int", nullable: false),
                    MohagheghIdeaId = table.Column<int>(type: "int", nullable: false),
                    MohagheghDescription = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tahghigh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tahghigh_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tahghigh_Donor_FirstMohagheghId",
                        column: x => x.FirstMohagheghId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tahghigh_Donor_SecondMohagheghId",
                        column: x => x.SecondMohagheghId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tahghigh_MohagheghIdea_MohagheghIdeaId",
                        column: x => x.MohagheghIdeaId,
                        principalTable: "MohagheghIdea",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tahghigh_Moshavereh_MoshaverehId",
                        column: x => x.MoshaverehId,
                        principalTable: "Moshavereh",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CaseDonorHelpsOnvani",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OnvaniPageId = table.Column<int>(type: "int", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    MoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonorId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ToDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseDonorHelpsOnvani", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_Donor_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_OnvaniPage_OnvaniPageId",
                        column: x => x.OnvaniPageId,
                        principalTable: "OnvaniPage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tasvib",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasvibDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TahghighId = table.Column<int>(type: "int", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    ClientRequestDescription = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MosavebId = table.Column<int>(type: "int", nullable: false),
                    TasvibStatusId = table.Column<int>(type: "int", nullable: false),
                    TasvibReason = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ManagerTasvibStatusId = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasvib", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasvib_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tasvib_Donor_MosavebId",
                        column: x => x.MosavebId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tasvib_ManagerTasvibStatus_ManagerTasvibStatusId",
                        column: x => x.ManagerTasvibStatusId,
                        principalTable: "ManagerTasvibStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tasvib_Tahghigh_TahghighId",
                        column: x => x.TahghighId,
                        principalTable: "Tahghigh",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Tasvib_TasvibStatus_TasvibStatusId",
                        column: x => x.TasvibStatusId,
                        principalTable: "TasvibStatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseDonorHelpsTasvib",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasvibId = table.Column<int>(type: "int", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    MoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonorId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ToDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseDonorHelpsTasvib", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_Donor_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LifePension",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasvibDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TasvibId = table.Column<int>(type: "int", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MonthlyMoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinishDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LivePensionStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotActiveReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LifePension", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LifePension_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LifePension_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attachment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttachmentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Attach = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: true),
                    CaseId = table.Column<int>(type: "int", nullable: true),
                    MoshaverehId = table.Column<int>(type: "int", nullable: true),
                    TahghighId = table.Column<int>(type: "int", nullable: true),
                    DonorId = table.Column<int>(type: "int", nullable: true),
                    TasvibId = table.Column<int>(type: "int", nullable: true),
                    OnvaniPageId = table.Column<int>(type: "int", nullable: false),
                    CaseId1 = table.Column<int>(type: "int", nullable: true),
                    PersonId1 = table.Column<int>(type: "int", nullable: true),
                    TahghighId1 = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attachment_CaseBNF_CaseId",
                        column: x => x.CaseId,
                        principalTable: "CaseBNF",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_CaseBNF_CaseId1",
                        column: x => x.CaseId1,
                        principalTable: "CaseBNF",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_CaseDonorHelpsTasvib_OnvaniPageId",
                        column: x => x.OnvaniPageId,
                        principalTable: "CaseDonorHelpsTasvib",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Donor_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Moshavereh_MoshaverehId",
                        column: x => x.MoshaverehId,
                        principalTable: "Moshavereh",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Person_PersonId",
                        column: x => x.PersonId,
                        principalTable: "Person",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Person_PersonId1",
                        column: x => x.PersonId1,
                        principalTable: "Person",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Tahghigh_TahghighId",
                        column: x => x.TahghighId,
                        principalTable: "Tahghigh",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Tahghigh_TahghighId1",
                        column: x => x.TahghighId1,
                        principalTable: "Tahghigh",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attachment_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LifePensionPay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LifePensionId = table.Column<int>(type: "int", nullable: false),
                    PayDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MonthlyMoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Stage = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LifePensionPay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LifePensionPay_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LifePensionPay_LifePension_LifePensionId",
                        column: x => x.LifePensionId,
                        principalTable: "LifePension",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "ManagerTasvibStatus",
                columns: new[] { "Id", "Title" },
                values: new object[,]
                {
                    { 1, "منتظر تایید" },
                    { 2, "تایید" }
                });

            migrationBuilder.InsertData(
                table: "MohagheghIdea",
                columns: new[] { "Id", "Title" },
                values: new object[,]
                {
                    { 1, "عدم تایید" },
                    { 2, "تایید" }
                });

            migrationBuilder.InsertData(
                table: "TasvibStatus",
                columns: new[] { "Id", "Title" },
                values: new object[,]
                {
                    { 1, "عدم تصویب" },
                    { 2, "تصویب" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_CaseId",
                table: "Attachment",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_CaseId1",
                table: "Attachment",
                column: "CaseId1");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_DonorId",
                table: "Attachment",
                column: "DonorId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_MoshaverehId",
                table: "Attachment",
                column: "MoshaverehId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_OnvaniPageId",
                table: "Attachment",
                column: "OnvaniPageId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_PersonId",
                table: "Attachment",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_PersonId1",
                table: "Attachment",
                column: "PersonId1");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_TahghighId",
                table: "Attachment",
                column: "TahghighId");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_TahghighId1",
                table: "Attachment",
                column: "TahghighId1");

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_TasvibId",
                table: "Attachment",
                column: "TasvibId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_AreaId",
                table: "CaseBNF",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_BankId",
                table: "CaseBNF",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_CaseStageId",
                table: "CaseBNF",
                column: "CaseStageId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_CaseTypeId",
                table: "CaseBNF",
                column: "CaseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_CityId",
                table: "CaseBNF",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_HouseHeadStatusId",
                table: "CaseBNF",
                column: "HouseHeadStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_PrivatenessStatusId",
                table: "CaseBNF",
                column: "PrivatenessStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_ProvinceId",
                table: "CaseBNF",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_ReferrerId",
                table: "CaseBNF",
                column: "ReferrerId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseBNF_RequestId",
                table: "CaseBNF",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_CaseNumber",
                table: "CaseDonorHelpsOnvani",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_DonorId",
                table: "CaseDonorHelpsOnvani",
                column: "DonorId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_OnvaniPageId",
                table: "CaseDonorHelpsOnvani",
                column: "OnvaniPageId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_RequestTypeId",
                table: "CaseDonorHelpsOnvani",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_CaseNumber",
                table: "CaseDonorHelpsTasvib",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_DonorId",
                table: "CaseDonorHelpsTasvib",
                column: "DonorId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_RequestTypeId",
                table: "CaseDonorHelpsTasvib",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_TasvibId",
                table: "CaseDonorHelpsTasvib",
                column: "TasvibId");

            migrationBuilder.CreateIndex(
                name: "IX_CasePerson_CaseId",
                table: "CasePerson",
                column: "CaseId");

            migrationBuilder.CreateIndex(
                name: "IX_CasePerson_PersonId",
                table: "CasePerson",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_CasePerson_RelationId",
                table: "CasePerson",
                column: "RelationId");

            migrationBuilder.CreateIndex(
                name: "IX_City_CityCode",
                table: "City",
                column: "CityCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_City_ProvinceId",
                table: "City",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_BirthCityId",
                table: "Donor",
                column: "BirthCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_BirthProvinceId",
                table: "Donor",
                column: "BirthProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_CharityMainRoleId",
                table: "Donor",
                column: "CharityMainRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_CharityReferralSourceId",
                table: "Donor",
                column: "CharityReferralSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_DonorTypeId",
                table: "Donor",
                column: "DonorTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_EducationLevelId",
                table: "Donor",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_EducationStatusId",
                table: "Donor",
                column: "EducationStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_GenderId",
                table: "Donor",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_HouseCityId",
                table: "Donor",
                column: "HouseCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_HouseProvinceId",
                table: "Donor",
                column: "HouseProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_JobId",
                table: "Donor",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_MaritalStatusId",
                table: "Donor",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_NationalityId",
                table: "Donor",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_ReferrerId",
                table: "Donor",
                column: "ReferrerId");

            migrationBuilder.CreateIndex(
                name: "IX_Donor_ReligonId",
                table: "Donor",
                column: "ReligonId");

            migrationBuilder.CreateIndex(
                name: "IX_LifePension_CaseNumber",
                table: "LifePension",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_LifePension_TasvibId",
                table: "LifePension",
                column: "TasvibId");

            migrationBuilder.CreateIndex(
                name: "IX_LifePensionPay_CaseNumber",
                table: "LifePensionPay",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_LifePensionPay_LifePensionId",
                table: "LifePensionPay",
                column: "LifePensionId");

            migrationBuilder.CreateIndex(
                name: "IX_Moshavereh_CaseNumber",
                table: "Moshavereh",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Moshavereh_MoshaverId",
                table: "Moshavereh",
                column: "MoshaverId");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_CaseNumber",
                table: "OnvaniPage",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_HeadOfWorkingGroupId",
                table: "OnvaniPage",
                column: "HeadOfWorkingGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_ManagerTasvibStatusId",
                table: "OnvaniPage",
                column: "ManagerTasvibStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_MoshaverId",
                table: "OnvaniPage",
                column: "MoshaverId");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_RequestTypeId",
                table: "OnvaniPage",
                column: "RequestTypeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_TasvibStatusId",
                table: "OnvaniPage",
                column: "TasvibStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Key",
                table: "Permissions",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_ParentId",
                table: "Permissions",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_BirthCityId",
                table: "Person",
                column: "BirthCityId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_BirthProvinceId",
                table: "Person",
                column: "BirthProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_DependancyStatusId",
                table: "Person",
                column: "DependancyStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_EducationLevelId",
                table: "Person",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_EducationStatusId",
                table: "Person",
                column: "EducationStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_EmploymentStatusId",
                table: "Person",
                column: "EmploymentStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_GenderId",
                table: "Person",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_JobId",
                table: "Person",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_MaritalStatusId",
                table: "Person",
                column: "MaritalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_NationalityId",
                table: "Person",
                column: "NationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_OrphanStatusId",
                table: "Person",
                column: "OrphanStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_PhysicalStatusId",
                table: "Person",
                column: "PhysicalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_ReligonId",
                table: "Person",
                column: "ReligonId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_SadatStatusId",
                table: "Person",
                column: "SadatStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_SkillId",
                table: "Person",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_UnemploymentReasonId",
                table: "Person",
                column: "UnemploymentReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Province_ProvinceCode",
                table: "Province",
                column: "ProvinceCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Request_AreaId",
                table: "Request",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_CityId",
                table: "Request",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_GenderId",
                table: "Request",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_HouseHeadStatusId",
                table: "Request",
                column: "HouseHeadStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_NationaltyId",
                table: "Request",
                column: "NationaltyId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_ProvinceId",
                table: "Request",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_RefererId",
                table: "Request",
                column: "RefererId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_ReligonId",
                table: "Request",
                column: "ReligonId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_RequestStatusId",
                table: "Request",
                column: "RequestStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Request_RequestTypeId",
                table: "Request",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tahghigh_CaseNumber",
                table: "Tahghigh",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Tahghigh_FirstMohagheghId",
                table: "Tahghigh",
                column: "FirstMohagheghId");

            migrationBuilder.CreateIndex(
                name: "IX_Tahghigh_MohagheghIdeaId",
                table: "Tahghigh",
                column: "MohagheghIdeaId");

            migrationBuilder.CreateIndex(
                name: "IX_Tahghigh_MoshaverehId",
                table: "Tahghigh",
                column: "MoshaverehId");

            migrationBuilder.CreateIndex(
                name: "IX_Tahghigh_SecondMohagheghId",
                table: "Tahghigh",
                column: "SecondMohagheghId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasvib_CaseNumber",
                table: "Tasvib",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Tasvib_ManagerTasvibStatusId",
                table: "Tasvib",
                column: "ManagerTasvibStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasvib_MosavebId",
                table: "Tasvib",
                column: "MosavebId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasvib_TahghighId",
                table: "Tasvib",
                column: "TahghighId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasvib_TasvibStatusId",
                table: "Tasvib",
                column: "TasvibStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Mobile",
                table: "Users",
                column: "Mobile",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attachment");

            migrationBuilder.DropTable(
                name: "CaseDonorHelpsOnvani");

            migrationBuilder.DropTable(
                name: "CasePerson");

            migrationBuilder.DropTable(
                name: "GoodWorkType");

            migrationBuilder.DropTable(
                name: "HousingStatus");

            migrationBuilder.DropTable(
                name: "LifePensionPay");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "CaseDonorHelpsTasvib");

            migrationBuilder.DropTable(
                name: "OnvaniPage");

            migrationBuilder.DropTable(
                name: "Person");

            migrationBuilder.DropTable(
                name: "Relation");

            migrationBuilder.DropTable(
                name: "LifePension");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "DependancyStatus");

            migrationBuilder.DropTable(
                name: "EmploymantStatus");

            migrationBuilder.DropTable(
                name: "OrphanStatus");

            migrationBuilder.DropTable(
                name: "PhysicalStatus");

            migrationBuilder.DropTable(
                name: "Skill");

            migrationBuilder.DropTable(
                name: "UnemploymentReason");

            migrationBuilder.DropTable(
                name: "Tasvib");

            migrationBuilder.DropTable(
                name: "ManagerTasvibStatus");

            migrationBuilder.DropTable(
                name: "Tahghigh");

            migrationBuilder.DropTable(
                name: "TasvibStatus");

            migrationBuilder.DropTable(
                name: "MohagheghIdea");

            migrationBuilder.DropTable(
                name: "Moshavereh");

            migrationBuilder.DropTable(
                name: "CaseBNF");

            migrationBuilder.DropTable(
                name: "Bank");

            migrationBuilder.DropTable(
                name: "CaseStage");

            migrationBuilder.DropTable(
                name: "CaseType");

            migrationBuilder.DropTable(
                name: "PrivatenessStatus");

            migrationBuilder.DropTable(
                name: "Request");

            migrationBuilder.DropTable(
                name: "Area");

            migrationBuilder.DropTable(
                name: "Donor");

            migrationBuilder.DropTable(
                name: "HouseHeadStatus");

            migrationBuilder.DropTable(
                name: "RequestStatus");

            migrationBuilder.DropTable(
                name: "RequestType");

            migrationBuilder.DropTable(
                name: "CharityMainRole");

            migrationBuilder.DropTable(
                name: "CharityReferralSource");

            migrationBuilder.DropTable(
                name: "City");

            migrationBuilder.DropTable(
                name: "DonorType");

            migrationBuilder.DropTable(
                name: "EducationLevel");

            migrationBuilder.DropTable(
                name: "EducationStatus");

            migrationBuilder.DropTable(
                name: "Gender");

            migrationBuilder.DropTable(
                name: "Job");

            migrationBuilder.DropTable(
                name: "MaritalStatus");

            migrationBuilder.DropTable(
                name: "Nationality");

            migrationBuilder.DropTable(
                name: "Religon");

            migrationBuilder.DropTable(
                name: "Province");
        }
    }
}
