# BÀI 6.8 – HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (Billiards Club Management System)

| Thông tin | |
|---|---|
| Sinh viên | `[Họ và tên]` |
| MSSV | `[MSSV]` |
| Lớp | `[Mã lớp]` |
| Môn học | Lập trình .NET |
| Video demo | `[Dán link Google Drive / YouTube tại đây]` |

---

## 1. Giới thiệu

Ứng dụng WinForms quản lý câu lạc bộ bida: sơ đồ bàn trực quan có đồng hồ đếm giờ theo thời gian thực, gọi đồ uống/thuê phụ kiện theo mô hình ngắt kết nối (`SqlDataAdapter` + `DataTable`), thanh toán an toàn bằng `SqlTransaction`, và phân hệ báo cáo giúp chủ quán ra quyết định kinh doanh.

**Công nghệ:** C# – .NET Framework 4.8 – Windows Forms – ADO.NET (`System.Data.SqlClient`) – SQL Server – `System.Windows.Forms.DataVisualization.Charting`.

## 2. Cấu trúc thư mục

```
MaLop_MSSV_HoTenKhongDau_BilliardsClub/
├── .gitignore
├── README.md
├── Database/
│   └── ScriptDB.sql          # Tạo CSDL BilliardsDB, ràng buộc, dữ liệu mẫu (30 ngày lịch sử)
├── docs/                     # 5 ảnh chụp màn hình chức năng
└── src/
    ├── BilliardsClub.sln
    ├── DTO/   BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO, ThanhToanDTO, ThongKeTongQuanDTO, HangSo
    ├── DAL/   DBConnection, BanBidaDAL, MenuDichVuDAL, ChiTietHoaDonDAL, HoaDonDAL (SqlTransaction), ThongKeDAL
    ├── BUS/   BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS, CauHinh, NghiepVuException
    └── GUI/   frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu, GiaoDien, Program, App.config
```

## 3. Kiến trúc 3-Tier

```mermaid
flowchart LR
    GUI["GUI<br/>(WinForms)"] --> BUS["BUS<br/>(nghiệp vụ + validate)"]
    BUS --> DAL["DAL<br/>(ADO.NET, SqlTransaction)"]
    DAL --> DB[("SQL Server<br/>BilliardsDB")]
    DTO["DTO<br/>(đối tượng dữ liệu)"] -.dùng chung.- GUI
    DTO -.- BUS
    DTO -.- DAL
```

- **GUI** chỉ gọi BUS, không chứa câu lệnh SQL.
- **BUS** kiểm tra nghiệp vụ (bàn trống mới được mở, tồn kho, giảm giá hợp lệ...), ném `NghiepVuException` với thông điệp thân thiện.
- **DAL** dùng `SqlParameter` cho mọi truy vấn (chống SQL Injection); các thao tác nhiều bước (mở bàn, chuyển bàn, thanh toán) đều nằm trong `SqlTransaction`.
- Project tham chiếu một chiều: `GUI → BUS → DAL → DTO`.

## 4. Cơ sở dữ liệu BilliardsDB

```mermaid
erDiagram
    BanBida ||--o{ HoaDon : "có"
    HoaDon ||--o{ ChiTietHoaDon : "gồm"
    MenuDichVu ||--o{ ChiTietHoaDon : "được gọi trong"
    BanBida {
        int MaBan PK
        nvarchar TenBan
        nvarchar LoaiBan
        decimal GiaTheoGio
        nvarchar TrangThai
    }
    MenuDichVu {
        int MaDV PK
        nvarchar TenDV
        nvarchar LoaiDV
        decimal DonGia
        int TonKho
    }
    HoaDon {
        int MaHD PK
        int MaBan FK
        datetime GioBatDau
        datetime GioKetThuc
        decimal TienGioChoi
        decimal TienDichVu
        decimal GiamGia
        bit TrangThai
    }
    ChiTietHoaDon {
        int MaHD PK, FK
        int MaDV PK, FK
        int SoLuong
        decimal DonGia
    }
```

Ràng buộc bổ sung ngoài đề bài để đảm bảo toàn vẹn dữ liệu:

| Ràng buộc | Mục đích |
|---|---|
| `CHECK TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì')` | Chỉ cho phép 3 trạng thái bàn hợp lệ |
| `CHECK LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')` | Phân biệt mặt hàng trừ kho / không trừ kho |
| `CHECK TonKho >= 0`, `CHECK GiaTheoGio > 0`, `CHECK SoLuong > 0` | Không có tồn kho âm, giá âm |
| `CHECK GioKetThuc >= GioBatDau` | Thời gian hợp lệ |
| Unique filtered index `UX_HoaDon_BanDangMo ON HoaDon(MaBan) WHERE TrangThai = 0` | Mỗi bàn chỉ có **tối đa 1 hóa đơn đang mở**, kể cả khi 2 máy bấm mở bàn cùng lúc |

