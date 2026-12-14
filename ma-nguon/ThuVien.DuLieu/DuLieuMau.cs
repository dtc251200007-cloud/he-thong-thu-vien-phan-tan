using Microsoft.EntityFrameworkCore;
using ThuVien.DuLieu.ThucThe;

namespace ThuVien.DuLieu;


public static class DuLieuMau
{
    public static async Task KhoiTaoAsync(ThuVienDbContext db, CancellationToken ct = default)
    {
        await db.Database.MigrateAsync(ct);

        if (!await db.DanhSachSach.AnyAsync(ct))
        {
            db.DanhSachSach.AddRange(
                new Sach { TieuDe = "Hệ thống phân tán hiện đại", TacGia = "Andrew S. Tanenbaum", MaIsbn = "978-0132392273", TongSoBan = 3, SoBanKhaDung = 3 },
                new Sach { TieuDe = "Thiết kế ứng dụng chuyên sâu dữ liệu", TacGia = "Martin Kleppmann", MaIsbn = "978-1449373320", TongSoBan = 2, SoBanKhaDung = 2 },
                new Sach { TieuDe = "Kiến trúc sạch (Clean Architecture)", TacGia = "Robert C. Martin", MaIsbn = "978-0134494166", TongSoBan = 1, SoBanKhaDung = 1 },
                new Sach { TieuDe = "Lập trình C# và .NET thực chiến", TacGia = "Mark J. Price", MaIsbn = "978-1837635870", TongSoBan = 5, SoBanKhaDung = 5 },
                new Sach { TieuDe = "Mẫu thiết kế hướng đối tượng", TacGia = "Erich Gamma", MaIsbn = "978-0201633610", TongSoBan = 2, SoBanKhaDung = 2 }
            );
        }

        if (!await db.DanhSachNguoiDung.AnyAsync(ct))
        {
            db.DanhSachNguoiDung.AddRange(
                new NguoiDung { HoTen = "Nguyễn Văn An", Email = "an.nguyen@example.com" },
                new NguoiDung { HoTen = "Trần Thị Bình", Email = "binh.tran@example.com" },
                new NguoiDung { HoTen = "Lê Hoàng Cường", Email = "cuong.le@example.com" }
            );
        }

        await db.SaveChangesAsync(ct);
    }
}