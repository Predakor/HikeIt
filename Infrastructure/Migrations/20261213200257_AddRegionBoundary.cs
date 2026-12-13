using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRegionBoundary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Geometry>(
                name: "Boundary",
                table: "Regions",
                type: "geometry (Geometry, 4326)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Regions_Boundary",
                table: "Regions",
                column: "Boundary")
                .Annotation("Npgsql:IndexMethod", "gist");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Regions_Boundary",
                table: "Regions");

            migrationBuilder.DropColumn(
                name: "Boundary",
                table: "Regions");
        }
    }
}
