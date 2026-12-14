using ThuVien.HopDong;

namespace ThuVien.DuLieu.ThucThe;

public class YeuCauDatMuon
{
    public Guid MaYeuCau { get; set; } = Guid.NewGuid();
    public int MaSach { get; set; }
    public int MaNguoiDung { get; set; }
    public TrangThaiDatMuon TrangThai { get; set; } = TrangThaiDatMuon.Pending;
    public string? LyDo { get; set; }
    public DateTime ThoiGianYeuCauUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ThoiGianXuLyUtc { get; set; }
    public DateTime? ThoiGianMuonUtc { get; set; }
    public DateTime? ThoiGianTraUtc { get; set; }

    public Sach? Sach { get; set; }
    public NguoiDung? NguoiDung { get; set; }
}