using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HekkiCloud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BlockInactiveClubKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION find_api_key(key_hash text)
                RETURNS TABLE (key_id uuid, club_id uuid, scopes text[])
                LANGUAGE sql STABLE SECURITY DEFINER
                SET search_path = public, pg_temp
                AS $$
                    SELECT k.id, k.club_id, k.scopes
                    FROM public.api_keys k
                    JOIN public.clubs c ON c.id = k.club_id
                    WHERE k.hash = key_hash AND k.revoked_at IS NULL AND c.is_active
                $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE OR REPLACE FUNCTION find_api_key(key_hash text)
                RETURNS TABLE (key_id uuid, club_id uuid, scopes text[])
                LANGUAGE sql STABLE SECURITY DEFINER
                SET search_path = public, pg_temp
                AS $$
                    SELECT k.id, k.club_id, k.scopes
                    FROM public.api_keys k
                    WHERE k.hash = key_hash AND k.revoked_at IS NULL
                $$;
                """);
        }
    }
}
