using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MS_WEB.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MSM_COMMON",
                columns: table => new
                {
                    COMMON_DIV = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    COMMON_CD = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    VALUE1 = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    VALUE2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE3 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE4 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE5 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_COMMON", x => new { x.COMMON_DIV, x.COMMON_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_COMMON_CHANGES",
                columns: table => new
                {
                    COMMON_DIV = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    COMMON_CD = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    VALUE1 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE3 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE4 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VALUE5 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_COMMON_CHANGES", x => new { x.COMMON_DIV, x.COMMON_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_CONTAINERS",
                columns: table => new
                {
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: false),
                    CONTAINER_SIZE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    CONTAINER_TYPE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    CONTAINER_HEIGHT_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    TARE_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    MAX_GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    CONTAINER_OWNERSHIP_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    CONTAINER_APPLICABLE_TREATY_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    VANNING_FORM = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_PRODUCTION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    MARUKAN_FLG = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_CONTAINERS", x => x.CONTAINER_NO);
                });

            migrationBuilder.CreateTable(
                name: "MSM_DAMAGE",
                columns: table => new
                {
                    DAMAGE_PARTS_CONTENTS_DIV = table.Column<int>(type: "integer", nullable: false),
                    DAMAGE_PARTS_CONTENTS_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    DAMAGE_PARTS_CONTENTS_NM_ENG = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    DAMAGE_PARTS_CONTENTS_NM_JPN = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_DAMAGE", x => new { x.DAMAGE_PARTS_CONTENTS_DIV, x.DAMAGE_PARTS_CONTENTS_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_DAMAGE_COMBINATION",
                columns: table => new
                {
                    DAMAGE_POINT_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    DAMAGE_PARTS_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    DAMAGE_CONTENTS_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_DAMAGE_COMBINATION", x => new { x.DAMAGE_POINT_CD, x.DAMAGE_PARTS_CD, x.DAMAGE_CONTENTS_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_DETENSION_SETTINGS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    FREETIME_START_POINT_TYPE = table.Column<int>(type: "integer", nullable: true),
                    NUMBER_OF_FREETIME_DAYS = table.Column<int>(type: "integer", nullable: true),
                    IS_COUNTED_INCLUDING_PUBLIC_HOLIDAYS = table.Column<bool>(type: "boolean", nullable: true),
                    IS_COUNTED_INCLUDING_SATURDAYS = table.Column<bool>(type: "boolean", nullable: true),
                    IS_OVERRIDING_SATURDAYS_AS_PUBLIC_HOLIDAYS = table.Column<bool>(type: "boolean", nullable: true),
                    IS_COUNTED_INCLUDING_SUNDAYS = table.Column<bool>(type: "boolean", nullable: true),
                    IS_OVERRIDING_SUNDAYS_AS_PUBLIC_HOLIDAYS = table.Column<bool>(type: "boolean", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_DETENSION_SETTINGS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MSM_EDICOST",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    COST_CODE = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    PRICE = table.Column<int>(type: "integer", nullable: true),
                    DESCRIPTION = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    DOCUMENT_KIND = table.Column<int>(type: "integer", nullable: true),
                    REPORT_KIND = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    WD = table.Column<bool>(type: "boolean", nullable: true),
                    IS_REEFER = table.Column<bool>(type: "boolean", nullable: true),
                    INVENTORY_STATUS = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DELIVERY = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    ORIGINAL = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    YARD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DESTINATION = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_EDICOST", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MSM_FUNCTION_AUTH",
                columns: table => new
                {
                    USER_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    FUNCTION_CD = table.Column<int>(type: "integer", nullable: false),
                    AUTH_CD = table.Column<int>(type: "integer", nullable: false),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_FUNCTION_AUTH", x => new { x.USER_CD, x.FUNCTION_CD, x.AUTH_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_HS_ITEMS",
                columns: table => new
                {
                    HS_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    COMMODITY_NM_ENG = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    COMMODITY_NM_JPN = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_HS_ITEMS", x => x.HS_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_IMDG_UN",
                columns: table => new
                {
                    IMDG_UN_DIV = table.Column<int>(type: "integer", nullable: false),
                    IMDG_UN_CD = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    IMDG_UN_NM = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_IMDG_UN", x => new { x.IMDG_UN_DIV, x.IMDG_UN_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_MENU_AUTH",
                columns: table => new
                {
                    SPECIFY_KIND = table.Column<int>(type: "integer", nullable: false),
                    USE_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    MENU_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_MENU_AUTH", x => new { x.SPECIFY_KIND, x.USE_CD, x.MENU_CD });
                });

            migrationBuilder.CreateTable(
                name: "MSM_NOTIFICATION_SETTINGS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TERMINAL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    NOTIFICATION_TYPE = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    SENDING_ADDRESS = table.Column<string>(type: "text", nullable: false),
                    SENDING_MESSAGE = table.Column<string>(type: "text", nullable: false),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_NOTIFICATION_SETTINGS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MSM_OPERATOR",
                columns: table => new
                {
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    OPERATOR_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    OPERATOR_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    OPERATOR_RN_ENG = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ADDRESS = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_OPERATOR", x => x.OPERATOR_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_PORTS",
                columns: table => new
                {
                    PORT_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    PORT_NM = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    UN_LOCODE = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BACK_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    TEXT_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    PORT_OF_CALL_FLG = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_PORTS", x => x.PORT_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_ROUTES",
                columns: table => new
                {
                    ROUTES_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ROUTES_NM = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    BACK_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    TEXT_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_ROUTES", x => x.ROUTES_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_SHIPPING_LINE_GROUPS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MAIN_SHIPPING_LINE_CODE = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    SUB_SHIPPING_LINE_CODE = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_SHIPPING_LINE_GROUPS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MSM_SHIPPING_LINES",
                columns: table => new
                {
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    SHIPPING_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NACCS_CD = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    BACK_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    TEXT_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    ADMIN_ADDRESS = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    NM_OF_REPRESENTATIVE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PARENT_COMPANY = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DM_FREETIME_RECKONING_DATE_DIV_F = table.Column<int>(type: "integer", nullable: true),
                    DM_FREETIME_NUMBER_OF_DAYS_F = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_HOLIDAY_FLG_F = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_SATURDAY_FLG_F = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_SUNDAY_FLG_F = table.Column<int>(type: "integer", nullable: true),
                    DM_FREETIME_RECKONING_DATE_DIV_R = table.Column<int>(type: "integer", nullable: true),
                    DM_FREETIME_NUMBER_OF_DAYS_R = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_HOLIDAY_FLG_R = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_SATURDAY_FLG_R = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_SUNDAY_FLG_R = table.Column<int>(type: "integer", nullable: true),
                    DM_FREETIME_RECKONING_DATE_DIV_E = table.Column<int>(type: "integer", nullable: true),
                    DM_FREETIME_NUMBER_OF_DAYS_E = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_HOLIDAY_FLG_E = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_SATURDAY_FLG_E = table.Column<int>(type: "integer", nullable: true),
                    DM_NOT_SUNDAY_FLG_E = table.Column<int>(type: "integer", nullable: true),
                    DT_FREETIME_RECKONING_DATE_DIV_F = table.Column<int>(type: "integer", nullable: true),
                    DT_FREETIME_NUMBER_OF_DAYS_F = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_HOLIDAY_FLG_F = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_SATURDAY_FLG_F = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_SUNDAY_FLG_F = table.Column<int>(type: "integer", nullable: true),
                    DT_FREETIME_RECKONING_DATE_DIV_R = table.Column<int>(type: "integer", nullable: true),
                    DT_FREETIME_NUMBER_OF_DAYS_R = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_HOLIDAY_FLG_R = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_SATURDAY_FLG_R = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_SUNDAY_FLG_R = table.Column<int>(type: "integer", nullable: true),
                    DT_FREETIME_RECKONING_DATE_DIV_E = table.Column<int>(type: "integer", nullable: true),
                    DT_FREETIME_NUMBER_OF_DAYS_E = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_HOLIDAY_FLG_E = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_SATURDAY_FLG_E = table.Column<int>(type: "integer", nullable: true),
                    DT_NOT_SUNDAY_FLG_E = table.Column<int>(type: "integer", nullable: true),
                    IS_REQUIRED_OUTPUT_EDI_WITHOUT_SCAC_CODE = table.Column<bool>(type: "boolean", nullable: true),
                    IS_REQUIRED_AUTO_CODECO_SENDING = table.Column<bool>(type: "boolean", nullable: true),
                    AUTO_CODECO_SENDING_INTERVAL = table.Column<TimeSpan>(type: "interval", nullable: true),
                    OUTPUT_CODECO_FORMAT = table.Column<int>(type: "integer", nullable: true),
                    IS_REQUIRED_AUTO_COARRI_SENDING = table.Column<bool>(type: "boolean", nullable: true),
                    AUTO_COARRI_SENDING_INTERVAL = table.Column<TimeSpan>(type: "interval", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_SHIPPING_LINES", x => x.SHIPPING_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_SYSTEM_MENUS",
                columns: table => new
                {
                    SYSTEM_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    SYSTEM_NM = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    ADMIN_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    PASSWORD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    ADMIN_NM = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    VALUE1 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    VALUE2 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    VALUE3 = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_SYSTEM_MENUS", x => x.SYSTEM_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_TERMINALS",
                columns: table => new
                {
                    TERMINAL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    TERMINAL_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    TERMINAL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    TERMINAL_TYPE = table.Column<int>(type: "integer", nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BONDED_AREA_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OWNERSHIP_FLG = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_TERMINALS", x => x.TERMINAL_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_USERS",
                columns: table => new
                {
                    USER_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    PASSWORD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    USER_NM = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    GROUP_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_USERS", x => x.USER_CD);
                });

            migrationBuilder.CreateTable(
                name: "MSM_VESSELS",
                columns: table => new
                {
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    VESSEL_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_RN_ENG = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CALL_SIGN = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    IMO_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    NATIONALITY = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BACK_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    TEXT_COLOR = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    LENGTH = table.Column<int>(type: "integer", nullable: true),
                    BOW_TO_BRIDGE = table.Column<int>(type: "integer", nullable: true),
                    GROSS_TONNAGE = table.Column<int>(type: "integer", nullable: true),
                    PURE_TONNAGE = table.Column<int>(type: "integer", nullable: true),
                    INNER_FLG = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MSM_VESSELS", x => x.VESSEL_CD);
                });

            migrationBuilder.CreateTable(
                name: "MST_BL",
                columns: table => new
                {
                    BL_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BL_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    BL_TYPE = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    RECEIVE_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DELIVERY_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    POR = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POT = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POL = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    FINAL_DESTINATION_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPER_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPER_ADDR = table.Column<string>(type: "character varying(175)", maxLength: 175, nullable: true),
                    CONSIGNEE_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CONSIGNEE_ADDR = table.Column<string>(type: "character varying(175)", maxLength: 175, nullable: true),
                    NOTIFY_PARTY_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NOTIFY_PARTY_ADDR = table.Column<string>(type: "character varying(175)", maxLength: 175, nullable: true),
                    MARKS = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    COMMODITY_NM_ENG = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    COMMODITY_NM_JPN = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DANGER_IMDG1 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG2 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG4 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG5 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_UN1 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN2 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN3 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN4 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN5 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    HS_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    QUANTITY = table.Column<int>(type: "integer", nullable: true),
                    PACKAGE_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CARGO_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    MEASUREMENT = table.Column<int>(type: "integer", nullable: true),
                    SET_TEMPERATURE = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    TEMPERATURE_UNIT = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    DS_SERVICE_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    LD_SERVICE_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    FORWARDER_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    FORWARDER_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FORWARDER_ADDRESS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DS_SERVICE = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    PERMISSION_IN_YARD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    COASTAL_TRANSPORT_FLG = table.Column<int>(type: "integer", nullable: true),
                    SPECIAL_REMARKS_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    REMARKS_ADD = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SPECIAL_DETENSION_FREETIME_DAYS = table.Column<int>(type: "integer", nullable: true),
                    MARK_NO = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    TEMP_DS_REASON_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    TEMP_DS_FROM = table.Column<int>(type: "integer", nullable: true),
                    TEMP_DS_TO = table.Column<int>(type: "integer", nullable: true),
                    TRANSPORT_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    TRANSPORT_FROM = table.Column<DateTime>(type: "timestamp", nullable: true),
                    TRANSPORT_TO = table.Column<DateTime>(type: "timestamp", nullable: true),
                    PLACE_OF_ARRIVAL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PLACE_OF_ARRIVAL_NM = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    RETURN_PLACE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OTHER_LAW_CD_1 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    OTHER_LAW_CD_2 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    OTHER_LAW_CD_3 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    OTHER_LAW_CD_4 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    OTHER_LAW_CD_5 = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    ARTICLE = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_BL", x => x.BL_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_BOOKING",
                columns: table => new
                {
                    BOOKING_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BOOKING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_ADDR = table.Column<string>(type: "character varying(21)", maxLength: 21, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_NM_ENG = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    BOOKING_TYPE = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    RECEIVE_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DELIVERY_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    POR = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POT = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POL = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    FINAL_DESTINATION_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    CONSIGNEE_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CONSIGNEE_ADDR = table.Column<string>(type: "character varying(175)", maxLength: 175, nullable: true),
                    COMMODITY_NM_ENG = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    COMMODITY_NM_JPN = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DANGER_IMDG1 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG2 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG4 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG5 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_UN1 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN2 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN3 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN4 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN5 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    HS_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    QUANTITY = table.Column<int>(type: "integer", nullable: true),
                    PACKAGE_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    GROSS_WEIGHT_UNIT = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CARGO_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    CARGO_WEIGHT_UNIT = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    MEASUREMENT = table.Column<int>(type: "integer", nullable: true),
                    SET_TEMPERATURE = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    TEMPERATURE_UNIT = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    DELIVERY_TERM = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DS_SERVICE_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    LD_SERVICE_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    FORWARDER_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    FORWARDER_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FORWARDER_ADDRESS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    CYO_OR_CYA_FLG = table.Column<int>(type: "integer", nullable: true),
                    ONCE_LAND_FLG = table.Column<int>(type: "integer", nullable: true),
                    COASTAL_TRANSPORT_FLG = table.Column<int>(type: "integer", nullable: true),
                    SPECIAL_REMARKS_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PERMISSION_IN_YARD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    REMARKS_ADD = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RECEIPT_PLACE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_BOOKING", x => x.BOOKING_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_CONTAINER",
                columns: table => new
                {
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    CONTAINER_HEIGHT = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    BL_ID = table.Column<int>(type: "integer", nullable: true),
                    BOOKING_ID = table.Column<int>(type: "integer", nullable: true),
                    FORWARDING_ID = table.Column<int>(type: "integer", nullable: true),
                    INSPECTION_ID = table.Column<int>(type: "integer", nullable: true),
                    CLEARANCE_ID = table.Column<int>(type: "integer", nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    CARGO_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    CLASS = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    IMP_OR_EXP = table.Column<int>(type: "integer", nullable: true),
                    VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    ROUTES_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    DEPARTURE = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    POT = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POL = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PLACARD_NO = table.Column<int>(type: "integer", nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CARRIER_JP = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MOVEMENT = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    TRANSPORTATION_DESTINATION = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    YARD_LOCATION = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    RETURN_PLACE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    RETURN_PREPLACE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FINAL_DESTINATION_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DEST_NM = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    MOVEMENT_PLACE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    LD_CY = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    BERTH_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    MANAGEMENT_FLG = table.Column<int>(type: "integer", nullable: true),
                    PACKAGE_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    PACKAGE_NM = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    OVER_WIDE_LEFT = table.Column<int>(type: "integer", nullable: true),
                    OVER_WIDE_RIGHT = table.Column<int>(type: "integer", nullable: true),
                    OVER_LENGTH_FRONT = table.Column<int>(type: "integer", nullable: true),
                    OVER_LENGTH_AFTER = table.Column<int>(type: "integer", nullable: true),
                    OVER_TOP = table.Column<int>(type: "integer", nullable: true),
                    OVER_SIZE_FLG = table.Column<int>(type: "integer", nullable: true),
                    REF_FLG = table.Column<int>(type: "integer", nullable: true),
                    SET_REEFER_TEMP = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    SET_REEFER_UNIT = table.Column<int>(type: "integer", nullable: true),
                    CURRENT_REEFER_TEMP = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    CURRENT_REEFER_UNIT = table.Column<int>(type: "integer", nullable: true),
                    POWER_PLUG = table.Column<int>(type: "integer", nullable: true),
                    PACKUNIT_ID = table.Column<int>(type: "integer", nullable: true),
                    SP_VAN_FLG = table.Column<int>(type: "integer", nullable: true),
                    AS_DRY_FLG = table.Column<int>(type: "integer", nullable: true),
                    IS_SOC = table.Column<bool>(type: "boolean", nullable: true),
                    IDNOTIFY_NO = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    FTD_FLG = table.Column<int>(type: "integer", nullable: true),
                    FTD_SEAL = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    PTI_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    PLUG_RMK = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    PLUG_TIME = table.Column<DateTime>(type: "timestamp", nullable: true),
                    LCL_FCL = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PTI = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    GATE_REMARK = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    CONTAINER_REMARK = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    CHART_FLG = table.Column<int>(type: "integer", nullable: true),
                    CHART_TAKEOFF = table.Column<int>(type: "integer", nullable: true),
                    VENTILATOR_OPENING_DIV = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    VENT_OPEN_RATE = table.Column<int>(type: "integer", nullable: true),
                    AMOUNT_OF_VENTILATION = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    RANK_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    SPECIAL_REMARKS_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PRECOOL = table.Column<int>(type: "integer", nullable: true),
                    VAN_FLG = table.Column<int>(type: "integer", nullable: true),
                    HS_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    BL_DIVISION = table.Column<int>(type: "integer", nullable: true),
                    DANGER_FLG = table.Column<int>(type: "integer", nullable: true),
                    DANGER_IMDG1 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG2 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG4 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_IMDG5 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DANGER_UN1 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN2 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN3 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN4 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DANGER_UN5 = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    SEAL_MODIFY_FLG = table.Column<int>(type: "integer", nullable: true),
                    SEAL1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL4 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL5 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL6 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL4 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL5 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL6 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL_REASON1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL_REASON2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL_REASON3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL_REASON4 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL_REASON5 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL_REASON6 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    HAND_OVER_SEAL_NO1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    HAND_OVER_SEAL_NO2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    HAND_OVER_SEAL_NO3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    ADMINISTRATOR_CHANGE = table.Column<int>(type: "integer", nullable: true),
                    REEXPORT_PERMISSION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    REEXPORT_PERMISSION_NO = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    REEXPORT_PERMISSION_OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    FACTS_OF_DOMESTIC_TRANSPORT_EXISTS = table.Column<bool>(type: "boolean", nullable: true),
                    INVENTORY_STATUS = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    PICKUP_PLACE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PRE_EMPLACEMENT_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    LIST_NO = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_CONTAINER", x => x.CONTAINER_INFO_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_DAMAGE",
                columns: table => new
                {
                    DAMAGE_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    DAMAGE_CLEAN_DIV = table.Column<int>(type: "integer", nullable: true),
                    DAMAGE_CLEAN_COST_DIV = table.Column<int>(type: "integer", nullable: true),
                    DAMAGE_POINT_DTL_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    DAMAGE_SPLIT_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    DAMAGE_PARTS_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    DAMAGE_CONTENTS_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    DAMAGE_REMARK = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DAMAGE_REPAIR_DIV = table.Column<int>(type: "integer", nullable: true),
                    DAMAGE_REPAIR_COST_DIV = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_DAMAGE", x => x.DAMAGE_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_FORWARDING",
                columns: table => new
                {
                    FORWARDING_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FORWARDING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    FORWARDING_DIV = table.Column<int>(type: "integer", nullable: true),
                    FORWARDING_FROM = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    FORWARDING_TO = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    FORWARDING_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DS_SERVICE_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    LD_SERVICE_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    REMARKS_ADD = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_FORWARDING", x => x.FORWARDING_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_INSPECTION",
                columns: table => new
                {
                    INSPECTION_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IMP_OR_EXP = table.Column<int>(type: "integer", nullable: true),
                    VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    INSPECTION_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    INSPECTION_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    INSPECTION_CONTENTS_DIV = table.Column<int>(type: "integer", nullable: true),
                    WITHOUT_RETURN_FLG = table.Column<int>(type: "integer", nullable: true),
                    INSPECTION_COMPLETION_FLG = table.Column<int>(type: "integer", nullable: true),
                    INSPECTION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    INSPECTION_START_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    INSPECTION_COMPLETION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    INSPECTION_END_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    SAMPLE_PERMIT_NO = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    CONTINUATION_INSPECTION_FLG = table.Column<int>(type: "integer", nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_INSPECTION", x => x.INSPECTION_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_NACCS",
                columns: table => new
                {
                    NACCS_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NACCS_TYPE = table.Column<int>(type: "integer", nullable: true),
                    NACCS_FOLDER = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    NACCS_SEND_FILE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NACCS_RECEIVE_FILE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NACCS_ERROR_CD = table.Column<string>(type: "character varying(75)", maxLength: 75, nullable: true),
                    MESSAGE = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SENDREQUEST_FLAG = table.Column<int>(type: "integer", nullable: true),
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    BL_ID = table.Column<int>(type: "integer", nullable: true),
                    BL_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    BOOKING_ID = table.Column<int>(type: "integer", nullable: true),
                    BOOKING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    WORK_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    PROCESS_TIME = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_NACCS", x => x.NACCS_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_PERMISSION",
                columns: table => new
                {
                    PERMIT_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    BL_ID = table.Column<int>(type: "integer", nullable: true),
                    BL_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    BOOKING_ID = table.Column<int>(type: "integer", nullable: true),
                    BOOKING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    IMP_OR_EXP = table.Column<int>(type: "integer", nullable: true),
                    EP_PERMIT_FLG = table.Column<int>(type: "integer", nullable: true),
                    PERMIT_TARIFF_NM = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    PERMIT_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    PERMIT_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    EXPORT_DECLARATION_NUMBER = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    RE_EXPORT_PERIOD_FROM = table.Column<DateTime>(type: "timestamp", nullable: true),
                    RE_EXPORT_PERIOD_TO = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DELIVERY_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    APPLICATION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    VAN_COUNT = table.Column<int>(type: "integer", nullable: true),
                    VAN_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    VAN_CAPACITY = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    ACL_COUNT = table.Column<int>(type: "integer", nullable: true),
                    ACL_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    ACL_CAPACITY = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    GATE_OUT_WHETHER_FLG = table.Column<int>(type: "integer", nullable: true),
                    DO_PERMIT_FLG = table.Column<int>(type: "integer", nullable: true),
                    DO_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    DO_ID = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    DO_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    ICOLT_DIV = table.Column<int>(type: "integer", nullable: true),
                    ICOLT_PERMIT_FLG = table.Column<int>(type: "integer", nullable: true),
                    ICOLT_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    ICOLT_PERMISSION_NO = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    ICOLT_PERMISSION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    ICOLT_PERIOD_FROM = table.Column<DateTime>(type: "timestamp", nullable: true),
                    ICOLT_PERIOD_TO = table.Column<DateTime>(type: "timestamp", nullable: true),
                    OLT_COMBINED_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    OLT_COMBINED_PERMISSION_NO = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    OLT_COMBINED_PERMISSION_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    INSPECTION_RETURN_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    FREETIME_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    FREETIME_FROM = table.Column<DateTime>(type: "timestamp", nullable: true),
                    FREETIME_TO = table.Column<DateTime>(type: "timestamp", nullable: true),
                    FREETIME_PERIOD = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    INSPECTION_FEE_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    GATE_OUT_FORBID_FLG = table.Column<int>(type: "integer", nullable: true),
                    GATE_OUT_FEE_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    FORCED_OUT_STATE_FLG = table.Column<int>(type: "integer", nullable: true),
                    DOC_VERIFICATION_FLG = table.Column<int>(type: "integer", nullable: true),
                    MANAGEMENT_FLG = table.Column<int>(type: "integer", nullable: true),
                    DS_LIST_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DS_LIST_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    LD_LIST_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    LD_LIST_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    PICK_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    RECEPTION_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_FINISH_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    GATE_OUT_PLAN_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    GATE_OUT_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    EMPLACEMENT_ENTRY_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    GATE_IN_PLAN_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    GATE_IN_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    EMPTY_GATE_IN_FLG = table.Column<int>(type: "integer", nullable: true),
                    DEMURRAGE_FROM = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DEMURRAGE_TO = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DEMURRAGE_RECYCLE_FLG = table.Column<int>(type: "integer", nullable: true),
                    DEMURRAGE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    PICKUP_PLACE_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    TAKEOFFACCEPTANCE_NO = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    FORWARDING_ID = table.Column<int>(type: "integer", nullable: true),
                    FORWARDING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_PERMISSION", x => x.PERMIT_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_PORTSCHEDULE",
                columns: table => new
                {
                    PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    CALL_SIGN = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    IMP_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    OPERATOR_IMP_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    BACK_COLOR_IMP = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    TEXT_COLOR_IMP = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    EXP_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    OPERATOR_EXP_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    BACK_COLOR_EXP = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    TEXT_COLOR_EXP = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PORT_OF_CALL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    ROUTES_CD = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    PRIOR_PORT_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    NEXT_PORT_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    INNER_FLG = table.Column<int>(type: "integer", nullable: true),
                    IS_OFF_DOCK = table.Column<bool>(type: "boolean", nullable: true),
                    MASTER_COOPERATION_PORT_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    YARD_BLOCK_ID = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BERTH_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BIT_NO = table.Column<int>(type: "integer", nullable: true),
                    ETA = table.Column<DateTime>(type: "timestamp", nullable: true),
                    ETB = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_START_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_END_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    ETD = table.Column<DateTime>(type: "timestamp", nullable: true),
                    BERTHING_DIRECTION = table.Column<int>(type: "integer", nullable: true),
                    START_BIT = table.Column<int>(type: "integer", nullable: true),
                    END_BIT = table.Column<int>(type: "integer", nullable: true),
                    GC1 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GC2 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    GC3 = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    CY_CUT_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    CY_OPEN_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_FINISH_DATE = table.Column<DateTime>(type: "timestamp", nullable: true),
                    POD_BRANCH_NO = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POD_BRANCH_NM = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NACCS_PROCESS_FLG = table.Column<int>(type: "integer", nullable: true),
                    FINISHED_FLG = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_PORTSCHEDULE", x => x.PORT_SCHEDULE_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_SHIPPING_CHANGE",
                columns: table => new
                {
                    SHIPPING_CHANGE_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ORG_SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    ORG_SHIPPING_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ORG_ADDRESS = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ORG_NM_OF_REPRESENTATIVE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NEW_SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    NEW_SHIPPING_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NEW_ADDRESS = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    NEW_NM_OF_REPRESENTATIVE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PRINTING_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    PRINTING_USER_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    NOTICE_NO = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FINISHED_FLG = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_SHIPPING_CHANGE", x => x.SHIPPING_CHANGE_ID);
                });

            migrationBuilder.CreateTable(
                name: "MST_SHIPPING_CHANGE_CNTR",
                columns: table => new
                {
                    SHIPPING_CHANGE_ID = table.Column<int>(type: "integer", nullable: false),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: false),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MST_SHIPPING_CHANGE_CNTR_1", x => new { x.SHIPPING_CHANGE_ID, x.CONTAINER_INFO_ID });
                });

            migrationBuilder.CreateTable(
                name: "YOT_EIR",
                columns: table => new
                {
                    EIR_NO = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    SHIPPING_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SHIPPING_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IN_OR_OUT = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    CONTAINER_STATE = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CARRIER_JP = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    MOVEMENT_PLACE_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    GATE_IN_OUT_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_HEIGHT = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_MATERIAL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    SEAL1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    SEAL3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    RESEAL3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    IMO_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    SET_REEFER_TEMP = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    VESSEL_NM_JPN = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    BOOKING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    BL_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    CONSIGNEE_NM = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    POR = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POL = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    POD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    FINAL_DESTINATION_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    TRANSPORTATION_DESTINATION = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RETURN_PREPLACE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    REMARKS_GATE = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    REMARKS_DAMAGE_01 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_02 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_03 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_04 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_05 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_06 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_07 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_08 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_09 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    REMARKS_DAMAGE_10 = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    BERTH_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    YARD_LOCATION = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    USER_NM = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YOT_EIR", x => x.EIR_NO);
                });

            migrationBuilder.CreateTable(
                name: "YOT_PLACARD",
                columns: table => new
                {
                    GATE_DT = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    PLACARD_NO = table.Column<int>(type: "integer", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YOT_PLACARD", x => x.GATE_DT);
                });

            migrationBuilder.CreateTable(
                name: "YOT_WORK_RESULT",
                columns: table => new
                {
                    ORDER_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WORK_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    CONTAINER_HEIGHT = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    WORK_START_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_END_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    REQUESTING_AGENCY_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    OPERATION_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    WORK_PRIORITY = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    LOCATION_FROM = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    LOCATION_TO = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    CHASSIS_ALLOCATE_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    BERTH_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SPECIAL_REMARKS_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PLACARD_NO = table.Column<int>(type: "integer", nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BOOKING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    BL_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    POD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DS_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    LD_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    VEHICLE_ID_FROM = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    VEHICLE_ID_TO = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    SET_REEFER_TEMP = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    POWERSUPPLY_FROM_SW = table.Column<int>(type: "integer", nullable: true),
                    POWERSUPPLY_TO_SW = table.Column<int>(type: "integer", nullable: true),
                    OVERTIME_SW = table.Column<int>(type: "integer", nullable: true),
                    WASH_IN_FLG = table.Column<int>(type: "integer", nullable: true),
                    INSPECTION_ID = table.Column<int>(type: "integer", nullable: true),
                    FF_CONTAINRE_NO = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    REPAIR_FLG = table.Column<int>(type: "integer", nullable: true),
                    WORK_STATE_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    CARGOHANDRING_ISSUE_CLASS = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    WORK_ISSUED_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    EIR_NO = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FORWARDING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    IS_REQUESTING_SENDING_EDIFACT = table.Column<bool>(type: "boolean", nullable: true),
                    SENT_EDIFACT_AT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YOT_WORK_RESULT", x => x.ORDER_ID);
                });

            migrationBuilder.CreateTable(
                name: "YOT_WORK_SCHEDULE",
                columns: table => new
                {
                    WORK_SCHEDULE_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    CONTAINER_HEIGHT = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    GROSS_WEIGHT = table.Column<decimal>(type: "numeric(9,3)", nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    WORK_START_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    WORK_END_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    REQUESTING_AGENCY_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    OPERATION_CD = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    WORK_PRIORITY = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    LOCATION_FROM = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    LOCATION_TO = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: true),
                    CHASSIS_ALLOCATE_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    BERTH_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    OPERATOR_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    SPECIAL_REMARKS_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    PLACARD_NO = table.Column<int>(type: "integer", nullable: true),
                    VESSEL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    BOOKING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    BL_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    POD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    DS_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    LD_VOYAGE_NO = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    VEHICLE_ID_FROM = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    VEHICLE_ID_TO = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    SET_REEFER_TEMP = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    POWERSUPPLY_FROM_SW = table.Column<int>(type: "integer", nullable: true),
                    POWERSUPPLY_TO_SW = table.Column<int>(type: "integer", nullable: true),
                    OVERTIME_SW = table.Column<int>(type: "integer", nullable: true),
                    WASH_IN_FLG = table.Column<int>(type: "integer", nullable: true),
                    INSPECTION_ID = table.Column<int>(type: "integer", nullable: true),
                    FF_CONTAINRE_NO = table.Column<string>(type: "character varying(13)", maxLength: 13, nullable: true),
                    REPAIR_FLG = table.Column<int>(type: "integer", nullable: true),
                    WORK_STATE_CD = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    CARGOHANDRING_ISSUE_CLASS = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    WORK_ISSUED_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    EIR_NO = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FORWARDING_NO = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YOT_WORK_SCHEDULE", x => x.WORK_SCHEDULE_ID);
                });

            migrationBuilder.CreateTable(
                name: "YOT_YARD",
                columns: table => new
                {
                    YARD_ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    YARD_BLOCK_ID = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    YARD_LANE_ID = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    YARD_BAY_ID = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    YARD_ROW_ID = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    YARD_TIER_ID = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    AREA_DIV = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    STACK_STATUS = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_INFO_ID = table.Column<int>(type: "integer", nullable: true),
                    CONTAINER_NO = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    CONTAINER_SIZE = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CONTAINER_TYPE = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    FREIGHTFORM_CD = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DELETE_FLG = table.Column<int>(type: "integer", nullable: true),
                    LAST_UPDATED_BY_CD = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    CREATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    UPDATE_DT = table.Column<DateTime>(type: "timestamp", nullable: true),
                    TERMINAL_CD = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YOT_YARD", x => x.YARD_ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MSM_COMMON");

            migrationBuilder.DropTable(
                name: "MSM_COMMON_CHANGES");

            migrationBuilder.DropTable(
                name: "MSM_CONTAINERS");

            migrationBuilder.DropTable(
                name: "MSM_DAMAGE");

            migrationBuilder.DropTable(
                name: "MSM_DAMAGE_COMBINATION");

            migrationBuilder.DropTable(
                name: "MSM_DETENSION_SETTINGS");

            migrationBuilder.DropTable(
                name: "MSM_EDICOST");

            migrationBuilder.DropTable(
                name: "MSM_FUNCTION_AUTH");

            migrationBuilder.DropTable(
                name: "MSM_HS_ITEMS");

            migrationBuilder.DropTable(
                name: "MSM_IMDG_UN");

            migrationBuilder.DropTable(
                name: "MSM_MENU_AUTH");

            migrationBuilder.DropTable(
                name: "MSM_NOTIFICATION_SETTINGS");

            migrationBuilder.DropTable(
                name: "MSM_OPERATOR");

            migrationBuilder.DropTable(
                name: "MSM_PORTS");

            migrationBuilder.DropTable(
                name: "MSM_ROUTES");

            migrationBuilder.DropTable(
                name: "MSM_SHIPPING_LINE_GROUPS");

            migrationBuilder.DropTable(
                name: "MSM_SHIPPING_LINES");

            migrationBuilder.DropTable(
                name: "MSM_SYSTEM_MENUS");

            migrationBuilder.DropTable(
                name: "MSM_TERMINALS");

            migrationBuilder.DropTable(
                name: "MSM_USERS");

            migrationBuilder.DropTable(
                name: "MSM_VESSELS");

            migrationBuilder.DropTable(
                name: "MST_BL");

            migrationBuilder.DropTable(
                name: "MST_BOOKING");

            migrationBuilder.DropTable(
                name: "MST_CONTAINER");

            migrationBuilder.DropTable(
                name: "MST_DAMAGE");

            migrationBuilder.DropTable(
                name: "MST_FORWARDING");

            migrationBuilder.DropTable(
                name: "MST_INSPECTION");

            migrationBuilder.DropTable(
                name: "MST_NACCS");

            migrationBuilder.DropTable(
                name: "MST_PERMISSION");

            migrationBuilder.DropTable(
                name: "MST_PORTSCHEDULE");

            migrationBuilder.DropTable(
                name: "MST_SHIPPING_CHANGE");

            migrationBuilder.DropTable(
                name: "MST_SHIPPING_CHANGE_CNTR");

            migrationBuilder.DropTable(
                name: "YOT_EIR");

            migrationBuilder.DropTable(
                name: "YOT_PLACARD");

            migrationBuilder.DropTable(
                name: "YOT_WORK_RESULT");

            migrationBuilder.DropTable(
                name: "YOT_WORK_SCHEDULE");

            migrationBuilder.DropTable(
                name: "YOT_YARD");
        }
    }
}
