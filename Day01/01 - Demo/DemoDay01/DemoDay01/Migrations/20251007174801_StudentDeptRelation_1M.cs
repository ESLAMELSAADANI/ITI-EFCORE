using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DemoDay01.Migrations
{
    /// <inheritdoc />
    public partial class StudentDeptRelation_1M : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeptNo",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_DeptNo",
                table: "Students",
                column: "DeptNo");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Departments_DeptNo",
                table: "Students",
                column: "DeptNo",
                principalTable: "Departments",
                principalColumn: "DeptNo",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Departments_DeptNo",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_DeptNo",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DeptNo",
                table: "Students");
        }
    }
}
