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
                    { 1, "https://via.placeholder.com/800x200?text=Tienda+Centro", "19:00", -34.603700000000003, -58.381599999999999, "Tienda Centro", "09:00" },
                    { 2, "https://via.placeholder.com/800x200?text=Tienda+Norte", "20:30", -34.549999999999997, -58.450000000000003, "Tienda Norte", "10:00" },
                    { 3, "https://via.placeholder.com/800x200?text=Tienda+Sur", "18:00", -34.670000000000002, -58.359999999999999, "Tienda Sur", "08:00" }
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
