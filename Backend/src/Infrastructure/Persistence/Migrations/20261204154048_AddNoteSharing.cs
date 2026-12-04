using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chronic.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNoteSharing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShareToken",
                table: "Notes",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SharedAt",
                table: "Notes",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notes_ShareToken",
                table: "Notes",
                column: "ShareToken",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Notes_ShareToken",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "ShareToken",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "SharedAt",
                table: "Notes");
        }
    }
}
