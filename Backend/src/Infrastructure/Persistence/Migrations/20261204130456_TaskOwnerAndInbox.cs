using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Chronic.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TaskOwnerAndInbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "ProjectId",
                table: "Tasks",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Tasks",
                type: "text",
                nullable: false,
                defaultValue: "");

            // Mevcut görevlerin sahibi = projesinin sahibi (o ana kadar sahiplik projeden okunuyordu).
            migrationBuilder.Sql(@"
UPDATE ""Tasks"" t SET ""UserId"" = p.""UserId""
FROM ""Projects"" p
WHERE t.""ProjectId"" = p.""Id"";");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_UserId",
                table: "Tasks",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Gelen kutusundaki (projesiz) görevler eski şemaya sığmaz; veri silmek yerine geri alma durdurulur.
            migrationBuilder.Sql(@"
DO $$ BEGIN
  IF EXISTS (SELECT 1 FROM ""Tasks"" WHERE ""ProjectId"" IS NULL) THEN
    RAISE EXCEPTION 'Projesiz görevler var; geri almadan önce bunları bir projeye taşıyın.';
  END IF;
END $$;");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_UserId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Tasks");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProjectId",
                table: "Tasks",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
