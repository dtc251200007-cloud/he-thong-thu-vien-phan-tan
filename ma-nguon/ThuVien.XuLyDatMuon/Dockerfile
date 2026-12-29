FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ma-nguon/ThuVien.HopDong/ThuVien.HopDong.csproj", "ma-nguon/ThuVien.HopDong/"]
COPY ["ma-nguon/ThuVien.DuLieu/ThuVien.DuLieu.csproj", "ma-nguon/ThuVien.DuLieu/"]
COPY ["ma-nguon/ThuVien.XuLyDatMuon/ThuVien.XuLyDatMuon.csproj", "ma-nguon/ThuVien.XuLyDatMuon/"]
RUN dotnet restore "ma-nguon/ThuVien.XuLyDatMuon/ThuVien.XuLyDatMuon.csproj"

COPY ["ma-nguon/ThuVien.HopDong/", "ma-nguon/ThuVien.HopDong/"]
COPY ["ma-nguon/ThuVien.DuLieu/", "ma-nguon/ThuVien.DuLieu/"]
COPY ["ma-nguon/ThuVien.XuLyDatMuon/", "ma-nguon/ThuVien.XuLyDatMuon/"]
WORKDIR "/src/ma-nguon/ThuVien.XuLyDatMuon"
RUN dotnet publish "ThuVien.XuLyDatMuon.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ThuVien.XuLyDatMuon.dll"]
