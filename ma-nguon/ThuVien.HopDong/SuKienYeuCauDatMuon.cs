namespace ThuVien.HopDong;

public record SuKienYeuCauDatMuon(
    Guid MaYeuCau,
    int MaSach,
    int MaNguoiDung,
    string MaTruyVet,
    DateTime ThoiGianGuiUtc);