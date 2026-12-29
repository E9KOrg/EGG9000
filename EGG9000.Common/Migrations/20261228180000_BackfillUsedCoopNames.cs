using EGG9000.Common.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EGG9000.Common.Migrations {
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261228180000_BackfillUsedCoopNames")]
    public class BackfillUsedCoopNames : AddUsedCoopNames {
        protected override void Up(MigrationBuilder migrationBuilder) {
            migrationBuilder.Sql("""
                INSERT INTO "UsedCoopNames" ("ContractID", "Name", "FirstUsed")
                SELECT COALESCE("ContractID", ''), lower(btrim("Name")), MIN("Created")
                FROM "Coops"
                WHERE btrim("Name") <> '' AND "CreatorID" IS DISTINCT FROM 'TESTSEED'
                GROUP BY 1, 2
                ON CONFLICT DO NOTHING;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder) {
        }
    }
}
