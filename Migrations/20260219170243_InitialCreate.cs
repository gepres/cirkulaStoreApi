using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CirkulaStoresApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    BannerUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    OpenTime = table.Column<string>(type: "TEXT", maxLength: 5, nullable: false),
                    CloseTime = table.Column<string>(type: "TEXT", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Stores",
                columns: new[] { "Id", "BannerUrl", "CloseTime", "Latitude", "Longitude", "Name", "OpenTime" },
                values: new object[,]
                {
                    { 1, "https://placehold.co/800x200/png?text=Tienda+Centro", "19:00", -12.0742, -77.0625, "Tienda Centro", "09:00" },
                    { 2, "https://placehold.co/800x200/png?text=Tienda+Norte", "20:30", -12.0700, -77.0490, "Tienda Norte", "10:00" },
                    { 3, "https://placehold.co/800x200/png?text=Tienda+Sur", "18:00", -12.0800, -77.0640, "Tienda Sur", "08:00" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Stores");
        }
    }
}
