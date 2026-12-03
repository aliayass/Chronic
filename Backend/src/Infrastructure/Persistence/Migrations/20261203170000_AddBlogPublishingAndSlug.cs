using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chronic.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBlogPublishingAndSlug : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverImageUrl",
                table: "BlogPosts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "BlogPosts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedAt",
                table: "BlogPosts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Slug",
                table: "BlogPosts",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Summary",
                table: "BlogPosts",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "BlogPosts",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ViewCount",
                table: "BlogPosts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Mevcut kayıtlar: eski API'de tüm yazılar herkese açık listeleniyordu,
            // bu yüzden yayınlanmış sayılırlar. Unique index'ten önce her birine benzersiz slug verilir.
            migrationBuilder.Sql(@"
UPDATE ""BlogPosts""
SET ""Slug"" = 'yazi-' || replace(""Id""::text, '-', ''),
    ""IsPublished"" = NOT ""IsDeleted"",
    ""PublishedAt"" = CASE WHEN ""IsDeleted"" THEN NULL ELSE ""CreatedAt"" END
WHERE ""Slug"" = '';");

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_IsPublished_PublishedAt",
                table: "BlogPosts",
                columns: new[] { "IsPublished", "PublishedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_BlogPosts_Slug",
                table: "BlogPosts",
                column: "Slug",
                unique: true,
                filter: "\"IsDeleted\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BlogPosts_IsPublished_PublishedAt",
                table: "BlogPosts");

            migrationBuilder.DropIndex(
                name: "IX_BlogPosts_Slug",
                table: "BlogPosts");

            migrationBuilder.DropColumn(name: "CoverImageUrl", table: "BlogPosts");
            migrationBuilder.DropColumn(name: "IsPublished", table: "BlogPosts");
            migrationBuilder.DropColumn(name: "PublishedAt", table: "BlogPosts");
            migrationBuilder.DropColumn(name: "Slug", table: "BlogPosts");
            migrationBuilder.DropColumn(name: "Summary", table: "BlogPosts");
            migrationBuilder.DropColumn(name: "Tags", table: "BlogPosts");
            migrationBuilder.DropColumn(name: "ViewCount", table: "BlogPosts");
        }
    }
}
