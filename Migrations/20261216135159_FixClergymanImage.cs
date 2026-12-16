using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoonlitChapter.Migrations
{
    /// <inheritdoc />
    public partial class FixClergymanImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "/images/A Clergymans Daughter.jpeg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "/images/A Clergyman's Daughter.jpeg");
        }
    }
}
