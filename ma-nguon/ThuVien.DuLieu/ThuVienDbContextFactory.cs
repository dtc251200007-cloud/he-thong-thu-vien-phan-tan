using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ThuVien.DuLieu;

public class ThuVienDbContextFactory : IDesignTimeDbContextFactory<ThuVienDbContext>
{
    public ThuVienDbContext CreateDbContext(string[] args)
    {
        var chuoiKetNoi = Environment.GetEnvironmentVariable("ConnectionStrings__ThuVienDb")
            ?? "Host=localhost;Port=5432;Database=thu_vien_db;Username=thu_vien_user;Password=thu_vien_pass";

        var optionsBuilder = new DbContextOptionsBuilder<ThuVienDbContext>();
        optionsBuilder.UseNpgsql(chuoiKetNoi);

        return new ThuVienDbContext(optionsBuilder.Options);
    }
}