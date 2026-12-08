using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MS_WEB.Migrations
{
    public partial class AddBlContainers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.CreateTable(
                name: "MstBlMstContainer",
                columns: table => new
                {
                    BlsBlId = table.Column<int>(type: "integer", nullable: false),
                    ContainersContainerInfoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MstBlMstContainer", x => new { x.BlsBlId, x.ContainersContainerInfoId });
                    table.ForeignKey(
                        name: "FK_MstBlMstContainer_MST_BL_BlsBlId",
                        column: x => x.BlsBlId,
                        principalTable: "MST_BL",
                        principalColumn: "BL_ID",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_MstBlMstContainer_MST_CONTAINER_ContainersContainerInfoId",
                        column: x => x.ContainersContainerInfoId,
                        principalTable: "MST_CONTAINER",
                        principalColumn: "CONTAINER_INFO_ID",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstBlMstContainer_ContainersContainerInfoId",
                table: "MstBlMstContainer",
                column: "ContainersContainerInfoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MstBlMstContainer");
        }
    }
}
