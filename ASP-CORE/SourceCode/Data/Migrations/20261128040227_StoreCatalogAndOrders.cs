using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KhungHinh.Data.Migrations
{
    /// <inheritdoc />
    public partial class StoreCatalogAndOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CheckoutKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderCode = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    PlacedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(1200)", maxLength: 1200, nullable: false),
                    ReleaseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Rated = table.Column<decimal>(type: "decimal(3,1)", precision: 3, scale: 1, nullable: false),
                    PicturePath = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    GenreID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Movies_Genres_GenreID",
                        column: x => x.GenreID,
                        principalTable: "Genres",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    MovieID = table.Column<int>(type: "int", nullable: false),
                    MovieTitle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.ID);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ShippingDetails",
                columns: table => new
                {
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(240)", maxLength: 240, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingDetails", x => x.OrderID);
                    table.ForeignKey(
                        name: "FK_ShippingDetails_Orders_OrderID",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "ID", "Name" },
                values: new object[,]
                {
                    { 1, "Viễn tưởng" },
                    { 2, "Hành động" },
                    { 3, "Hoạt hình" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "ID", "GenreID", "PicturePath", "Price", "Rated", "ReleaseDate", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, 1, "/posters/phia-sau-may.webp", 129000m, 4.8m, new DateOnly(2027, 1, 8), "Sau khi tín hiệu từ thung lũng biến mất, một phi hành gia lần theo vệt sáng trên dãy núi và phát hiện lời nhắn từ một ngày chưa tới.", "Phía Sau Mây" },
                    { 2, 2, "/posters/duong-bang-so-7.webp", 109000m, 4.5m, new DateOnly(2027, 2, 5), "Một tay lái nhận cuộc gọi cuối cùng trước bão. Để đưa người bạn cũ ra khỏi sân bay, anh chỉ còn một đường băng và vài phút trước lúc đèn tắt.", "Đường Băng Số 7" },
                    { 3, 3, "/posters/buu-dien-cua-gio.webp", 89000m, 4.7m, new DateOnly(2027, 2, 19), "Ở một ngôi làng ven biển, cô bé đưa thư tìm cách chuyển bức thư cuối đến căn nhà chỉ xuất hiện khi gió đổi chiều.", "Bưu Điện Của Gió" },
                    { 4, 1, "/posters/tram-cuoi-sao-hoa.webp", 119000m, 4.6m, new DateOnly(2027, 3, 12), "Kỹ sư trực ca cuối ở một trạm nghiên cứu nhận được tín hiệu cầu cứu đến từ phía bên kia hẻm núi đỏ, nơi mọi thiết bị từng ngừng hoạt động.", "Trạm Cuối Sao Hỏa" },
                    { 5, 2, "/posters/dem-qua-cau.webp", 99000m, 4.3m, new DateOnly(2027, 4, 9), "Một người giao hàng băng qua cây cầu thép trong mưa đêm. Cuộc giao nhận tưởng chừng thường ngày cuốn anh vào cuộc đua qua thành phố.", "Đêm Qua Cầu" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Genres_Name",
                table: "Genres",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreID",
                table: "Movies",
                column: "GenreID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderID",
                table: "OrderItems",
                column: "OrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CheckoutKey",
                table: "Orders",
                column: "CheckoutKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "ShippingDetails");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
