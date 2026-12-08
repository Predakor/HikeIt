using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGeoFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeoFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kind = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Location = table.Column<Point>(type: "geography (Point, 4326)", nullable: false),
                    ElevationM = table.Column<int>(type: "integer", nullable: false),
                    ExternalId = table.Column<string>(type: "text", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeoFeatures", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GeoFeatures_ExternalId",
                table: "GeoFeatures",
                column: "ExternalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GeoFeatures_Location",
                table: "GeoFeatures",
                column: "Location")
                .Annotation("Npgsql:IndexMethod", "gist");

            // Backfill: one GeoFeature per existing Peak, correlated via a temp column so the
            // FK below can't mismatch rows. Peak.Id stays untouched so ReachedPeaks stay valid.
            migrationBuilder.Sql("ALTER TABLE \"GeoFeatures\" ADD COLUMN \"_migration_peak_id\" integer;");
            migrationBuilder.Sql(
                "INSERT INTO \"GeoFeatures\" (\"Kind\", \"Name\", \"Location\", \"ElevationM\", \"IsDeleted\", \"_migration_peak_id\") "
                    + "SELECT 'Peak', \"Name\", \"Location\", \"Height\", \"IsDeleted\", \"Id\" FROM \"Peaks\";"
            );

            migrationBuilder.AddColumn<int>(
                name: "GeoFeatureId",
                table: "Peaks",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE \"Peaks\" p SET \"GeoFeatureId\" = gf.\"Id\" FROM \"GeoFeatures\" gf WHERE gf.\"_migration_peak_id\" = p.\"Id\";"
            );
            migrationBuilder.Sql("ALTER TABLE \"Peaks\" ALTER COLUMN \"GeoFeatureId\" SET NOT NULL;");
            migrationBuilder.Sql("ALTER TABLE \"GeoFeatures\" DROP COLUMN \"_migration_peak_id\";");

            migrationBuilder.CreateIndex(
                name: "IX_Peaks_GeoFeatureId",
                table: "Peaks",
                column: "GeoFeatureId");

            migrationBuilder.AddForeignKey(
                name: "FK_Peaks_GeoFeatures_GeoFeatureId",
                table: "Peaks",
                column: "GeoFeatureId",
                principalTable: "GeoFeatures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.DropIndex(
                name: "IX_Peaks_Location",
                table: "Peaks");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Peaks");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Peaks");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "Peaks");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Peaks_GeoFeatures_GeoFeatureId",
                table: "Peaks");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Peaks",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Height",
                table: "Peaks",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<Point>(
                name: "Location",
                table: "Peaks",
                type: "geography (Point, 4326)",
                nullable: true);

            // Restore from the still-linked GeoFeature before the FK/table disappear.
            migrationBuilder.Sql(
                "UPDATE \"Peaks\" p SET \"Name\" = gf.\"Name\", \"Height\" = gf.\"ElevationM\", \"Location\" = gf.\"Location\" "
                    + "FROM \"GeoFeatures\" gf WHERE gf.\"Id\" = p.\"GeoFeatureId\";"
            );
            migrationBuilder.Sql("ALTER TABLE \"Peaks\" ALTER COLUMN \"Name\" SET NOT NULL;");
            migrationBuilder.Sql("ALTER TABLE \"Peaks\" ALTER COLUMN \"Height\" SET NOT NULL;");
            migrationBuilder.Sql("ALTER TABLE \"Peaks\" ALTER COLUMN \"Location\" SET NOT NULL;");

            migrationBuilder.DropIndex(
                name: "IX_Peaks_GeoFeatureId",
                table: "Peaks");

            migrationBuilder.DropColumn(
                name: "GeoFeatureId",
                table: "Peaks");

            migrationBuilder.CreateIndex(
                name: "IX_Peaks_Location",
                table: "Peaks",
                column: "Location")
                .Annotation("Npgsql:IndexMethod", "gist");

            migrationBuilder.DropTable(
                name: "GeoFeatures");
        }
    }
}
