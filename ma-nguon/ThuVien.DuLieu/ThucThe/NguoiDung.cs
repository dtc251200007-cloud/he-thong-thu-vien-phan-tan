namespace ThuVien.DuLieu.ThucThe;

public class NguoiDung
{
    public int MaNguoiDung { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime TaoLucUtc { get; set; } = DateTime.UtcNow;

    public ICollection<YeuCauDatMuon> DanhSachDatMuon { get; set; } = [];
}