## 5. Chức năng & cách cài đặt

### 5.1. Sơ đồ bàn trực quan (frmMain)
- Đọc bảng `BanBida` và **sinh `Button` động** vào `FlowLayoutPanel` (`TaoNutBan`).
- Màu theo trạng thái: Trống `#28A745`, Đang chơi `#DC3545`, Bảo trì `#6C757D` (bàn bảo trì bị vô hiệu hóa nút **Mở bàn**).
- `System.Windows.Forms.Timer` (1 giây) cập nhật **thời gian đã chơi** trên từng bàn và tiền giờ tạm tính của bàn đang chọn.
- Đồng hồ được **đồng bộ theo giờ SQL Server**: `GioBatDau` lưu bằng `GETDATE()`, nên app tính độ lệch giữa máy trạm và server lúc khởi động để thời gian hiển thị luôn chính xác.
- **Mở bàn**: transaction gồm `UPDATE BanBida ... WHERE TrangThai = N'Trống'` + `INSERT HoaDon (GioBatDau = GETDATE(), TrangThai = 0)`.
- **Chuyển bàn (nâng cao)**: transaction cập nhật `HoaDon.MaBan` và đảo trạng thái 2 bàn; bàn đích phải đang Trống.
- Chuột phải vào bàn: **Đặt / Kết thúc bảo trì**.

### 5.2. Gọi món – mô hình ngắt kết nối
- `ChiTietHoaDonDAL.GetByMaHD()` dùng `SqlDataAdapter.Fill()` nạp chi tiết vào `DataTable` (đặt khóa chính `MaHD + MaDV`, thêm cột tính toán `ThanhTien = SoLuong * DonGia`), hiển thị lên `DataGridView` với `AutoGenerateColumns = false`.
- **Thêm món**: `Rows.Find()` → có rồi thì **cộng dồn** `SoLuong`, chưa có thì `NewRow()`; đơn giá được chốt tại thời điểm gọi.
- **Giảm số lượng / Xóa món**: sửa hoặc `row.Delete()` trên DataTable.
- Mọi thay đổi được đẩy xuống CSDL bằng `SqlDataAdapter.Update()` với `InsertCommand / UpdateCommand / DeleteCommand` tự khai báo. Các lệnh này kèm điều kiện hóa đơn còn mở; nếu hóa đơn đã thanh toán thì adapter ném `DBConcurrencyException`, BUS gọi `RejectChanges()` và báo người dùng.
- **Kiểm tra tồn kho** (chỉ Đồ ăn, Đồ uống): số lượng khả dụng = `TonKho` − số lượng các bàn khác đang gọi mà chưa thanh toán (vì kho chỉ bị trừ khi thanh toán). Nếu vượt quá → cảnh báo và không thêm.

### 5.3. Tính tiền & thanh toán (frmThanhToan)
- Quy tắc tính giờ (chọn trong `App.config`, key `CheDoTinhGio`):
  - `Block15Phut` (mặc định): làm tròn **lên** theo block 15 phút, tối thiểu 15 phút. Ví dụ 5 phút → 15 phút; 16 phút → 30 phút; 61 phút → 75 phút.
  - `TheoPhut`: tính theo từng phút (phút lẻ làm tròn lên).
  - `TienGioChoi = SoPhut / 60 × GiaTheoGio`.
- Giảm giá: không giảm / theo % / theo số tiền (không vượt tổng tạm tính).
- `HoaDonDAL.ThanhToan()` – **SqlTransaction 4 bước**:
  1. `UPDATE HoaDon SET GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai = 1 WHERE MaHD = @MaHD AND TrangThai = 0` (chặn thanh toán 2 lần).
  2. Duyệt `ChiTietHoaDon`, trừ kho `TonKho = TonKho - SoLuong WHERE TonKho >= SoLuong`; **bỏ qua** `LoaiDV = N'Phụ kiện'`. Không đủ hàng → ném lỗi.
  3. `UPDATE BanBida SET TrangThai = N'Trống'`.
  4. `Commit()`; bất kỳ lỗi nào → `Rollback()` và thông báo an toàn.
- `GioKetThuc` là giờ SQL Server lấy **lúc mở hộp thoại xác nhận**, nhờ đó số tiền khách thấy trên phiếu khớp tuyệt đối với số tiền được lưu (nếu dùng `GETDATE()` lúc commit thì thời gian có thể nhích sang block 15 phút kế tiếp khi thu ngân để phiếu mở lâu).

