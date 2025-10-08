using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoDay01.Migrations
{
    /// <inheritdoc />
    public partial class relation_1M_between_Student_Department : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentDeptNo",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_DepartmentDeptNo",
                table: "Students",
                column: "DepartmentDeptNo");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DepartmentDeptNo",
                table: "Students",
                column: "DepartmentDeptNo",
                principalTable: "Departments",
                principalColumn: "DeptNo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DepartmentDeptNo",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_DepartmentDeptNo",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DepartmentDeptNo",
                table: "Students");
        }
    }
}
