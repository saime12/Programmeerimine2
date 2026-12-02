using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace KooliProjekt.Application.Migrations
{
    [DbContext(typeof(KooliProjekt.Application.Data.ApplicationDbContext))]
    [Migration("20261202170000_AddWorkLogOwner")]
    public partial class AddWorkLogOwner : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(name: "OwnerUserId", table: "Projects", type: "int", nullable: true);
            migrationBuilder.CreateIndex(name: "IX_Projects_OwnerUserId", table: "Projects", column: "OwnerUserId");
            migrationBuilder.AddForeignKey(name: "FK_Projects_Users_OwnerUserId", table: "Projects", column: "OwnerUserId",
                principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddColumn<int>(name: "UserId", table: "WorkLogs", type: "int", nullable: true);
            migrationBuilder.CreateIndex(name: "IX_WorkLogs_UserId", table: "WorkLogs", column: "UserId");
            migrationBuilder.AddForeignKey(name: "FK_WorkLogs_Users_UserId", table: "WorkLogs", column: "UserId",
                principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_WorkLogs_Users_UserId", table: "WorkLogs");
            migrationBuilder.DropIndex(name: "IX_WorkLogs_UserId", table: "WorkLogs");
            migrationBuilder.DropColumn(name: "UserId", table: "WorkLogs");
            migrationBuilder.DropForeignKey(name: "FK_Projects_Users_OwnerUserId", table: "Projects");
            migrationBuilder.DropIndex(name: "IX_Projects_OwnerUserId", table: "Projects");
            migrationBuilder.DropColumn(name: "OwnerUserId", table: "Projects");
        }
    }
}
