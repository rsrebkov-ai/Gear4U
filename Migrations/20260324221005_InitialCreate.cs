using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Gear4U.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GearItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SellerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsStoreListing = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GearItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "GearItems",
                columns: new[] { "Id", "Brand", "Category", "Condition", "Description", "ImageUrl", "IsStoreListing", "Name", "Price", "SellerName" },
                values: new object[,]
                {
                    { 1, "Fender", "Electric Guitar", "New", "A classic electric guitar with bright tone and legendary style.", "https://images.unsplash.com/photo-1511379938547-c1f69419868d?auto=format&fit=crop&w=900&q=80", true, "Fender Stratocaster", 799.00m, "Gear 4 U" },
                    { 2, "Gibson", "Electric Guitar", "New", "Warm tone, strong sustain, and a timeless rock feel.", "https://images.unsplash.com/photo-1510915361894-db8b60106cb1?auto=format&fit=crop&w=900&q=80", true, "Gibson Les Paul", 1199.00m, "Gear 4 U" },
                    { 3, "Marshall", "Amplifier", "New", "A compact practice amp with strong sound for daily use.", "https://images.unsplash.com/photo-1516280440614-37939bbacd81?auto=format&fit=crop&w=900&q=80", true, "Marshall MG15", 180.00m, "Gear 4 U" },
                    { 4, "Boss", "Effect Pedal", "New", "One of the most famous distortion pedals ever made.", "https://images.unsplash.com/photo-1558098329-a11cff621064?auto=format&fit=crop&w=900&q=80", true, "Boss DS-1", 65.00m, "Gear 4 U" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GearItems");
        }
    }
}
