using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthyPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMealPlans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "FoodItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "MaxGrams",
                table: "FoodItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinGrams",
                table: "FoodItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "MealPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    TotalCalories = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MealPlanItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MealPlanId = table.Column<int>(type: "int", nullable: false),
                    MealType = table.Column<int>(type: "int", nullable: false),
                    ScheduledTime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemindMe = table.Column<bool>(type: "bit", nullable: false),
                    FoodItemId = table.Column<int>(type: "int", nullable: false),
                    QuantityInGrams = table.Column<double>(type: "float", nullable: false),
                    IsEaten = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealPlanItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MealPlanItems_FoodItems_FoodItemId",
                        column: x => x.FoodItemId,
                        principalTable: "FoodItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MealPlanItems_MealPlans_MealPlanId",
                        column: x => x.MealPlanId,
                        principalTable: "MealPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxGrams", "MinGrams" },
                values: new object[] { 350, 100 });

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MaxGrams", "MinGrams" },
                values: new object[] { 300, 100 });

            migrationBuilder.UpdateData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MaxGrams", "MinGrams" },
                values: new object[] { 250, 50 });

            migrationBuilder.InsertData(
                table: "FoodItems",
                columns: new[] { "Id", "CaloriesPer100g", "CarbsPer100g", "Category", "FatPer100g", "MaxGrams", "MinGrams", "Name", "ProteinPer100g" },
                values: new object[,]
                {
                    { 4, 265.0, 49.0, "Breakfast", 3.2000000000000002, 150, 30, "Bread", 9.0 },
                    { 5, 110.0, 19.699999999999999, "Breakfast", 0.40000000000000002, 400, 100, "Beans", 7.5999999999999996 },
                    { 6, 264.0, 4.0, "Breakfast", 21.0, 100, 20, "Cheese", 14.0 },
                    { 7, 61.0, 4.7000000000000002, "Breakfast", 3.2999999999999998, 400, 100, "Yogurt", 3.5 },
                    { 8, 389.0, 66.0, "Breakfast", 6.9000000000000004, 100, 30, "Oats", 16.899999999999999 },
                    { 9, 130.0, 0.0, "Dinner", 4.5, 300, 100, "Fish", 22.0 },
                    { 10, 87.0, 20.0, "Lunch", 0.10000000000000001, 400, 100, "Potato", 1.8999999999999999 },
                    { 11, 25.0, 5.0, "Dinner", 0.20000000000000001, 400, 100, "Vegetables", 1.5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MealPlanItems_FoodItemId",
                table: "MealPlanItems",
                column: "FoodItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlanItems_MealPlanId",
                table: "MealPlanItems",
                column: "MealPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_MealPlans_UserId_IsActive",
                table: "MealPlans",
                columns: new[] { "UserId", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MealPlanItems");

            migrationBuilder.DropTable(
                name: "MealPlans");

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "FoodItems",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DropColumn(
                name: "MaxGrams",
                table: "FoodItems");

            migrationBuilder.DropColumn(
                name: "MinGrams",
                table: "FoodItems");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "FoodItems",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
