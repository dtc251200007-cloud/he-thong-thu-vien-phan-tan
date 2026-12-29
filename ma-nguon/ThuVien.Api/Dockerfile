FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ma-nguon/ThuVien.HopDong/ThuVien.HopDong.csproj", "ma-nguon/ThuVien.HopDong/"]
COPY ["ma-nguon/ThuVien.DuLieu/ThuVien.DuLieu.csproj", "ma-nguon/ThuVien.DuLieu/"]
COPY ["ma-nguon/ThuVien.Api/ThuVien.Api.csproj", "ma-nguon/ThuVien.Api/"]
RUN dotnet restore "ma-nguon/ThuVien.Api/ThuVien.Api.csproj"

COPY ["ma-nguon/ThuVien.HopDong/", "ma-nguon/ThuVien.HopDong/"]
COPY ["ma-nguon/ThuVien.DuLieu/", "ma-nguon/ThuVien.DuLieu/"]
COPY ["ma-nguon/ThuVien.Api/", "ma-nguon/ThuVien.Api/"]
WORKDIR "/src/ma-nguon/ThuVien.Api"
RUN dotnet publish "ThuVien.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000
ENTRYPOINT ["dotnet", "ThuVien.Api.dll"]
