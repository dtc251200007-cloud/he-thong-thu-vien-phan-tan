using System.Net.Http.Json;
using System.Text;
using ThuVien.HopDong;

Console.OutputEncoding = Encoding.UTF8;

var diaChiApi = Environment.GetEnvironmentVariable("API_URL") ?? "http://localhost:5000";
using var http = new HttpClient
{
    BaseAddress = new Uri(diaChiApi),
    Timeout = TimeSpan.FromSeconds(15)
};

Console.WriteLine("==========================================");
Console.WriteLine("  HE THONG THU VIEN PHAN TAN - CLIENT");
Console.WriteLine($"  API: {diaChiApi}");
Console.WriteLine("==========================================");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Xem danh sach sach va ton kho");
    Console.WriteLine("2. Xem danh sach nguoi dung");
    Console.WriteLine("3. Dat muon 1 sach (theo doi Pending -> Reserved/Rejected)");
    Console.WriteLine("4. Xem danh sach yeu cau dat muon");
    Console.WriteLine("5. Xac nhan nhan sach tai quay (Reserved -> Borrowed)");
    Console.WriteLine("6. Tra sach (Borrowed -> Returned)");
    Console.WriteLine("7. Kiem thu dong thoi (gui hang loat yeu cau cung luc)");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");

    var luaChon = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        switch (luaChon)
        {
            case "1":
                await HienThiDanhSachSachAsync(http);
                break;
            case "2":
                await HienThiDanhSachNguoiDungAsync(http);
                break;
            case "3":
                await DatMuonVaTheoDoiAsync(http);
                break;
            case "4":
                await HienThiDanhSachYeuCauAsync(http);
                break;
            case "5":
                await CapNhatTrangThaiAsync(http, "xac-nhan-muon", "Xac nhan muon");
                break;
            case "6":
                await CapNhatTrangThaiAsync(http, "tra-sach", "Tra sach");
                break;
            case "7":
                await KiemThuDongThoiAsync(http);
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Lua chon khong hop le.");
                break;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Loi ket noi API ({diaChiApi}): {ex.Message}");
    }
    catch (TaskCanceledException)
    {
        Console.WriteLine("Het thoi gian cho phan hoi tu API.");
    }
}

static async Task HienThiDanhSachSachAsync(HttpClient http)
{
    var danhSach = await http.GetFromJsonAsync<List<SachDto>>("/api/sach") ?? [];
    if (danhSach.Count == 0)
    {
        Console.WriteLine("Chua co sach nao trong he thong.");
        return;
    }

    Console.WriteLine($"{"Ma",-5} | {"Tieu de",-32} | {"Tac gia",-22} | {"Kha dung/Tong"}");
    Console.WriteLine(new string('-', 80));
    foreach (var s in danhSach)
    {
        Console.WriteLine($"{s.MaSach,-5} | {CatChuoi(s.TieuDe, 32),-32} | {CatChuoi(s.TacGia, 22),-22} | {s.SoBanKhaDung}/{s.TongSoBan}");
    }
}

static async Task HienThiDanhSachNguoiDungAsync(HttpClient http)
{
    var danhSach = await http.GetFromJsonAsync<List<NguoiDungHienThi>>("/api/nguoi-dung") ?? [];
    if (danhSach.Count == 0)
    {
        Console.WriteLine("Chua co nguoi dung nao.");
        return;
    }

    Console.WriteLine($"{"Ma",-5} | {"Ho ten",-28} | {"Email"}");
    Console.WriteLine(new string('-', 65));
    foreach (var u in danhSach)
    {
        Console.WriteLine($"{u.MaNguoiDung,-5} | {CatChuoi(u.HoTen, 28),-28} | {u.Email}");
    }
}

static async Task DatMuonVaTheoDoiAsync(HttpClient http)
{
    await HienThiDanhSachSachAsync(http);
    Console.Write("Nhap MaSach: ");
    if (!int.TryParse(Console.ReadLine(), out var maSach) || maSach <= 0)
    {
        Console.WriteLine("MaSach khong hop le.");
        return;
    }

    await HienThiDanhSachNguoiDungAsync(http);
    Console.Write("Nhap MaNguoiDung: ");
    if (!int.TryParse(Console.ReadLine(), out var maNguoiDung) || maNguoiDung <= 0)
    {
        Console.WriteLine("MaNguoiDung khong hop le.");
        return;
    }

    var phanHoi = await http.PostAsJsonAsync("/api/dat-muon", new TaoYeuCauDatMuonRequest(maSach, maNguoiDung));
    if (!phanHoi.IsSuccessStatusCode)
    {
        var loi = await phanHoi.Content.ReadAsStringAsync();
        Console.WriteLine($"Dat muon that bai ({(int)phanHoi.StatusCode}): {loi}");
        return;
    }

    var ketQua = await phanHoi.Content.ReadFromJsonAsync<KetQuaDatMuonHienThi>();
    if (ketQua is null)
    {
        Console.WriteLine("Khong doc duoc phan hoi tu API.");
        return;
    }

    Console.WriteLine($"Da tiep nhan ({(int)phanHoi.StatusCode}): MaYeuCau = {ketQua.MaYeuCau}, TrangThai = {ketQua.TrangThai}");
    Console.WriteLine("Dang cho Worker xu ly qua RabbitMQ...");

    var hanCho = DateTime.UtcNow.AddSeconds(15);
    while (DateTime.UtcNow < hanCho && LaTrangThaiPending(ketQua.TrangThai))
    {
        await Task.Delay(500);
        var capNhat = await http.GetFromJsonAsync<KetQuaDatMuonHienThi>($"/api/dat-muon/{ketQua.MaYeuCau}");
        if (capNhat is not null)
        {
            ketQua = capNhat;
        }
    }

    Console.WriteLine($"Ket qua cuoi: TrangThai = {ketQua.TrangThai} | LyDo = {ketQua.LyDo ?? "(chua co)"}");
}

