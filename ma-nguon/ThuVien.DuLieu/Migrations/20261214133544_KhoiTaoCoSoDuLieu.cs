using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ThuVien.DuLieu.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoCoSoDuLieu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "nguoi_dung",
                columns: table => new
                {
                    MaNguoiDung = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HoTen = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TaoLucUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nguoi_dung", x => x.MaNguoiDung);
                });

            migrationBuilder.CreateTable(
                name: "sach",
                columns: table => new
                {
                    MaSach = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TieuDe = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TacGia = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    MaIsbn = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TongSoBan = table.Column<int>(type: "integer", nullable: false),
                    SoBanKhaDung = table.Column<int>(type: "integer", nullable: false),
                    CapNhatLucUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sach", x => x.MaSach);
                    table.CheckConstraint("CK_sach_so_ban_kha_dung", "\"SoBanKhaDung\" >= 0 AND \"SoBanKhaDung\" <= \"TongSoBan\"");
                });

            migrationBuilder.CreateTable(
                name: "yeu_cau_dat_muon",
                columns: table => new
                {
                    MaYeuCau = table.Column<Guid>(type: "uuid", nullable: false),
                    MaSach = table.Column<int>(type: "integer", nullable: false),
                    MaNguoiDung = table.Column<int>(type: "integer", nullable: false),
                    TrangThai = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    LyDo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    ThoiGianYeuCauUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ThoiGianXuLyUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ThoiGianMuonUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ThoiGianTraUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_yeu_cau_dat_muon", x => x.MaYeuCau);
                    table.ForeignKey(
                        name: "FK_yeu_cau_dat_muon_nguoi_dung_MaNguoiDung",
                        column: x => x.MaNguoiDung,
                        principalTable: "nguoi_dung",
                        principalColumn: "MaNguoiDung",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_yeu_cau_dat_muon_sach_MaSach",
                        column: x => x.MaSach,
                        principalTable: "sach",
                        principalColumn: "MaSach",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_nguoi_dung_Email",
                table: "nguoi_dung",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sach_MaIsbn",
                table: "sach",
                column: "MaIsbn",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_yeu_cau_dat_muon_MaNguoiDung_TrangThai",
                table: "yeu_cau_dat_muon",
                columns: new[] { "MaNguoiDung", "TrangThai" });

            migrationBuilder.CreateIndex(
                name: "IX_yeu_cau_dat_muon_MaSach",
                table: "yeu_cau_dat_muon",
                column: "MaSach");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "yeu_cau_dat_muon");

            migrationBuilder.DropTable(
                name: "nguoi_dung");

            migrationBuilder.DropTable(
                name: "sach");
        }
    }
}
