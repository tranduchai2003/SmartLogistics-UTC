using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLogistics.Migrations
{
    /// <inheritdoc />
    public partial class AddBusinessEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhachHang = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BienSo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LoaiXe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrongTai = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaiXeId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NgayDangKy = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_AspNetUsers_TaiXeId",
                        column: x => x.TaiXeId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhachHangId = table.Column<int>(type: "int", nullable: false),
                    DiemDi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DiemDiLat = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    DiemDiLng = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    DiemDen = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DiemDenLat = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    DiemDenLng = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    KhoiLuong = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GiaCuoc = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayGiaoHang = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_KhachHangId",
                        column: x => x.KhachHangId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    XeId = table.Column<int>(type: "int", nullable: false),
                    TaiXeId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TongKhoangCach = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trips_AspNetUsers_TaiXeId",
                        column: x => x.TaiXeId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Trips_Vehicles_XeId",
                        column: x => x.XeId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Incidents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChuyenDiId = table.Column<int>(type: "int", nullable: false),
                    LoaiSuCo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    HinhAnh = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ViTriLat = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    ViTriLng = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Incidents_Trips_ChuyenDiId",
                        column: x => x.ChuyenDiId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChuyenDiId = table.Column<int>(type: "int", nullable: false),
                    DonHangId = table.Column<int>(type: "int", nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiGianGiao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripDetails_Orders_DonHangId",
                        column: x => x.DonHangId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TripDetails_Trips_ChuyenDiId",
                        column: x => x.ChuyenDiId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TripLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChuyenDiId = table.Column<int>(type: "int", nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", nullable: false),
                    TocDo = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TripLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TripLocations_Trips_ChuyenDiId",
                        column: x => x.ChuyenDiId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_SoDienThoai",
                table: "Customers",
                column: "SoDienThoai");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ChuyenDiId",
                table: "Incidents",
                column: "ChuyenDiId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ThoiGian",
                table: "Incidents",
                column: "ThoiGian");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_KhachHangId",
                table: "Orders",
                column: "KhachHangId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_NgayTao",
                table: "Orders",
                column: "NgayTao");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_TrangThai",
                table: "Orders",
                column: "TrangThai");

            migrationBuilder.CreateIndex(
                name: "IX_TripDetails_ChuyenDiId",
                table: "TripDetails",
                column: "ChuyenDiId");

            migrationBuilder.CreateIndex(
                name: "IX_TripDetails_ChuyenDiId_DonHangId",
                table: "TripDetails",
                columns: new[] { "ChuyenDiId", "DonHangId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TripDetails_DonHangId",
                table: "TripDetails",
                column: "DonHangId");

            migrationBuilder.CreateIndex(
                name: "IX_TripLocations_ChuyenDiId",
                table: "TripLocations",
                column: "ChuyenDiId");

            migrationBuilder.CreateIndex(
                name: "IX_TripLocations_ThoiGian",
                table: "TripLocations",
                column: "ThoiGian");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TaiXeId",
                table: "Trips",
                column: "TaiXeId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TrangThai",
                table: "Trips",
                column: "TrangThai");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_XeId",
                table: "Trips",
                column: "XeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_BienSo",
                table: "Vehicles",
                column: "BienSo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_TaiXeId",
                table: "Vehicles",
                column: "TaiXeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Incidents");

            migrationBuilder.DropTable(
                name: "TripDetails");

            migrationBuilder.DropTable(
                name: "TripLocations");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Trips");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Vehicles");
        }
    }
}