static async Task HienThiDanhSachYeuCauAsync(HttpClient http)
{
    Console.Write("Loc theo MaNguoiDung (Enter de xem tat ca): ");
    var nhap = Console.ReadLine()?.Trim();
    var duongDan = "/api/dat-muon";
    if (int.TryParse(nhap, out var maNguoiDung) && maNguoiDung > 0)
    {
        duongDan = $"/api/dat-muon?maNguoiDung={maNguoiDung}";
    }

    var danhSach = await http.GetFromJsonAsync<List<KetQuaDatMuonHienThi>>(duongDan) ?? [];
    if (danhSach.Count == 0)
    {
        Console.WriteLine("Chua co yeu cau dat muon nao.");
        return;
    }

    Console.WriteLine($"{"MaYeuCau",-36} | {"Sach",-4} | {"ND",-4} | {"Trang thai",-10} | {"Ly do"}");
    Console.WriteLine(new string('-', 95));
    foreach (var yc in danhSach)
    {
        Console.WriteLine($"{yc.MaYeuCau,-36} | {yc.MaSach,-4} | {yc.MaNguoiDung,-4} | {yc.TrangThai,-10} | {yc.LyDo}");
    }
}

static async Task CapNhatTrangThaiAsync(HttpClient http, string hanhDong, string tenThaoTac)
{
    Console.Write($"Nhap MaYeuCau (GUID) can {tenThaoTac.ToLowerInvariant()}: ");
    if (!Guid.TryParse(Console.ReadLine()?.Trim(), out var maYeuCau))
    {
        Console.WriteLine("MaYeuCau khong dung dinh dang GUID.");
        return;
    }

    var phanHoi = await http.PostAsync($"/api/dat-muon/{maYeuCau}/{hanhDong}", null);
    if (!phanHoi.IsSuccessStatusCode)
    {
        var loi = await phanHoi.Content.ReadAsStringAsync();
        Console.WriteLine($"{tenThaoTac} that bai ({(int)phanHoi.StatusCode}): {loi}");
        return;
    }

    var kq = await phanHoi.Content.ReadFromJsonAsync<KetQuaDatMuonHienThi>();
    Console.WriteLine($"{tenThaoTac} thanh cong: MaYeuCau = {kq?.MaYeuCau}, TrangThai = {kq?.TrangThai}");
}

