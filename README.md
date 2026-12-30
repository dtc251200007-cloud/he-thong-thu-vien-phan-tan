# Hệ Thống Thư Viện Và Đặt Mượn Sách Phân Tán (.NET 10)

## Thông tin sinh viên và đề tài

| Mục | Thông tin |
| :--- | :--- |
| **Họ và tên** | Lê Văn Quyến |
| **Mã sinh viên** | DTC251200007 |
| **Lớp** | CNTT K24A |
| **Đề tài** | Đề tài 20 — Xây dựng hệ thống thư viện và đặt mượn sách phân tán |
| **Email** | dtc251200007@ictu.edu.vn |
| **Kho mã nguồn** | https://github.com/dtc251200007-cloud/he-thong-thu-vien-phan-tan |

---

## Giới thiệu và kiến trúc hệ thống

Đồ án xây dựng hệ thống quản lý thư viện và xử lý đặt mượn sách bất đồng bộ trên kiến trúc phân tán, đảm bảo chống âm kho khi có nhiều yêu cầu đồng thời và xử lý thông điệp an toàn (Idempotent).

```text
[ThuVien.UngDungKhach]
          |
          | HTTP (JSON)
          v
    [ThuVien.Api] ---------> [PostgreSQL 17]
          |                        ^
          | Publish su kien        | Transaction nguyen tu
          v                        | (ExecuteUpdateAsync)
     [RabbitMQ 4] ---------> [ThuVien.XuLyDatMuon] (1..N Worker)
```

* **Công nghệ sử dụng:** .NET 10, ASP.NET Core Minimal API, Entity Framework Core, PostgreSQL 17 (`postgres:17-alpine`), RabbitMQ 4 (`rabbitmq:4-management-alpine`), Docker & Docker Compose.
* **Cơ chế phân tán nổi bật:**
  * **Xử lý bất đồng bộ:** API lưu yêu cầu trạng thái `Pending`, đẩy sự kiện lên RabbitMQ (Exchange `direct`, Queue bền vững, Message persistent) và phản hồi ngay `202 Accepted`.
  * **Idempotent:** Worker chỉ chiếm quyền xử lý bản ghi khi còn ở trạng thái `Pending`; thông điệp giao lặp lại sẽ được bỏ qua và `ACK`.
  * **Chống âm kho đồng thời:** Trừ `SoBanKhaDung` bằng câu lệnh cập nhật nguyên tử có điều kiện `SoBanKhaDung > 0` ngay trong transaction PostgreSQL.
  * **Mở rộng ngang (Scaling):** Cấu hình `BasicQos` (`prefetchCount = 1`, `autoAck = false`) cho phép chạy nhiều container Worker cùng chia tải trên một hàng đợi.

## Cấu trúc Solution (`HeThongThuVien.slnx`)

| Project | Vai trò |
| :--- | :--- |
| `ma-nguon/ThuVien.HopDong` | Các DTO, hằng số RabbitMQ, sự kiện và enum trạng thái dùng chung |
| `ma-nguon/ThuVien.DuLieu` | Thực thể, `ThuVienDbContext`, Migration và dữ liệu mẫu |
| `ma-nguon/ThuVien.Api` | Minimal API cung cấp endpoint REST và gửi sự kiện lên RabbitMQ |
| `ma-nguon/ThuVien.XuLyDatMuon` | Worker Service lắng nghe hàng đợi RabbitMQ và xử lý đặt mượn |
| `ma-nguon/ThuVien.UngDungKhach` | Ứng dụng Console Client thao tác nghiệp vụ và kiểm thử đồng thời |

## Vòng đời 5 trạng thái đặt mượn

```text
Pending ---> Reserved ---> Borrowed ---> Returned
   |
   +-------> Rejected (het sach kha dung)
```

## Các endpoint chính

| Phương thức | Đường dẫn | Mô tả |
| :--- | :--- | :--- |
| `GET` | `/health` | Kiểm tra tình trạng dịch vụ API |
| `GET` | `/api/sach` | Danh sách sách và số bản khả dụng |
| `GET` | `/api/nguoi-dung` | Danh sách người dùng |
| `POST` | `/api/dat-muon` | Tạo yêu cầu đặt mượn (`Pending`, trả về `202`) |
| `GET` | `/api/dat-muon` | Danh sách yêu cầu (hỗ trợ lọc `maNguoiDung`) |
| `GET` | `/api/dat-muon/{maYeuCau}` | Tra cứu trạng thái chi tiết một yêu cầu |
| `POST` | `/api/dat-muon/{maYeuCau}/xac-nhan-muon` | Xác nhận nhận sách (`Reserved` -> `Borrowed`) |
| `POST` | `/api/dat-muon/{maYeuCau}/tra-sach` | Trả sách (`Borrowed` -> `Returned`, cộng tồn kho) |

## Hướng dẫn khởi chạy bằng Docker Compose

1. **Chuẩn bị file biến môi trường** (nếu chưa có `.env`):

```powershell
Copy-Item .env.example .env
```

2. **Khởi chạy PostgreSQL, RabbitMQ, API và Worker:**

```powershell
docker compose up -d --build
docker compose ps
```

3. **Áp dụng Migration** (nếu khởi tạo cơ sở dữ liệu mới hoàn toàn):

```powershell
dotnet ef database update --project ma-nguon/ThuVien.DuLieu
```

4. **Chạy ứng dụng khách (Client) và kiểm thử:**

```powershell
dotnet run --project ma-nguon/ThuVien.UngDungKhach
```

* Địa chỉ API: `http://localhost:5000`
* Giao diện quản trị RabbitMQ: `http://localhost:15672` (mặc định `guest` / `guest`)

5. **Demo mở rộng nhiều Worker chia tải:**

```powershell
docker compose up -d --scale xu-ly-dat-muon=3
docker compose logs -f xu-ly-dat-muon
```

6. **Dừng hệ thống:**

```powershell
docker compose down
```
