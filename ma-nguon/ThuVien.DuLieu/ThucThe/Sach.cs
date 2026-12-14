namespace ThuVien.DuLieu.ThucThe;

public class Sach
{
    public int MaSach { get; set; }
    public string TieuDe { get; set; } = string.Empty;
    public string TacGia { get; set; } = string.Empty;
    public string MaIsbn { get; set; } = string.Empty;
    public int TongSoBan { get; set; }
    public int SoBanKhaDung { get; set; }
    public DateTime CapNhatLucUtc { get; set; } = DateTime.UtcNow;

    public ICollection<YeuCauDatMuon> DanhSachDatMuon { get; set; } = [];
}