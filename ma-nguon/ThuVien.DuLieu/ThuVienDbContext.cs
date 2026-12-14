using Microsoft.EntityFrameworkCore;
using ThuVien.DuLieu.ThucThe;

namespace ThuVien.DuLieu;

public class ThuVienDbContext(DbContextOptions<ThuVienDbContext> options) : DbContext(options)
{
    public DbSet<Sach> DanhSachSach => Set<Sach>();
    public DbSet<NguoiDung> DanhSachNguoiDung => Set<NguoiDung>();
    public DbSet<YeuCauDatMuon> DanhSachYeuCauDatMuon => Set<YeuCauDatMuon>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sach>(e =>
        {
            e.ToTable("sach", t =>
                t.HasCheckConstraint(
                    "CK_sach_so_ban_kha_dung",
                    "\"SoBanKhaDung\" >= 0 AND \"SoBanKhaDung\" <= \"TongSoBan\""));

            e.HasKey(x => x.MaSach);
            e.Property(x => x.TieuDe).HasMaxLength(200).IsRequired();
            e.Property(x => x.TacGia).HasMaxLength(150).IsRequired();
            e.Property(x => x.MaIsbn).HasMaxLength(30).IsRequired();
            e.HasIndex(x => x.MaIsbn).IsUnique();
        });

        modelBuilder.Entity<NguoiDung>(e =>
        {
            e.ToTable("nguoi_dung");
            e.HasKey(x => x.MaNguoiDung);
            e.Property(x => x.HoTen).HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<YeuCauDatMuon>(e =>
        {
            e.ToTable("yeu_cau_dat_muon");
            e.HasKey(x => x.MaYeuCau);
            e.Property(x => x.TrangThai)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();
            e.Property(x => x.LyDo).HasMaxLength(300);

            e.HasOne(x => x.Sach)
                .WithMany(s => s.DanhSachDatMuon)
                .HasForeignKey(x => x.MaSach)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.NguoiDung)
                .WithMany(u => u.DanhSachDatMuon)
                .HasForeignKey(x => x.MaNguoiDung)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => new { x.MaNguoiDung, x.TrangThai });
        });
    }
}