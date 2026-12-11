using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthyPlatform.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCardioSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CardioLogs_UserId_Date",
                table: "CardioLogs");

            // العمود الجديد بيبدأ nullable عشان نقدر نعبّي الصفوف القديمة قبل ما يبقى إلزامي
            migrationBuilder.AddColumn<DateTime>(
                name: "PerformedAt",
                table: "CardioLogs",
                type: "datetime2",
                nullable: true);

            // الصفوف القديمة كانت صف واحد في اليوم من غير وقت
            // فبنحط وقتها 12:00 UTC (يعني 14:00 أو 15:00 بتوقيت مصر) عشان اليوم يفضل زي ما هو
            // ومفيش صف بيتشال أو بيتغير فيه أي رقم
            migrationBuilder.Sql(@"
UPDATE [CardioLogs]
SET [PerformedAt] = DATEADD(hour, 12, CAST([Date] AS datetime2))
WHERE [PerformedAt] IS NULL;");

            // بعد التعبئة العمود بيبقى إلزامي
            migrationBuilder.AlterColumn<DateTime>(
                name: "PerformedAt",
                table: "CardioLogs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CardioLogs_UserId_Date",
                table: "CardioLogs",
                columns: new[] { "UserId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_CardioLogs_UserId_PerformedAt",
                table: "CardioLogs",
                columns: new[] { "UserId", "PerformedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CardioLogs_UserId_Date",
                table: "CardioLogs");

            migrationBuilder.DropIndex(
                name: "IX_CardioLogs_UserId_PerformedAt",
                table: "CardioLogs");

            migrationBuilder.DropColumn(
                name: "PerformedAt",
                table: "CardioLogs");

            // الرجوع للخلف بيرجع قاعدة "جلسة واحدة في اليوم"
            // فبنخلي أقدم جلسة في كل يوم بس، وإلا إنشاء الـ Index الفريد هيفشل لو فيه أكتر من جلسة
            migrationBuilder.Sql(@"
WITH [Ranked] AS (
    SELECT [Id], ROW_NUMBER() OVER (PARTITION BY [UserId], [Date] ORDER BY [Id]) AS [RowNumber]
    FROM [CardioLogs]
)
DELETE FROM [CardioLogs] WHERE [Id] IN (SELECT [Id] FROM [Ranked] WHERE [RowNumber] > 1);");

            migrationBuilder.CreateIndex(
                name: "IX_CardioLogs_UserId_Date",
                table: "CardioLogs",
                columns: new[] { "UserId", "Date" },
                unique: true);
        }
    }
}
