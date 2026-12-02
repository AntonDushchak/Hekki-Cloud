using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HekkiCloud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EnableRowLevelSecurity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE FUNCTION current_club_id() RETURNS uuid
                LANGUAGE sql STABLE
                AS $$ SELECT nullif(current_setting('app.club_id', true), '')::uuid $$;

                CREATE FUNCTION is_platform() RETURNS boolean
                LANGUAGE sql STABLE
                AS $$ SELECT coalesce(current_setting('app.platform', true), '') = 'on' $$;
                """);

            migrationBuilder.Sql("""
                ALTER TABLE tracks ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_access ON tracks
                    USING (club_id = current_club_id() OR is_platform())
                    WITH CHECK (club_id = current_club_id() OR is_platform());

                ALTER TABLE club_staff ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_access ON club_staff
                    USING (club_id = current_club_id() OR is_platform())
                    WITH CHECK (club_id = current_club_id() OR is_platform());

                ALTER TABLE audit_log ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_access ON audit_log
                    USING (club_id = current_club_id() OR is_platform())
                    WITH CHECK (club_id = current_club_id() OR is_platform());
                """);

            migrationBuilder.Sql("""
                ALTER TABLE clubs ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_read ON clubs FOR SELECT
                    USING (id = current_club_id());
                CREATE POLICY platform_access ON clubs
                    USING (is_platform())
                    WITH CHECK (is_platform());

                ALTER TABLE group_clubs ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_read ON group_clubs FOR SELECT
                    USING (club_id = current_club_id());
                CREATE POLICY platform_access ON group_clubs
                    USING (is_platform())
                    WITH CHECK (is_platform());

                ALTER TABLE groups ENABLE ROW LEVEL SECURITY;
                CREATE POLICY club_read ON groups FOR SELECT
                    USING (EXISTS (
                        SELECT 1 FROM group_clubs
                        WHERE group_clubs.group_id = groups.id
                          AND group_clubs.club_id = current_club_id()));
                CREATE POLICY platform_access ON groups
                    USING (is_platform())
                    WITH CHECK (is_platform());
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP POLICY platform_access ON groups;
                DROP POLICY club_read ON groups;
                ALTER TABLE groups DISABLE ROW LEVEL SECURITY;

                DROP POLICY platform_access ON group_clubs;
                DROP POLICY club_read ON group_clubs;
                ALTER TABLE group_clubs DISABLE ROW LEVEL SECURITY;

                DROP POLICY platform_access ON clubs;
                DROP POLICY club_read ON clubs;
                ALTER TABLE clubs DISABLE ROW LEVEL SECURITY;

                DROP POLICY club_access ON audit_log;
                ALTER TABLE audit_log DISABLE ROW LEVEL SECURITY;

                DROP POLICY club_access ON club_staff;
                ALTER TABLE club_staff DISABLE ROW LEVEL SECURITY;

                DROP POLICY club_access ON tracks;
                ALTER TABLE tracks DISABLE ROW LEVEL SECURITY;

                DROP FUNCTION is_platform();
                DROP FUNCTION current_club_id();
                """);
        }
    }
}
