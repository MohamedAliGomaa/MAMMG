using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthyPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCardioSessionDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ActivityId",
                table: "CardioLogs",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Met",
                table: "CardioLogs",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WeightKg",
                table: "CardioLogs",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActivityId",
                table: "CardioLogs");

            migrationBuilder.DropColumn(
                name: "Met",
                table: "CardioLogs");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "CardioLogs");
        }
    }
}
