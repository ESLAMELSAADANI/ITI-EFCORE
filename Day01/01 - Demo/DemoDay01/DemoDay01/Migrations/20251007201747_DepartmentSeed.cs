using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DemoDay01.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DeptNo", "Capacity", "DeptName" },
                values: new object[,]
                {
                    { 100, 30, ".NET" },
                    { 200, 40, ".OS" },
                    { 300, 35, "PD" },
                    { 400, 20, "AI" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptNo",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptNo",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptNo",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptNo",
                keyValue: 400);
        }
    }
}