static async Task KiemThuDongThoiAsync(HttpClient http)
{
    await HienThiDanhSachSachAsync(http);
    Console.Write("Nhap MaSach can kiem thu dong thoi: ");
    if (!int.TryParse(Console.ReadLine(), out var maSach) || maSach <= 0)
    {
        Console.WriteLine("MaSach khong hop le.");
        return;
    }

    Console.Write("Nhap so luong yeu cau gui cung luc (mac dinh 20): ");
    var soNhap = Console.ReadLine()?.Trim();
    var soYeuCau = int.TryParse(soNhap, out var sl) && sl is > 0 and <= 200 ? sl : 20;

    var dsNguoiDung = await http.GetFromJsonAsync<List<NguoiDungHienThi>>("/api/nguoi-dung") ?? [];
    if (dsNguoiDung.Count == 0)
    {
        Console.WriteLine("Khong co nguoi dung mau de kiem thu.");
        return;
    }

    var sachTruoc = (await http.GetFromJsonAsync<List<SachDto>>("/api/sach") ?? [])
        .FirstOrDefault(s => s.MaSach == maSach);
    if (sachTruoc is null)
    {
        Console.WriteLine($"Khong tim thay sach co ma {maSach}.");
        return;
    }

    Console.WriteLine($"Ton kho TRUOC khi test: {sachTruoc.SoBanKhaDung}/{sachTruoc.TongSoBan}");
    Console.WriteLine($"Dang gui dong loat {soYeuCau} yeu cau...");

    var tacVuGui = Enumerable.Range(0, soYeuCau).Select(async i =>
    {
        var maNguoiDung = dsNguoiDung[i % dsNguoiDung.Count].MaNguoiDung;
        try
        {
            var phanHoi = await http.PostAsJsonAsync("/api/dat-muon", new TaoYeuCauDatMuonRequest(maSach, maNguoiDung));
            if (!phanHoi.IsSuccessStatusCode)
            {
                return (MaYeuCau: (Guid?)null, Loi: true);
            }

            var kq = await phanHoi.Content.ReadFromJsonAsync<KetQuaDatMuonHienThi>();
            return (MaYeuCau: kq?.MaYeuCau, Loi: kq is null);
        }
        catch
        {
            return (MaYeuCau: (Guid?)null, Loi: true);
        }
    });

    var ketQuaGui = await Task.WhenAll(tacVuGui);
    var soLoiHttp = ketQuaGui.Count(x => x.Loi);
    var cacMaYeuCau = ketQuaGui.Where(x => x.MaYeuCau.HasValue).Select(x => x.MaYeuCau!.Value).ToList();

    Console.WriteLine($"Da gui xong: {cacMaYeuCau.Count} duoc tiep nhan (202), {soLoiHttp} loi HTTP.");
    Console.WriteLine("Dang cho Worker xu ly het hang doi...");

    var bangTrangThai = new Dictionary<Guid, string>();
    var hanCho = DateTime.UtcNow.AddSeconds(30);

    while (DateTime.UtcNow < hanCho)
    {
        var cacMaConCho = cacMaYeuCau.Where(id => !bangTrangThai.TryGetValue(id, out var tt) || LaTrangThaiPending(tt)).ToList();
        if (cacMaConCho.Count == 0)
        {
            break;
        }

        await Task.Delay(500);

        var tacVuTraCuu = cacMaConCho.Select(async id =>
        {
            var yc = await http.GetFromJsonAsync<KetQuaDatMuonHienThi>($"/api/dat-muon/{id}");
            return (Id: id, TrangThai: yc?.TrangThai ?? nameof(TrangThaiDatMuon.Pending));
        });

        var ketQuaTraCuu = await Task.WhenAll(tacVuTraCuu);
        foreach (var muc in ketQuaTraCuu)
        {
            bangTrangThai[muc.Id] = muc.TrangThai;
        }
    }

    var soReserved = bangTrangThai.Values.Count(tt => string.Equals(tt, nameof(TrangThaiDatMuon.Reserved), StringComparison.OrdinalIgnoreCase));
    var soRejected = bangTrangThai.Values.Count(tt => string.Equals(tt, nameof(TrangThaiDatMuon.Rejected), StringComparison.OrdinalIgnoreCase));
    var soPending = cacMaYeuCau.Count - soReserved - soRejected;

    var sachSau = (await http.GetFromJsonAsync<List<SachDto>>("/api/sach") ?? [])
        .FirstOrDefault(s => s.MaSach == maSach);

    Console.WriteLine();
    Console.WriteLine("--------- KET QUA KIEM THU DONG THOI ---------");
    Console.WriteLine($"Reserved (thanh cong): {soReserved}");
    Console.WriteLine($"Rejected (tu choi)   : {soRejected}");
    Console.WriteLine($"Pending  (con cho)   : {soPending}");
    Console.WriteLine($"Loi HTTP             : {soLoiHttp}");
    Console.WriteLine($"Ton kho SAU khi test : {sachSau?.SoBanKhaDung}/{sachSau?.TongSoBan}");

    if (sachSau is not null && sachSau.SoBanKhaDung >= 0 && (sachTruoc.SoBanKhaDung - sachSau.SoBanKhaDung) == soReserved)
    {
        Console.WriteLine("DANH GIA: DAT (khong am kho, so Reserved khop chinh xac ton kho bi tru).");
    }
    else
    {
        Console.WriteLine("DANH GIA: CAN KIEM TRA LAI (co yeu cau chua xu ly xong hoac sai lech ton kho).");
    }
}

static bool LaTrangThaiPending(string trangThai) =>
    string.Equals(trangThai, nameof(TrangThaiDatMuon.Pending), StringComparison.OrdinalIgnoreCase);

static string CatChuoi(string? chuoi, int doDaiToiDa)
{
    if (string.IsNullOrEmpty(chuoi)) return string.Empty;
    return chuoi.Length <= doDaiToiDa ? chuoi : chuoi[..(doDaiToiDa - 3)] + "...";
}

sealed record NguoiDungHienThi(int MaNguoiDung, string HoTen, string Email);

sealed record KetQuaDatMuonHienThi(
    Guid MaYeuCau,
    int MaSach,
    int MaNguoiDung,
    string TrangThai,
    string? LyDo,
    DateTime ThoiGianYeuCauUtc,
    DateTime? ThoiGianXuLyUtc,
    DateTime? ThoiGianMuonUtc,
    DateTime? ThoiGianTraUtc);