using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Day01.Migrations
{
    /// <inheritdoc />
    public partial class SeedWithBooksData02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: -1);

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Description", "ImageUrl", "Price", "PublishedOn", "Publisher", "Title" },
                values: new object[,]
                {
                    { 1, "C++ As Should Be!", "any.com", 150m, new DateOnly(2025, 8, 10), "Eslam Elsaadany", "C++" },
                    { 2, "C# In Practice!", "any.com", 190m, new DateOnly(2025, 8, 20), "Ahmed Khalid", "C#" },
                    { 3, "Java Java Java!", "any.com", 200m, new DateOnly(2025, 9, 18), "Heba Ashraf", "Java" },
                    { 4, "Python Crazy Lang!", "any.com", 720m, new DateOnly(2025, 7, 7), "Hady Abdo", "Python" },
                    { 5, "It's Not Singer Ruby!", "any.com", 170m, new DateOnly(2025, 8, 10), "Eslam Elsaadany", "Ruby" },
                    { 6, "R Is Modern Lang!", "any.com", 390m, new DateOnly(2025, 7, 20), "Khalid Ahmed", "R" },
                    { 7, "HTML Is Not Language!", "any.com", 400m, new DateOnly(2025, 10, 9), "Mona Zakarya", "HTML" },
                    { 8, "JS Is More Crazy Than Python!", "any.com", 350m, new DateOnly(2025, 9, 10), "Crazy Man", "JS" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "BookId",
                keyValue: 8);

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "BookId", "Description", "ImageUrl", "Price", "PublishedOn", "Publisher", "Title" },
                values: new object[,]
                {
                    { -8, "JS Is More Crazy Than Python!", "any.com", 350m, new DateOnly(2025, 9, 10), "Crazy Man", "JS" },
                    { -7, "HTML Is Not Language!", "any.com", 400m, new DateOnly(2025, 10, 9), "Mona Zakarya", "HTML" },
                    { -6, "R Is Modern Lang!", "any.com", 390m, new DateOnly(2025, 7, 20), "Khalid Ahmed", "R" },
                    { -5, "It's Not Singer Ruby!", "any.com", 170m, new DateOnly(2025, 8, 10), "Eslam Elsaadany", "Ruby" },
                    { -4, "Python Crazy Lang!", "any.com", 720m, new DateOnly(2025, 7, 7), "Hady Abdo", "Python" },
                    { -3, "Java Java Java!", "any.com", 200m, new DateOnly(2025, 9, 18), "Heba Ashraf", "Java" },
                    { -2, "C# In Practice!", "any.com", 190m, new DateOnly(2025, 8, 20), "Ahmed Khalid", "C#" },
                    { -1, "C++ As Should Be!", "any.com", 150m, new DateOnly(2025, 8, 10), "Eslam Elsaadany", "C++" }
                });
        }
    }
}
