using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HekkiCloud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddApiKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "api_keys",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    club_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    prefix = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    scopes = table.Column<string[]>(type: "text[]", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_api_keys", x => x.id);
                    table.ForeignKey(
                        name: "fk_api_keys_clubs_club_id",
                        column: x => x.club_id,
                        principalTable: "clubs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_api_keys_club_id",
                table: "api_keys",
                column: "club_id");

            migrationBuilder.CreateIndex(
                name: "ix_api_keys_hash",
                table: "api_keys",
                column: "hash",
                unique: true);

            migrationBuilder.Sql("""
                ALTER TABLE api_keys ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_access ON api_keys
                    USING (club_id = current_club_id() OR is_platform())
                    WITH CHECK (club_id = current_club_id() OR is_platform());
                """);

            migrationBuilder.Sql("""
                CREATE FUNCTION find_api_key(key_hash text)
                RETURNS TABLE (key_id uuid, club_id uuid, scopes text[])
                LANGUAGE sql STABLE SECURITY DEFINER
                SET search_path = public, pg_temp
                AS $$
                    SELECT k.id, k.club_id, k.scopes
                    FROM public.api_keys k
                    WHERE k.hash = key_hash AND k.revoked_at IS NULL
                $$;

                REVOKE ALL ON FUNCTION find_api_key(text) FROM PUBLIC;
                GRANT EXECUTE ON FUNCTION find_api_key(text) TO hekki_cloud;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP FUNCTION find_api_key(text);");

            migrationBuilder.DropTable(
                name: "api_keys");
        }
    }
}
