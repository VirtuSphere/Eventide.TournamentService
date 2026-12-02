using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TournamentService.Infrastructure.EntityFramework.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261124123000_RepairTournamentSchema")]
public partial class RepairTournamentSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE IF NOT EXISTS "Tournaments" (
                "Id" uuid NOT NULL,
                "TournamentName" character varying(30) NOT NULL,
                "OrganizerId" uuid NOT NULL,
                "Game" character varying(30) NOT NULL,
                "StartDate" timestamp with time zone NOT NULL,
                "EndDate" timestamp with time zone NOT NULL,
                "Status" integer NOT NULL,
                "TournamentFormat" integer NOT NULL,
                "MaxTeams" smallint NOT NULL,
                "PrizePool" numeric NOT NULL,
                "BracketId" uuid NOT NULL,
                "RegisteredTeamsCount" smallint NOT NULL,
                CONSTRAINT "PK_Tournaments" PRIMARY KEY ("Id")
            );

            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "TournamentName" character varying(30) NOT NULL DEFAULT '';
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "OrganizerId" uuid;
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "Game" character varying(30) NOT NULL DEFAULT '';
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "StartDate" timestamp with time zone NOT NULL DEFAULT NOW();
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "EndDate" timestamp with time zone NOT NULL DEFAULT NOW();
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "Status" integer NOT NULL DEFAULT 0;
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "TournamentFormat" integer NOT NULL DEFAULT 0;
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "MaxTeams" smallint NOT NULL DEFAULT 1;
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "PrizePool" numeric NOT NULL DEFAULT 0;
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "BracketId" uuid;
            ALTER TABLE "Tournaments" ADD COLUMN IF NOT EXISTS "RegisteredTeamsCount" smallint NOT NULL DEFAULT 0;

            CREATE TABLE IF NOT EXISTS "Organizers" (
                "Id" uuid NOT NULL,
                "UserName" character varying(30) NOT NULL,
                CONSTRAINT "PK_Organizers" PRIMARY KEY ("Id")
            );

            ALTER TABLE "Organizers" ADD COLUMN IF NOT EXISTS "UserName" character varying(30) NOT NULL DEFAULT '';

            CREATE TABLE IF NOT EXISTS "Brackets" (
                "Id" uuid NOT NULL,
                CONSTRAINT "PK_Brackets" PRIMARY KEY ("Id")
            );

            DO $$
            BEGIN
                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint
                    WHERE conname = 'FK_Tournaments_Brackets_BracketId')
                THEN
                    ALTER TABLE "Tournaments"
                    ADD CONSTRAINT "FK_Tournaments_Brackets_BracketId"
                    FOREIGN KEY ("BracketId") REFERENCES "Brackets"("Id") ON DELETE CASCADE;
                END IF;

                IF NOT EXISTS (
                    SELECT 1 FROM pg_constraint
                    WHERE conname = 'FK_Tournaments_Organizers_OrganizerId')
                THEN
                    ALTER TABLE "Tournaments"
                    ADD CONSTRAINT "FK_Tournaments_Organizers_OrganizerId"
                    FOREIGN KEY ("OrganizerId") REFERENCES "Organizers"("Id") ON DELETE CASCADE;
                END IF;
            END $$;

            CREATE INDEX IF NOT EXISTS "IX_Tournaments_BracketId"
                ON "Tournaments" ("BracketId");

            CREATE INDEX IF NOT EXISTS "IX_Tournaments_OrganizerId"
                ON "Tournaments" ("OrganizerId");
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Tournaments" DROP COLUMN IF EXISTS "RegisteredTeamsCount";
            """);
    }
}