### 5.4. Báo cáo & thống kê (frmStatistics)
Lọc theo **Từ ngày – Đến ngày** (có chọn nhanh: hôm nay, 7 ngày, 30 ngày, tháng này, tháng trước). Doanh thu chỉ tính hóa đơn **đã thanh toán**.

| Tab | Nội dung |
|---|---|
| Cơ cấu doanh thu | 4 thẻ KPI (tổng doanh thu, tiền giờ, tiền dịch vụ, số hóa đơn + tỷ trọng %), biểu đồ cột chồng *tiền giờ vs. dịch vụ* theo ngày, biểu đồ tròn doanh thu theo loại bàn, bảng chi tiết từng ngày (ngày không có khách hiển thị 0) |
| Hiệu suất bàn & khung giờ vàng | Số lượt, tổng giờ chơi, **tỷ lệ khai thác (%)** = giờ chơi / (số ngày × 16 giờ mở cửa), doanh thu từng bàn; biểu đồ số hóa đơn theo khung Sáng 08–12h / Chiều 12–18h / Tối 18–24h; dòng nhận xét tự động khung giờ đông nhất |
| Top dịch vụ & tồn kho | Top 5 dịch vụ bán chạy (số lượng, doanh thu) + biểu đồ thanh ngang; danh sách Đồ ăn/Đồ uống có `TonKho <= 10` **tô đỏ bằng `CellFormatting`** (hết hàng: đỏ đậm), nút **Xuất báo cáo nhập hàng (CSV)** – UTF-8 BOM, mở đúng tiếng Việt trong Excel, kèm số lượng đề xuất nhập |

### 5.5. Quản lý menu (frmQuanLyMenu)
Thêm / sửa / xóa / tìm kiếm dịch vụ, **nhập thêm hàng vào kho**. Không cho xóa dịch vụ đã phát sinh trong hóa đơn (giữ lịch sử doanh thu).

## 6. Hướng dẫn chạy

**Yêu cầu:** Visual Studio 2019/2022 (workload *.NET desktop development*), .NET Framework 4.8, SQL Server (Express/Developer/LocalDB) + SSMS.

1. Mở SSMS → mở `Database/ScriptDB.sql` → **Execute (F5)**. Script tự xóa và tạo lại CSDL `BilliardsDB`, nạp 12 bàn, 13 dịch vụ, khoảng 30 ngày hóa đơn lịch sử và 3 bàn đang chơi.
2. Mở `src/BilliardsClub.sln` bằng Visual Studio.
3. Sửa chuỗi kết nối trong `src/GUI/App.config` nếu cần:
   ```xml
   <add name="BilliardsDB" connectionString="Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True" ... />
   ```
   Ví dụ: `Data Source=.\SQLEXPRESS` hoặc `Data Source=(localdb)\MSSQLLocalDB`.
4. Chọn project **GUI** làm *Startup Project* (mặc định đã là GUI) → nhấn **F5**.

Kịch bản demo gợi ý: chọn bàn trống → Mở bàn → gọi Sting, thuê gậy → thử gọi quá tồn kho (Mì xào bò còn 3) → Chuyển bàn → Thanh toán (giảm 10%) → mở Báo cáo & Thống kê → xuất CSV nhập hàng.

## 7. Ảnh chụp màn hình

| | |
|---|---|
| Sơ đồ bàn trực quan | ![](docs/01_so_do_ban.png) |
| Gọi dịch vụ & DataGridView | ![](docs/02_goi_dich_vu.png) |
| Xác nhận thanh toán | ![](docs/03_thanh_toan.png) |
| Báo cáo doanh thu & hiệu suất bàn | ![](docs/04_bao_cao_doanh_thu.png) |
| Top dịch vụ & cảnh báo tồn kho | ![](docs/05_canh_bao_ton_kho.png) |

## 8. Kết luận

**Đã hoàn thành:** đầy đủ yêu cầu 2.1–2.3 và 3.1–3.3 của đề, kiến trúc 3-Tier, chức năng nâng cao chuyển bàn, quản lý menu/nhập kho, bảo trì bàn.

**Điểm nhấn kỹ thuật:** transaction cho mọi thao tác nhiều bước; câu lệnh UPDATE có điều kiện trạng thái để chống xung đột khi nhiều máy cùng thao tác; filtered unique index chặn mở trùng hóa đơn; tồn kho khả dụng tính cả phần các bàn khác đang gọi; đồng hồ đồng bộ theo SQL Server.

**Hướng phát triển:** đăng nhập & phân quyền (thu ngân / quản lý), in hóa đơn (PrintDocument), đặt bàn trước, bảng giá theo khung giờ (giờ vàng tự động), khách hàng thành viên tích điểm.
