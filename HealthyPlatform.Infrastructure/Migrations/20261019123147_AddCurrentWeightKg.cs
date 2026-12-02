using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthyPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCurrentWeightKg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CurrentWeightKg",
                table: "UserProfiles",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentWeightKg",
                table: "UserProfiles");
        }
    }
}
