/* =====================================================================
   BÀI 6.8 - HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ
   Script tạo CSDL BilliardsDB: 4 bảng, ràng buộc toàn vẹn, dữ liệu mẫu
   Chạy toàn bộ script bằng SSMS (F5). Script sẽ XÓA và TẠO LẠI CSDL.
   ===================================================================== */
USE master;
GO

IF DB_ID(N'BilliardsDB') IS NOT NULL
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO

CREATE DATABASE BilliardsDB;
GO

USE BilliardsDB;
GO

/* ---------------------------------------------------------------------
   1.1. Bảng BanBida - Danh sách bàn chơi
   --------------------------------------------------------------------- */
CREATE TABLE BanBida
(
    MaBan       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BanBida PRIMARY KEY,
    TenBan      NVARCHAR(50)  NOT NULL,
    LoaiBan     NVARCHAR(30)  NULL,
    GiaTheoGio  DECIMAL(18,2) NOT NULL CONSTRAINT CK_BanBida_GiaTheoGio CHECK (GiaTheoGio > 0),
    TrangThai   NVARCHAR(20)  NULL CONSTRAINT DF_BanBida_TrangThai DEFAULT N'Trống',
    CONSTRAINT CK_BanBida_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

/* ---------------------------------------------------------------------
   1.2. Bảng MenuDichVu - Đồ ăn, nước uống, phụ kiện
   LoaiDV = N'Phụ kiện' => KHÔNG trừ tồn kho khi thanh toán (đồ cho thuê)
   --------------------------------------------------------------------- */
CREATE TABLE MenuDichVu
(
    MaDV    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MenuDichVu PRIMARY KEY,
    TenDV   NVARCHAR(100) NOT NULL,
    LoaiDV  NVARCHAR(30)  NULL,
    DonGia  DECIMAL(18,2) NOT NULL CONSTRAINT CK_MenuDichVu_DonGia CHECK (DonGia >= 0),
    TonKho  INT NULL CONSTRAINT DF_MenuDichVu_TonKho DEFAULT 0,
    CONSTRAINT CK_MenuDichVu_TonKho CHECK (TonKho >= 0),
    CONSTRAINT CK_MenuDichVu_LoaiDV CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện'))
);
GO

/* ---------------------------------------------------------------------
   1.3. Bảng HoaDon - Hóa đơn tính tiền
   TrangThai: 0 = Chưa thanh toán (đang mở), 1 = Đã thanh toán
   --------------------------------------------------------------------- */
CREATE TABLE HoaDon
(
    MaHD        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_HoaDon PRIMARY KEY,
    MaBan       INT NULL CONSTRAINT FK_HoaDon_BanBida FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau   DATETIME NOT NULL,
    GioKetThuc  DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NULL CONSTRAINT DF_HoaDon_TienGioChoi DEFAULT 0,
    TienDichVu  DECIMAL(18,2) NULL CONSTRAINT DF_HoaDon_TienDichVu  DEFAULT 0,
    GiamGia     DECIMAL(18,2) NULL CONSTRAINT DF_HoaDon_GiamGia     DEFAULT 0,
    TrangThai   BIT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT 0,
    CONSTRAINT CK_HoaDon_ThoiGian CHECK (GioKetThuc IS NULL OR GioKetThuc >= GioBatDau),
    CONSTRAINT CK_HoaDon_SoTien   CHECK (TienGioChoi >= 0 AND TienDichVu >= 0 AND GiamGia >= 0)
);
GO

-- Mỗi bàn chỉ được có tối đa 1 hóa đơn đang mở (chống mở trùng khi 2 máy thao tác cùng lúc)
CREATE UNIQUE INDEX UX_HoaDon_BanDangMo ON HoaDon(MaBan) WHERE TrangThai = 0;
GO
-- Index phục vụ báo cáo theo khoảng thời gian
CREATE INDEX IX_HoaDon_GioKetThuc ON HoaDon(GioKetThuc) INCLUDE (MaBan, TienGioChoi, TienDichVu, GiamGia, TrangThai);
GO

/* ---------------------------------------------------------------------
   1.4. Bảng ChiTietHoaDon - Chi tiết dịch vụ gọi thêm
   DonGia: lưu đơn giá TẠI THỜI ĐIỂM GỌI MÓN
   --------------------------------------------------------------------- */
CREATE TABLE ChiTietHoaDon
(
    MaHD    INT NOT NULL CONSTRAINT FK_ChiTietHoaDon_HoaDon FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV    INT NOT NULL CONSTRAINT FK_ChiTietHoaDon_MenuDichVu FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong INT NOT NULL CONSTRAINT CK_ChiTietHoaDon_SoLuong CHECK (SoLuong > 0),
    DonGia  DECIMAL(18,2) NULL,
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

/* =====================================================================
   DỮ LIỆU MẪU
   ===================================================================== */
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Lỗ 05',          N'Pool (Lỗ)',     60000,  N'Bảo trì'),
(N'Bàn Lỗ 06',          N'Pool (Lỗ)',     60000,  N'Trống'),
(N'Bàn Carom 01',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 02',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 03',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Carom 04',       N'Carom (Phăng)', 80000,  N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker',       120000, N'Trống'),
(N'Bàn Snooker VIP 02', N'Snooker',       120000, N'Trống');
GO

INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting',       N'Đồ uống',  15000, 8),
(N'Bò húc (RedBull Thái)',     N'Đồ uống',  20000, 5),
(N'Trà xanh 0 độ',             N'Đồ uống',  12000, 45),
(N'Nước suối Aquafina',        N'Đồ uống',  10000, 60),
(N'Coca Cola lon',             N'Đồ uống',  15000, 40),
(N'Cà phê sữa đá',             N'Đồ uống',  20000, 30),
(N'Mì xào bò',                 N'Đồ ăn',    35000, 3),
(N'Mì tôm trứng',              N'Đồ ăn',    25000, 25),
(N'Khô bò xé',                 N'Đồ ăn',    30000, 9),
(N'Hướng dương',               N'Đồ ăn',    15000, 0),
(N'Thuê gậy Carbon Pro',       N'Phụ kiện', 30000, 12),
(N'Thuê găng tay bida',        N'Phụ kiện', 10000, 20),
(N'Phấn bida Master',          N'Phụ kiện', 5000,  50);
GO

/* ---------------------------------------------------------------------
   Sinh dữ liệu lịch sử 30 ngày gần nhất (hóa đơn ĐÃ THANH TOÁN)
   để phân hệ Báo cáo & Thống kê có dữ liệu ngay khi chạy thử.
   Tiền giờ tính theo block 15 phút (giống quy tắc trong ứng dụng).
   --------------------------------------------------------------------- */
SET NOCOUNT ON;
DECLARE @d INT = 30, @n INT, @i INT, @r INT, @Gio INT, @Phut INT, @SoMon INT;
DECLARE @MaBan INT, @Gia DECIMAL(18,2), @MaHD INT;
DECLARE @Bd DATETIME, @Kt DATETIME, @TienGio DECIMAL(18,2), @TienDV DECIMAL(18,2), @Giam DECIMAL(18,2);

WHILE @d >= 1
BEGIN
    SET @n = 5 + ABS(CHECKSUM(NEWID())) % 9;          -- 5..13 lượt khách / ngày
    SET @i = 0;
    WHILE @i < @n
    BEGIN
        SELECT TOP 1 @MaBan = MaBan, @Gia = GiaTheoGio
        FROM BanBida WHERE TrangThai <> N'Bảo trì' ORDER BY NEWID();

        -- Phân bố giờ mở bàn: sáng ít, chiều vừa, tối đông
        SET @r = ABS(CHECKSUM(NEWID())) % 100;
        SET @Gio = CASE WHEN @r < 15 THEN 8  + ABS(CHECKSUM(NEWID())) % 4
                        WHEN @r < 45 THEN 12 + ABS(CHECKSUM(NEWID())) % 6
                        ELSE              18 + ABS(CHECKSUM(NEWID())) % 5 END;
        SET @Bd   = DATEADD(MINUTE, ABS(CHECKSUM(NEWID())) % 60,
                    DATEADD(HOUR, @Gio, CAST(CAST(DATEADD(DAY, -@d, GETDATE()) AS DATE) AS DATETIME)));
        SET @Phut = 20 + ABS(CHECKSUM(NEWID())) % 160;  -- chơi 20..179 phút
        SET @Kt   = DATEADD(MINUTE, @Phut, @Bd);

        INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TrangThai) VALUES (@MaBan, @Bd, @Kt, 1);
        SET @MaHD = SCOPE_IDENTITY();

        -- 0..4 món gọi thêm
        SET @SoMon = ABS(CHECKSUM(NEWID())) % 5;
        INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
        SELECT TOP (@SoMon) @MaHD, MaDV, 1 + ABS(CHECKSUM(NEWID())) % 4, DonGia
        FROM MenuDichVu ORDER BY NEWID();

        SELECT @TienDV = ISNULL(SUM(SoLuong * DonGia), 0) FROM ChiTietHoaDon WHERE MaHD = @MaHD;
        SET @TienGio = ROUND(CEILING(@Phut / 15.0) * 15 / 60.0 * @Gia, 0);
        SET @Giam = CASE WHEN ABS(CHECKSUM(NEWID())) % 10 = 0 THEN ROUND((@TienGio + @TienDV) * 0.1, -3) ELSE 0 END;

        UPDATE HoaDon SET TienGioChoi = @TienGio, TienDichVu = @TienDV, GiamGia = @Giam WHERE MaHD = @MaHD;
        SET @i += 1;
    END
    SET @d -= 1;
END
GO

/* ---------------------------------------------------------------------
   3 bàn đang chơi (hóa đơn đang mở) để thấy ngay đồng hồ đếm giờ
   --------------------------------------------------------------------- */
DECLARE @MaHD INT;

INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (2, DATEADD(MINUTE, -25, GETDATE()), 0);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, 1, 2, 15000), (@MaHD, 11, 1, 30000);
UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = 2;

INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (8, DATEADD(MINUTE, -72, GETDATE()), 0);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, 3, 3, 12000), (@MaHD, 8, 1, 25000);
UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = 8;

INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (11, DATEADD(MINUTE, -131, GETDATE()), 0);
UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = 11;
GO

-- Kiểm tra nhanh
SELECT * FROM BanBida;
SELECT * FROM MenuDichVu;
SELECT COUNT(*) AS SoHoaDonMau FROM HoaDon;
GO
