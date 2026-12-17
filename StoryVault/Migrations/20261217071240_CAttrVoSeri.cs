using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StoryVault.Migrations
{
    /// <inheritdoc />
    public partial class CAttrVoSeri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_user_volumes_users_user_id",
                table: "user_volumes");

            migrationBuilder.DropIndex(
                name: "ix_volumes_series_id_number",
                table: "volumes");

            migrationBuilder.AlterColumn<int>(
                name: "number",
                table: "volumes",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "cover_url",
                table: "series",
                type: "character varying(2048)",
                maxLength: 2048,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_one_shot",
                table: "series",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "ix_volumes_series_id_number",
                table: "volumes",
                columns: new[] { "series_id", "number" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_volumes_series_id_number",
                table: "volumes");

            migrationBuilder.DropColumn(
                name: "cover_url",
                table: "series");

            migrationBuilder.DropColumn(
                name: "is_one_shot",
                table: "series");

            migrationBuilder.AlterColumn<int>(
                name: "number",
                table: "volumes",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_volumes_series_id_number",
                table: "volumes",
                columns: new[] { "series_id", "number" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_user_volumes_users_user_id",
                table: "user_volumes",
                column: "user_id",
                principalTable: "AspNetUsers",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
