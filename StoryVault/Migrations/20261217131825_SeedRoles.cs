using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StoryVault.Migrations
{
    /// <inheritdoc />
    public partial class SeedRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE "AspNetRoles"
                SET "name" = 'Admin',
                    "normalized_name" = 'ADMIN'
                WHERE "id" = '11111111-1111-1111-1111-111111111111'
                   OR upper(COALESCE("name", '')) = 'ADMIN'
                   OR upper(COALESCE("normalized_name", '')) = 'ADMIN';

                INSERT INTO "AspNetRoles" ("id", "name", "normalized_name", "concurrency_stamp")
                SELECT '11111111-1111-1111-1111-111111111111',
                       'Admin',
                       'ADMIN',
                       'admin-role-concurrency-stamp'
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM "AspNetRoles"
                    WHERE "id" = '11111111-1111-1111-1111-111111111111'
                       OR upper(COALESCE("name", '')) = 'ADMIN'
                       OR upper(COALESCE("normalized_name", '')) = 'ADMIN'
                );

                UPDATE "AspNetRoles"
                SET "name" = 'User',
                    "normalized_name" = 'USER'
                WHERE "id" = '22222222-2222-2222-2222-222222222222'
                   OR upper(COALESCE("name", '')) = 'USER'
                   OR upper(COALESCE("normalized_name", '')) = 'USER';

                INSERT INTO "AspNetRoles" ("id", "name", "normalized_name", "concurrency_stamp")
                SELECT '22222222-2222-2222-2222-222222222222',
                       'User',
                       'USER',
                       'user-role-concurrency-stamp'
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM "AspNetRoles"
                    WHERE "id" = '22222222-2222-2222-2222-222222222222'
                       OR upper(COALESCE("name", '')) = 'USER'
                       OR upper(COALESCE("normalized_name", '')) = 'USER'
                );

                INSERT INTO "AspNetUserRoles" ("user_id", "role_id")
                SELECT users."id", roles."id"
                FROM "AspNetUsers" AS users
                JOIN "AspNetRoles" AS roles
                  ON upper(COALESCE(roles."name", '')) = 'USER'
                  OR upper(COALESCE(roles."normalized_name", '')) = 'USER'
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM "AspNetUserRoles" AS user_roles
                    WHERE user_roles."user_id" = users."id"
                )
                ON CONFLICT DO NOTHING;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));
        }
    }
}
