using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chronic.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDictionaryTermOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "DictionaryTerms",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DictionaryTerms_UserId",
                table: "DictionaryTerms",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DictionaryTerms_UserId",
                table: "DictionaryTerms");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "DictionaryTerms");
        }
    }
}
