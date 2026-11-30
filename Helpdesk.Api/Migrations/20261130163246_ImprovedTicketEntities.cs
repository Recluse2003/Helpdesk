using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Helpdesk.Api.Migrations
{
    /// <inheritdoc />
    public partial class ImprovedTicketEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ResolvedAt",
                table: "Tickets",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TargetUserId",
                table: "TicketActivities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TicketActivities_TargetUserId",
                table: "TicketActivities",
                column: "TargetUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketActivities_AspNetUsers_TargetUserId",
                table: "TicketActivities",
                column: "TargetUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketActivities_AspNetUsers_TargetUserId",
                table: "TicketActivities");

            migrationBuilder.DropIndex(
                name: "IX_TicketActivities_TargetUserId",
                table: "TicketActivities");

            migrationBuilder.DropColumn(
                name: "ResolvedAt",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "TargetUserId",
                table: "TicketActivities");
        }
    }
}
