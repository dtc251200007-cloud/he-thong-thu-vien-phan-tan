namespace ThuVien.HopDong;

public record SachDto(
    int MaSach,
    string TieuDe,
    string TacGia,
    string MaIsbn,
    int TongSoBan,
    int SoBanKhaDung);

public record TaoYeuCauDatMuonRequest(
    int MaSach,
    int MaNguoiDung);

public record YeuCauDatMuonDto(
    Guid MaYeuCau,
    int MaSach,
    string TieuDeSach,
    int MaNguoiDung,
    string TenNguoiDung,
    string TrangThai,
    string? LyDo,
    DateTime ThoiGianYeuCauUtc,
    DateTime? ThoiGianXuLyUtc,
    DateTime? ThoiGianMuonUtc,
    DateTime? ThoiGianTraUtc);