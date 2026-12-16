using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MoonlitChapter.Migrations
{
    /// <inheritdoc />
    public partial class SyncAllBookImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/Pride and Prejudice.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/Sense and Sensibility.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/Emma.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/Persuasion.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/images/MansField.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "/images/Northanger.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/images/Lady Susan.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "/images/Sandition.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "/images/The Watsons.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "/images/Love and Friendship.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "ImageUrl", "IsFeatured", "Price", "StockQuantity", "Title" },
                values: new object[] { "The unforgettable journey of young orphan Oliver Twist surviving the dark streets of Victorian London.", "/images/Liver Time.jpeg", true, 1550m, 28, "Oliver Twist" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "Pip rises from humble beginnings to wealth while discovering the true meaning of loyalty and love.", "/images/Great Expectations.jpeg", 1650m, 25, "Great Expectations" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A deeply personal coming-of-age masterpiece tracing David's hardships, friendships, and literary triumph.", "/images/David Copperfield.jpeg", 1750m, 22, "David Copperfield" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A sweeping story of love, resurrection, and sacrifice set in London and Paris during the French Revolution.", "/images/A Tale of Two Citites.jpeg", 1600m, 26, "A Tale of Two Cities" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A gripping legal mystery and social portrait centered around the endless Jarndyce and Jarndyce lawsuit.", "/images/Bleak House.jpeg", 1700m, 18, "Bleak House" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A powerful critique of industrial society where cold facts clash with imagination and human compassion.", "/images/Hard Time.jpeg", 1400m, 24, "Hard Times" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "Young Nicholas fights to protect his family from cruelty and greed across nineteenth-century England.", "/images/Nicholas.jpeg", 1680m, 19, "Nicholas Nickleby" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "Amy Dorrit cares for her imprisoned father in Marshalsea while unexpected fortune changes their fate.", "/images/Little Dorrit.jpeg", 1620m, 17, "Little Dorrit" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A richly woven tale of hidden identities, wealth, and redemption along the River Thames.", "/images/Our Mutual Friend.jpeg", 1720m, 16, "Our Mutual Friend" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "ImageUrl",
                value: "/images/Animal Farm.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "ImageUrl",
                value: "/images/1984.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "ImageUrl",
                value: "/images/Burmese Days.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "/images/A Clergyman's Daughter.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "ImageUrl",
                value: "/images/Keep The Aspidistra Flying.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "ImageUrl",
                value: "/images/Coming Up for Air.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "ImageUrl",
                value: "/images/Down and Out  in Paris and London .jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "ImageUrl",
                value: "/images/Homage to Catatlonia.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "ImageUrl",
                value: "/images/The Road To Wigan Pier.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "ImageUrl",
                value: "/images/Why I Write.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "/images/Murder On The ORIENT ExPress.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 32,
                column: "ImageUrl",
                value: "/images/And Then There Were None.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "/images/The Murder of Roger Ackroyd.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 34,
                column: "ImageUrl",
                value: "/images/Death OnThe Nile.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 35,
                column: "ImageUrl",
                value: "/images/ABC Murder.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 36,
                column: "ImageUrl",
                value: "/images/The Mysterious Affair At Styles .jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 37,
                column: "ImageUrl",
                value: "/images/The Body In the Library.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "/images/Evil Under The Sun.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 39,
                column: "ImageUrl",
                value: "/images/Five Little Pigs.jpeg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 40,
                column: "ImageUrl",
                value: "/images/Peril At End House.jpeg");

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "AuthorId", "CategoryId", "Description", "ImageUrl", "IsFeatured", "Price", "StockQuantity", "Title" },
                values: new object[,]
                {
                    { 20, "Charles Dickens", 2, 1, "The hilarious and heartwarming adventures of Samuel Pickwick and his eccentric traveling companions.", "/images/The Pickwick Papers.jpeg", false, 1580m, 20, "The Pickwick Papers" },
                    { 74, "Noor Rajpoot", 8, 2, "A moving story celebrating self-respect, resilience, and inner courage.", "/images/Main Anmol.jpeg", false, 1550m, 19, "Main Anmol" },
                    { 75, "Noor Rajpoot", 8, 2, "A soulful novel highlighting unwavering belief and quiet perseverance.", "/images/Ummul Yaqeen.jpeg", false, 1580m, 18, "Ummul Yaqeen" },
                    { 76, "Noor Rajpoot", 8, 2, "A compelling narrative of loyalty, protection, and heartfelt devotion.", "/images/Wali.jpeg", false, 1620m, 21, "Wali" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/images/Pride and Prejudice");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/images/Sense and Sensibility.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/images/Emma.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/images/Persuasion.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "/images/MansField.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "ImageUrl",
                value: "/images/Northanger.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "ImageUrl",
                value: "/images/Lady Susan.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "ImageUrl",
                value: "/images/Sandition.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "ImageUrl",
                value: "/images/The Watsons.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "ImageUrl",
                value: "/images/Love and Friendship.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Description", "ImageUrl", "IsFeatured", "Price", "StockQuantity", "Title" },
                values: new object[] { "Pip rises from humble beginnings to wealth while discovering the true meaning of loyalty and love.", "/images/Great Expectations.jpg", false, 1650m, 25, "Great Expectations" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A deeply personal coming-of-age masterpiece tracing David's hardships, friendships, and literary triumph.", "/images/David Copperfield.jpg", 1750m, 22, "David Copperfield" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A sweeping story of love, resurrection, and sacrifice set in London and Paris during the French Revolution.", "/images/A Tale of Two Cities.jpg", 1600m, 26, "A Tale of Two Cities" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A gripping legal mystery and social portrait centered around the endless Jarndyce and Jarndyce lawsuit.", "/images/Bleak House.jpg", 1700m, 18, "Bleak House" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A powerful critique of industrial society where cold facts clash with imagination and human compassion.", "/images/Hard Time.jpg", 1400m, 24, "Hard Times" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "Young Nicholas fights to protect his family from cruelty and greed across nineteenth-century England.", "/images/Nicholas.jpg", 1680m, 19, "Nicholas Nickleby" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "Amy Dorrit cares for her imprisoned father in Marshalsea while unexpected fortune changes their fate.", "/images/Little Dorrit.jpg", 1620m, 17, "Little Dorrit" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "A richly woven tale of hidden identities, wealth, and redemption along the River Thames.", "/images/Our Mutual Friend.jpg", 1720m, 16, "Our Mutual Friend" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Description", "ImageUrl", "Price", "StockQuantity", "Title" },
                values: new object[] { "The hilarious and heartwarming adventures of Samuel Pickwick and his eccentric traveling companions.", "/images/The Pickwick Papers.jpg", 1580m, 20, "The Pickwick Papers" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "ImageUrl",
                value: "/images/Animal Farm.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "ImageUrl",
                value: "/images/1984.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "ImageUrl",
                value: "/images/Burmese Days.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "ImageUrl",
                value: "/images/A Clergyman's Daughter.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "ImageUrl",
                value: "/images/Keep the Aspidistra Flying.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "ImageUrl",
                value: "/images/Coming Up for Air.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "ImageUrl",
                value: "/images/Down and Out in Paris and London.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "ImageUrl",
                value: "/images/Homage to Catatlonia.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "ImageUrl",
                value: "/images/The Road To Wigan Pier.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "ImageUrl",
                value: "/images/Why I Write.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 31,
                column: "ImageUrl",
                value: "/images/Murder On The Orient ExPress.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 32,
                column: "ImageUrl",
                value: "/images/And Then There Were None.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 33,
                column: "ImageUrl",
                value: "/images/The Murder of Roger Ackroyd.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 34,
                column: "ImageUrl",
                value: "/images/Death OnThe Nile.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 35,
                column: "ImageUrl",
                value: "/images/ABC Murder.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 36,
                column: "ImageUrl",
                value: "/images/The Mysterious Affair At Styles.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 37,
                column: "ImageUrl",
                value: "/images/The Body In the Library.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 38,
                column: "ImageUrl",
                value: "/images/Evil Under The Sun.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 39,
                column: "ImageUrl",
                value: "/images/Five Little Pigs.jpg");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 40,
                column: "ImageUrl",
                value: "/images/Perl At End House.jpg");
        }
    }
}
