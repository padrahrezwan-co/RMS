using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RMS.Migrations
{
    /// <inheritdoc />
    public partial class j10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblBarAvordHamlRizMetre_tblRizMetreUsers_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropTable(
                name: "tblBaravordWorkflow",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_tblBarAvordHamlRizMetre_BarAvordHamlId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropIndex(
                name: "IX_tblBarAvordHamlRizMetre_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.AddColumn<Guid>(
                name: "SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "UX_tblBarAvordProjectionWorkFlow_Active_BarAvordUserId",
                schema: "dbo",
                table: "tblBarAvordProjectionWorkFlow",
                column: "BarAvordUserId",
                unique: true,
                filter: "[IsComplete] = 0 AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tblBarAvordHamlRizMetre_BarAvordHamlId_SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                columns: new[] { "BarAvordHamlId", "SourceRizMetreId" },
                unique: true,
                filter: "[SourceRizMetreId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_tblBarAvordHamlRizMetre_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "RizMetreId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tblBarAvordHamlRizMetre_SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "SourceRizMetreId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblBarAvordHamlRizMetre_tblRizMetreUsers_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "RizMetreId",
                principalSchema: "dbo",
                principalTable: "tblRizMetreUsers",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblBarAvordHamlRizMetre_tblRizMetreUsers_SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "SourceRizMetreId",
                principalSchema: "dbo",
                principalTable: "tblRizMetreUsers",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblBarAvordHamlRizMetre_tblRizMetreUsers_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropForeignKey(
                name: "FK_tblBarAvordHamlRizMetre_tblRizMetreUsers_SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropIndex(
                name: "UX_tblBarAvordProjectionWorkFlow_Active_BarAvordUserId",
                schema: "dbo",
                table: "tblBarAvordProjectionWorkFlow");

            migrationBuilder.DropIndex(
                name: "IX_tblBarAvordHamlRizMetre_BarAvordHamlId_SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropIndex(
                name: "IX_tblBarAvordHamlRizMetre_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropIndex(
                name: "IX_tblBarAvordHamlRizMetre_SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.DropColumn(
                name: "SourceRizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre");

            migrationBuilder.CreateTable(
                name: "tblBaravordWorkflow",
                schema: "dbo",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BaravordUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkflowId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InsertDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    RemoveDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserInserter = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserRemover = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblBaravordWorkflow", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tblBaravordWorkflow_tblBaravordUser_BaravordUserId",
                        column: x => x.BaravordUserId,
                        principalSchema: "dbo",
                        principalTable: "tblBaravordUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblBaravordWorkflow_tblWorkflow_WorkflowId",
                        column: x => x.WorkflowId,
                        principalSchema: "dbo",
                        principalTable: "tblWorkflow",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblBarAvordHamlRizMetre_BarAvordHamlId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "BarAvordHamlId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBarAvordHamlRizMetre_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "RizMetreId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBaravordWorkflow_BaravordUserId",
                schema: "dbo",
                table: "tblBaravordWorkflow",
                column: "BaravordUserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblBaravordWorkflow_WorkflowId",
                schema: "dbo",
                table: "tblBaravordWorkflow",
                column: "WorkflowId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblBarAvordHamlRizMetre_tblRizMetreUsers_RizMetreId",
                schema: "dbo",
                table: "tblBarAvordHamlRizMetre",
                column: "RizMetreId",
                principalSchema: "dbo",
                principalTable: "tblRizMetreUsers",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
