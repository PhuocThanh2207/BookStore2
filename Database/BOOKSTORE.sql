/* =========================================================
   CSDL BOOKSTORE - WEBSITE BAN SACH GIAO KHOA (BookStore2)
   10 bang. Ten bang/cot theo CSDL NEWS cua giao trinh (Accounts, Menus, PageItems).
   Khoa chinh KHONG tu tang: ID = Max + 1 trong code C# (theo giao trinh).
   Mat khau bam MD5 (chu hoa, 32 ky tu).
   Chay lai tu dau:  sqlcmd -S . -E -f 65001 -i BOOKSTORE.sql
   Tai khoan mau:    admin / 123456   ·   khach / 123456
   ========================================================= */
USE master;
GO
IF DB_ID('BOOKSTORE') IS NOT NULL
BEGIN
    ALTER DATABASE BOOKSTORE SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BOOKSTORE;
END
GO
CREATE DATABASE BOOKSTORE COLLATE Vietnamese_CI_AS;
GO
USE BOOKSTORE;
GO
SET NOCOUNT ON;
GO

/* 1. Accounts: nguoi dung (Permission 1 = quan tri, 0 = khach hang) */
CREATE TABLE Accounts (
    Username    VARCHAR(50)    NOT NULL PRIMARY KEY,
    Password    VARCHAR(50)    NOT NULL,
    Fullname    NVARCHAR(100)  NULL,
    Permission  TINYINT        NOT NULL CONSTRAINT DF_Accounts_Permission DEFAULT 0
                               CONSTRAINT CK_Accounts_Permission CHECK (Permission IN (0, 1)),
    Email       VARCHAR(100)   NOT NULL CONSTRAINT UQ_Accounts_Email UNIQUE,   -- can cho quen mat khau
    Lock        BIT            NOT NULL CONSTRAINT DF_Accounts_Lock DEFAULT 0,
    Phone       VARCHAR(15)    NULL,
    Address     NVARCHAR(200)  NULL,
    CreaDate    SMALLDATETIME  NOT NULL CONSTRAINT DF_Accounts_Crea DEFAULT GETDATE()
);
GO

/* 2. Menus: Parent = 0 la cap hoc, khac 0 la lop */
CREATE TABLE Menus (
    ID_MN   BIGINT         NOT NULL PRIMARY KEY,
    Parent  BIGINT         NOT NULL CONSTRAINT DF_Menus_Parent DEFAULT 0,
    Pos     TINYINT        NOT NULL CONSTRAINT DF_Menus_Pos DEFAULT 1,
    Lable   NVARCHAR(200)  NOT NULL,
    Hide    BIT            NOT NULL CONSTRAINT DF_Menus_Hide DEFAULT 0
);
GO

/* 3. PageItems: moi dong la 1 cuon sach */
CREATE TABLE PageItems (
    ID_P       BIGINT         NOT NULL PRIMARY KEY,
    ID_MN      BIGINT         NOT NULL FOREIGN KEY REFERENCES Menus(ID_MN),
    Title      NVARCHAR(200)  NOT NULL,
    Sumary     NVARCHAR(500)  NULL,     -- trich yeu
    Contents   NVARCHAR(MAX)  NULL,     -- mo ta HTML (trinh soan thao)
    Image      VARCHAR(100)   NULL,     -- ten file trong ~/uploads/iconpages/
    Author     NVARCHAR(200)  NULL,
    Publisher  NVARCHAR(200)  NULL,
    Price      DECIMAL(18,0)  NOT NULL CONSTRAINT CK_PageItems_Price CHECK (Price >= 0),
    Stock      INT            NOT NULL CONSTRAINT DF_PageItems_Stock DEFAULT 0
                              CONSTRAINT CK_PageItems_Stock CHECK (Stock >= 0),
    OrderKey   BIGINT         NOT NULL CONSTRAINT DF_PageItems_OrderKey DEFAULT 0,   -- so luot xem
    CreaDate   SMALLDATETIME  NOT NULL CONSTRAINT DF_PageItems_Crea DEFAULT GETDATE(),
    ModiDate   SMALLDATETIME  NULL,
    Hide       BIT            NOT NULL CONSTRAINT DF_PageItems_Hide DEFAULT 0
);
CREATE INDEX IX_PageItems_ID_MN ON PageItems(ID_MN);
GO

/* 4. Orders: Status 0 Cho xac nhan, 1 Da xac nhan, 2 Dang dong goi, 3 Dang giao, 4 Giao thanh cong, 5 Da huy
             PaymentMethod 0 COD, 1 VNPay  ·  PaymentStatus 0 Chua thanh toan, 1 Da thanh toan, 2 That bai */
CREATE TABLE Orders (
    ID_OD          BIGINT         NOT NULL PRIMARY KEY,
    Username       VARCHAR(50)    NOT NULL FOREIGN KEY REFERENCES Accounts(Username),
    Fullname       NVARCHAR(100)  NOT NULL,   -- nguoi nhan
    Phone          VARCHAR(15)    NOT NULL,
    Address        NVARCHAR(200)  NOT NULL,
    Note           NVARCHAR(500)  NULL,
    Total          DECIMAL(18,0)  NOT NULL CONSTRAINT CK_Orders_Total CHECK (Total >= 0),
    CreaDate       SMALLDATETIME  NOT NULL CONSTRAINT DF_Orders_Crea DEFAULT GETDATE(),
    Status         TINYINT        NOT NULL CONSTRAINT DF_Orders_Status DEFAULT 0
                                  CONSTRAINT CK_Orders_Status CHECK (Status BETWEEN 0 AND 5),
    PaymentMethod  TINYINT        NOT NULL CONSTRAINT DF_Orders_PayMethod DEFAULT 0
                                  CONSTRAINT CK_Orders_PayMethod CHECK (PaymentMethod IN (0, 1)),
    PaymentStatus  TINYINT        NOT NULL CONSTRAINT DF_Orders_PayStatus DEFAULT 0
                                  CONSTRAINT CK_Orders_PayStatus CHECK (PaymentStatus IN (0, 1, 2))
);
CREATE INDEX IX_Orders_Username ON Orders(Username);
CREATE INDEX IX_Orders_Status_CreaDate ON Orders(Status, CreaDate);
GO

/* 5. OrderDetails: chi tiet don (Price = gia luc dat) */
CREATE TABLE OrderDetails (
    ID_OD     BIGINT         NOT NULL FOREIGN KEY REFERENCES Orders(ID_OD),
    ID_P      BIGINT         NOT NULL FOREIGN KEY REFERENCES PageItems(ID_P),
    Quantity  INT            NOT NULL CONSTRAINT CK_OrderDetails_Quantity CHECK (Quantity > 0),
    Price     DECIMAL(18,0)  NOT NULL CONSTRAINT CK_OrderDetails_Price CHECK (Price >= 0),
    PRIMARY KEY (ID_OD, ID_P)
);
CREATE INDEX IX_OrderDetails_ID_P ON OrderDetails(ID_P);
GO

/* 6. Carts: gio hang cua khach da dang nhap */
CREATE TABLE Carts (
    Username  VARCHAR(50)    NOT NULL FOREIGN KEY REFERENCES Accounts(Username),
    ID_P      BIGINT         NOT NULL FOREIGN KEY REFERENCES PageItems(ID_P),
    Quantity  INT            NOT NULL CONSTRAINT CK_Carts_Quantity CHECK (Quantity BETWEEN 1 AND 999),
    CreaDate  SMALLDATETIME  NOT NULL CONSTRAINT DF_Carts_Crea DEFAULT GETDATE(),
    PRIMARY KEY (Username, ID_P)
);
GO

/* 7. Payments: moi lan VNPay tra ket qua. TxnRef duy nhat -> khong xu ly trung */
CREATE TABLE Payments (
    ID_PM         BIGINT         NOT NULL PRIMARY KEY,
    ID_OD         BIGINT         NOT NULL FOREIGN KEY REFERENCES Orders(ID_OD),
    Amount        DECIMAL(18,0)  NOT NULL,
    TxnRef        VARCHAR(50)    NOT NULL CONSTRAINT UQ_Payments_TxnRef UNIQUE,
    BankCode      VARCHAR(20)    NULL,
    ResponseCode  VARCHAR(10)    NULL,
    PayDate       DATETIME       NULL,
    RawData       NVARCHAR(MAX)  NULL,
    CreaDate      DATETIME       NOT NULL CONSTRAINT DF_Payments_Crea DEFAULT GETDATE()
);
CREATE INDEX IX_Payments_ID_OD ON Payments(ID_OD);
GO

/* 8. PasswordResets: ma OTP quen mat khau (luu dang bam, het han sau 10 phut, dung 1 lan) */
CREATE TABLE PasswordResets (
    ID_RS     BIGINT       NOT NULL PRIMARY KEY,
    Username  VARCHAR(50)  NOT NULL FOREIGN KEY REFERENCES Accounts(Username),
    OtpHash   VARCHAR(64)  NOT NULL,
    ExpireAt  DATETIME     NOT NULL,
    Used      BIT          NOT NULL CONSTRAINT DF_PasswordResets_Used DEFAULT 0,
    Attempts  TINYINT      NOT NULL CONSTRAINT DF_PasswordResets_Attempts DEFAULT 0,   -- so lan nhap sai (qua 5 -> huy ma)
    CreaDate  DATETIME     NOT NULL CONSTRAINT DF_PasswordResets_Crea DEFAULT GETDATE()
);
CREATE INDEX IX_PasswordResets_Username ON PasswordResets(Username, ID_RS);
GO

/* 9. ChatMessages: tin nhan tu van giua khach va admin */
CREATE TABLE ChatMessages (
    ID_TN      BIGINT          NOT NULL PRIMARY KEY,
    Username   VARCHAR(50)     NOT NULL FOREIGN KEY REFERENCES Accounts(Username),   -- khach hang
    AdminUser  VARCHAR(50)     NULL FOREIGN KEY REFERENCES Accounts(Username),       -- admin tra loi
    Contents   NVARCHAR(1000)  NOT NULL,
    FromAdmin  BIT             NOT NULL CONSTRAINT DF_Chat_FromAdmin DEFAULT 0,
    IsRead     BIT             NOT NULL CONSTRAINT DF_Chat_IsRead DEFAULT 0,
    CreaDate   DATETIME        NOT NULL CONSTRAINT DF_Chat_Crea DEFAULT GETDATE()
);
CREATE INDEX IX_ChatMessages_Username ON ChatMessages(Username, ID_TN);
GO

/* 10. Reviews: danh gia don hang, moi don 1 lan */
CREATE TABLE Reviews (
    ID_DG     BIGINT          NOT NULL PRIMARY KEY,
    ID_OD     BIGINT          NOT NULL CONSTRAINT UQ_Reviews_Order UNIQUE FOREIGN KEY REFERENCES Orders(ID_OD),
    Username  VARCHAR(50)     NOT NULL FOREIGN KEY REFERENCES Accounts(Username),
    Stars     TINYINT         NOT NULL CONSTRAINT CK_Reviews_Stars CHECK (Stars BETWEEN 1 AND 5),
    Contents  NVARCHAR(1000)  NULL,
    CreaDate  SMALLDATETIME   NOT NULL CONSTRAINT DF_Reviews_Crea DEFAULT GETDATE()
);
GO

/* =================== DU LIEU MAU =================== */

INSERT INTO Accounts (Username, Password, Fullname, Permission, Email, Lock, Phone, Address) VALUES
('admin',    CONVERT(VARCHAR(32), HASHBYTES('MD5', '123456'), 2), N'Quản trị viên',    1, 'admin@sgk.vn', 0, '0900000001', N'Cao Lãnh, Đồng Tháp'),
('khach',    CONVERT(VARCHAR(32), HASHBYTES('MD5', '123456'), 2), N'Nguyễn Văn Khách', 0, 'khach@sgk.vn', 0, '0900000002', N'Phường 1, TP Cao Lãnh, Đồng Tháp'),
('lanhuong', CONVERT(VARCHAR(32), HASHBYTES('MD5', '123456'), 2), N'Trần Lan Hương',   0, 'huong@sgk.vn', 0, '0900000003', N'Phường 3, TP Cao Lãnh, Đồng Tháp'),
('minhtuan', CONVERT(VARCHAR(32), HASHBYTES('MD5', '123456'), 2), N'Lê Minh Tuấn',     0, 'tuan@sgk.vn',  0, '0900000004', N'TP Sa Đéc, Đồng Tháp'),
('thuytien', CONVERT(VARCHAR(32), HASHBYTES('MD5', '123456'), 2), N'Phạm Thủy Tiên',   0, 'tien@sgk.vn',  0, '0900000005', N'Huyện Cao Lãnh, Đồng Tháp');
GO

/* Cap hoc (1..3) va lop 1..12 (ID_MN = 3 + lop); 16 = Sach tham khao (17..19) */
INSERT INTO Menus (ID_MN, Parent, Pos, Lable) VALUES
(1, 0, 1, N'Tiểu học'), (2, 0, 2, N'Trung học cơ sở'), (3, 0, 3, N'Trung học phổ thông'),
(4, 1, 1, N'Lớp 1'), (5, 1, 2, N'Lớp 2'), (6, 1, 3, N'Lớp 3'), (7, 1, 4, N'Lớp 4'), (8, 1, 5, N'Lớp 5'),
(9, 2, 1, N'Lớp 6'), (10, 2, 2, N'Lớp 7'), (11, 2, 3, N'Lớp 8'), (12, 2, 4, N'Lớp 9'),
(13, 3, 1, N'Lớp 10'), (14, 3, 2, N'Lớp 11'), (15, 3, 3, N'Lớp 12'),
(16, 0, 4, N'Sách tham khảo'),
(17, 16, 1, N'Truyện tranh'), (18, 16, 2, N'Truyện cổ tích'), (19, 16, 3, N'Sách giải bài tập');
GO

/* Sach: du bo SGK lop 1 -> 12 chuong trinh cu (125 cuon), nguon: DanhMucSGK.csv */
DECLARE @Sach TABLE (STT INT IDENTITY(1,1), Lop INT, MaMon INT, Ten NVARCHAR(200), Gia DECIMAL(18,0), Anh VARCHAR(100));
INSERT INTO @Sach (Lop, MaMon, Ten, Gia, Anh) VALUES
( 1,  1, N'Tiếng Việt 1 – Tập một', 10000, 'sgkgem_1_1t1.jpg'),
( 1,  1, N'Tiếng Việt 1 – Tập hai', 10000, 'sgkgem_1_1t2.jpg'),
( 1,  2, N'Toán 1',  9500, 'sgkuser_1_2.jpg'),
( 1,  4, N'Tự nhiên và Xã hội 1',  7500, 'sgkuser_1_4.jpg'),
( 1,  5, N'Đạo đức 1',  5000, 'sgkuser_1_5.jpg'),
( 2,  1, N'Tiếng Việt 2 – Tập một', 10500, 'sgkgem_2_1t1.jpg'),
( 2,  1, N'Tiếng Việt 2 – Tập hai', 10500, 'sgkgem_2_1t2.jpg'),
( 2,  2, N'Toán 2', 10500, 'sgkgem_2_2.jpg'),
( 2,  4, N'Tự nhiên và Xã hội 2',  8500, 'sgkgem_2_4.jpg'),
( 2,  5, N'Đạo đức 2',  5500, 'sgkai_2_5.jpg'),
( 3,  1, N'Tiếng Việt 3 – Tập một', 11500, 'sgkgem_3_1t1.jpg'),
( 3,  1, N'Tiếng Việt 3 – Tập hai', 11500, 'sgkgem_3_1t2.jpg'),
( 3,  2, N'Toán 3', 11000, 'sgkai_3_2.jpg'),
( 3,  4, N'Tự nhiên và Xã hội 3',  9000, 'sgkai_3_4.jpg'),
( 3,  5, N'Đạo đức 3',  6000, 'sgkai_3_5.jpg'),
( 3,  3, N'Tiếng Anh 3', 21000, 'sgkai_3_3.jpg'),
( 4,  1, N'Tiếng Việt 4 – Tập một', 12000, 'sgkgem_4_1t1.jpg'),
( 4,  1, N'Tiếng Việt 4 – Tập hai', 12000, 'sgkgem_4_1t2.jpg'),
( 4,  2, N'Toán 4', 12000, 'sgkai_4_2.jpg'),
( 4,  5, N'Đạo đức 4',  6500, 'sgkai_4_5.jpg'),
( 4,  3, N'Tiếng Anh 4', 22000, 'sgkai_4_3.jpg'),
( 4,  6, N'Khoa học 4', 12000, 'sgkai_4_6.jpg'),
( 4,  7, N'Lịch sử và Địa lí 4', 13000, 'sgkai_4_7.jpg'),
( 4,  9, N'Kĩ thuật 4',  7500, 'sgkai_4_9.jpg'),
( 5,  1, N'Tiếng Việt 5 – Tập một', 13000, 'sgkgem_5_1t1.jpg'),
( 5,  1, N'Tiếng Việt 5 – Tập hai', 13000, 'sgkgem_5_1t2.jpg'),
( 5,  2, N'Toán 5', 13000, 'sgkai_5_2.jpg'),
( 5,  5, N'Đạo đức 5',  7000, 'sgkai_5_5.jpg'),
( 5,  3, N'Tiếng Anh 5', 23000, 'sgkai_5_3.jpg'),
( 5,  6, N'Khoa học 5', 12500, 'sgkai_5_6.jpg'),
( 5,  7, N'Lịch sử và Địa lí 5', 13500, 'sgkai_5_7.jpg'),
( 5,  9, N'Kĩ thuật 5',  8000, 'sgkai_5_9.jpg'),
( 6, 13, N'Ngữ văn 6 – Tập một', 14500, 'sgkgem_6_13t1.jpg'),
( 6, 13, N'Ngữ văn 6 – Tập hai', 14500, 'sgkgem_6_13t2.jpg'),
( 6,  2, N'Toán 6 – Tập một', 13000, 'sgkgem_6_2t1.jpg'),
( 6,  2, N'Toán 6 – Tập hai', 13000, 'sgkgem_6_2t2.jpg'),
( 6, 17, N'Vật lí 6', 10000, 'sgkgem_6_17.jpg'),
( 6, 19, N'Sinh học 6', 14000, 'sgkgem_6_19.jpg'),
( 6, 20, N'Lịch sử 6', 11500, 'sgkgem_6_20.jpg'),
( 6, 21, N'Địa lí 6', 12500, 'sgkgem_6_21.jpg'),
( 6, 15, N'Giáo dục công dân 6',  7000, 'sgkgem_6_15.jpg'),
( 6,  3, N'Tiếng Anh 6', 20000, 'sgkgem_6_3.jpg'),
( 6,  9, N'Công nghệ 6 – Kinh tế gia đình', 11500, 'sgkgem_6_9.jpg'),
( 6, 10, N'Âm nhạc và Mĩ thuật 6', 12000, 'sgkgem_6_10.jpg'),
( 6,  8, N'Tin học 6 – Dành cho THCS Quyển 1', 20000, 'sgkai_6_8.jpg'),
( 7, 13, N'Ngữ văn 7 – Tập một', 15000, 'sgkgem_7_13t1.jpg'),
( 7, 13, N'Ngữ văn 7 – Tập hai', 15000, 'sgkgem_7_13t2.jpg'),
( 7,  2, N'Toán 7 – Tập một', 13500, 'sgkgem_7_2t1.jpg'),
( 7,  2, N'Toán 7 – Tập hai', 13500, 'sgkgem_7_2t2.jpg'),
( 7, 17, N'Vật lí 7', 10500, 'sgkgem_7_17.jpg'),
( 7, 19, N'Sinh học 7', 14500, 'sgkgem_7_19.jpg'),
( 7, 20, N'Lịch sử 7', 12000, 'sgkgem_7_20.jpg'),
( 7, 21, N'Địa lí 7', 13000, 'sgkgem_7_21.jpg'),
( 7, 15, N'Giáo dục công dân 7',  7500, 'sgkgem_7_15.jpg'),
( 7,  3, N'Tiếng Anh 7', 20500, 'sgkgem_7_3.jpg'),
( 7,  9, N'Công nghệ 7 – Nông nghiệp', 12000, 'sgkgem_7_9.jpg'),
( 7, 10, N'Âm nhạc và Mĩ thuật 7', 12500, 'sgkgem_7_10.jpg'),
( 7,  8, N'Tin học 7 – Dành cho THCS Quyển 2', 21000, 'sgkai_7_8.jpg'),
( 8, 13, N'Ngữ văn 8 – Tập một', 16000, 'sgkgem_8_13t1.jpg'),
( 8, 13, N'Ngữ văn 8 – Tập hai', 16000, 'sgkgem_8_13t2.jpg'),
( 8,  2, N'Toán 8 – Tập một', 14500, 'sgkgem_8_2t1.jpg'),
( 8,  2, N'Toán 8 – Tập hai', 14500, 'sgkgem_8_2t2.jpg'),
( 8, 17, N'Vật lí 8', 11000, 'sgkgem_8_17.jpg'),
( 8, 18, N'Hóa học 8', 13500, 'sgkgem_8_18.jpg'),
( 8, 19, N'Sinh học 8', 15500, 'sgkgem_8_19.jpg'),
( 8, 20, N'Lịch sử 8', 12500, 'sgkgem_8_20.jpg'),
( 8, 21, N'Địa lí 8', 13500, 'sgkgem_8_21.jpg'),
( 8, 15, N'Giáo dục công dân 8',  7500, 'sgkgem_8_15.jpg'),
( 8,  3, N'Tiếng Anh 8', 21500, 'sgkgem_8_3.jpg'),
( 8,  9, N'Công nghệ 8 – Công nghiệp', 12500, 'sgkgem_8_9.jpg'),
( 8, 10, N'Âm nhạc và Mĩ thuật 8', 13000, 'sgkgem_8_10.jpg'),
( 8,  8, N'Tin học 8 – Dành cho THCS Quyển 3', 21500, 'sgkai_8_8.jpg'),
( 9, 13, N'Ngữ văn 9 – Tập một', 16500, 'sgkgem_9_13t1.jpg'),
( 9, 13, N'Ngữ văn 9 – Tập hai', 16500, 'sgkgem_9_13t2.jpg'),
( 9,  2, N'Toán 9 – Tập một', 15000, 'sgkgem_9_2t1.jpg'),
( 9,  2, N'Toán 9 – Tập hai', 15000, 'sgkgem_9_2t2.jpg'),
( 9, 17, N'Vật lí 9', 11500, 'sgkgem_9_17.jpg'),
( 9, 18, N'Hóa học 9', 14000, 'sgkgem_9_18.jpg'),
( 9, 19, N'Sinh học 9', 16000, 'sgkgem_9_19.jpg'),
( 9, 20, N'Lịch sử 9', 13000, 'sgkgem_9_20.jpg'),
( 9, 21, N'Địa lí 9', 14000, 'sgkgem_9_21.jpg'),
( 9, 15, N'Giáo dục công dân 9',  8000, 'sgkgem_9_15.jpg'),
( 9,  3, N'Tiếng Anh 9', 22000, 'sgkgem_9_3.jpg'),
( 9,  9, N'Công nghệ 9 – Nấu ăn', 13000, 'sgkgem_9_9.jpg'),
( 9, 10, N'Âm nhạc và Mĩ thuật 9', 13500, 'sgkai_9_10.jpg'),
( 9,  8, N'Tin học 9 – Dành cho THCS Quyển 4', 22500, 'sgkai_9_8.jpg'),
(10, 13, N'Ngữ văn 10 – Tập một', 18000, 'sgkgem_10_13t1.jpg'),
(10, 13, N'Ngữ văn 10 – Tập hai', 18000, 'sgkgem_10_13t2.jpg'),
(10,  2, N'Đại số 10', 14500, 'sgkai_10_2.jpg'),
(10, 24, N'Hình học 10', 12000, 'sgkai_10_24.jpg'),
(10, 17, N'Vật lí 10', 17000, 'sgkai_10_17.jpg'),
(10, 18, N'Hóa học 10', 17500, 'sgkai_10_18.jpg'),
(10, 19, N'Sinh học 10', 15500, 'sgkai_10_19.jpg'),
(10, 20, N'Lịch sử 10', 16500, 'sgkgem_10_20.jpg'),
(10, 21, N'Địa lí 10', 17000, 'sgkgem_10_21.jpg'),
(10, 15, N'Giáo dục công dân 10',  9000, 'sgkai_10_15.jpg'),
(10,  3, N'Tiếng Anh 10', 27000, 'sgkai_10_3.jpg'),
(10,  8, N'Tin học 10', 15500, 'sgkgem_10_8.jpg'),
(10,  9, N'Công nghệ 10 – Nông, lâm, ngư nghiệp', 13000, 'sgkai_10_9.jpg'),
(11, 13, N'Ngữ văn 11 – Tập một', 18500, 'sgkai_11_13t1.jpg'),
(11, 13, N'Ngữ văn 11 – Tập hai', 18500, 'sgkai_11_13t2.jpg'),
(11,  2, N'Đại số và Giải tích 11', 15000, 'sgkai_11_2.jpg'),
(11, 24, N'Hình học 11', 12500, 'sgkai_11_24.jpg'),
(11, 17, N'Vật lí 11', 17500, 'sgkai_11_17.jpg'),
(11, 18, N'Hóa học 11', 18000, 'sgkai_11_18.jpg'),
(11, 19, N'Sinh học 11', 16000, 'sgkai_11_19.jpg'),
(11, 20, N'Lịch sử 11', 17000, 'sgkai_11_20.jpg'),
(11, 21, N'Địa lí 11', 17500, 'sgkai_11_21.jpg'),
(11, 15, N'Giáo dục công dân 11',  9500, 'sgkai_11_15.jpg'),
(11,  3, N'Tiếng Anh 11', 28000, 'sgkai_11_3.jpg'),
(11,  8, N'Tin học 11', 16000, 'sgkai_11_8.jpg'),
(11,  9, N'Công nghệ 11 – Công nghiệp', 13500, 'sgkai_11_9.jpg'),
(12, 13, N'Ngữ văn 12 – Tập một', 19000, 'sgkgem_12_13t1.jpg'),
(12, 13, N'Ngữ văn 12 – Tập hai', 19000, 'sgkgem_12_13t2.jpg'),
(12,  2, N'Giải tích 12', 15500, 'sgkgem_12_2.jpg'),
(12, 24, N'Hình học 12', 13000, 'sgkgem_12_24.jpg'),
(12, 17, N'Vật lí 12', 18000, 'sgkgem_12_17.jpg'),
(12, 18, N'Hóa học 12', 18500, 'sgkgem_12_18.jpg'),
(12, 19, N'Sinh học 12', 16500, 'sgkgem_12_19.jpg'),
(12, 20, N'Lịch sử 12', 17500, 'sgkgem_12_20.jpg'),
(12, 21, N'Địa lí 12', 18000, 'sgkgem_12_21.jpg'),
(12, 15, N'Giáo dục công dân 12', 10000, 'sgkgem_12_15.jpg'),
(12,  3, N'Tiếng Anh 12', 28500, 'sgkgem_12_3.jpg'),
(12,  8, N'Tin học 12', 16500, 'sgkgem_12_8.jpg'),
(12,  9, N'Công nghệ 12 – Kĩ thuật điện tử', 14000, 'sgkgem_12_9.jpg');

INSERT INTO PageItems (ID_P, ID_MN, Title, Sumary, Contents, Image, Author, Publisher, Price, Stock, OrderKey, CreaDate, ModiDate, Hide)
SELECT  s.STT,
        3 + s.Lop,
        s.Ten,
        N'Sách giáo khoa ' + s.Ten + N' – lớp ' + CAST(s.Lop AS NVARCHAR(5))
            + N', bộ sách theo chương trình cũ (trước cải cách 2018), bám sát chuẩn kiến thức kĩ năng.',
        N'<p><strong>Sách giáo khoa ' + s.Ten + N'</strong></p>'
            + N'<p>Bộ sách giáo khoa chương trình cũ do Nhà xuất bản Giáo dục phát hành. '
            + N'Mỗi bài gồm phần lí thuyết, ví dụ minh họa, câu hỏi và bài tập cuối bài.</p>'
            + N'<ul><li>Khổ sách: 17 x 24 cm</li><li>Bìa mềm</li><li>Phù hợp ôn tập, tham khảo, sưu tầm</li></ul>',
        s.Anh,
        N'Nhiều tác giả', N'NXB Giáo dục',
        s.Gia,
        CASE WHEN s.STT % 17 = 0 THEN 6 ELSE 30 + (s.Lop * 7 + s.MaMon + s.STT) % 70 END,   -- vai cuon sap het hang
        (s.Lop * 13 + s.MaMon * 7 + s.STT) % 200,
        DATEADD(DAY, -(5 + s.STT % 40), CAST(GETDATE() AS SMALLDATETIME)),
        NULL, 0
FROM @Sach s;
GO

/* Sach tham khao: truyen tranh, truyen co tich, sach giai bai tap (24 cuon, nguon: SachThamKhao.csv,
   bia tu ve bang TaoBiaThamKhao.py). Ngay tao gan nhat -> hien o muc "Sach moi" trang chu. */
DECLARE @TK TABLE (ID BIGINT, MaDM BIGINT, Ten NVARCHAR(200), Loai NVARCHAR(50), Gia DECIMAL(18,0), Anh VARCHAR(100), STT INT);
INSERT INTO @TK VALUES
(126, 17, N'Trạng Quỳnh – Tập 1: Trạng đi thi', N'Truyện tranh', 22000, 'tk_tranh_01.jpg', 0),
(127, 17, N'Trạng Quỳnh – Tập 2: Trạng xử kiện', N'Truyện tranh', 22000, 'tk_tranh_02.jpg', 1),
(128, 17, N'Lịch sử Việt Nam bằng tranh: Hai Bà Trưng', N'Truyện tranh', 28000, 'tk_tranh_03.jpg', 2),
(129, 17, N'Lịch sử Việt Nam bằng tranh: Ngô Quyền', N'Truyện tranh', 28000, 'tk_tranh_04.jpg', 3),
(130, 17, N'Lịch sử Việt Nam bằng tranh: Lý Thường Kiệt', N'Truyện tranh', 28000, 'tk_tranh_05.jpg', 4),
(131, 17, N'Khoa học vui: Vì sao trời mưa?', N'Truyện tranh', 25000, 'tk_tranh_06.jpg', 5),
(132, 17, N'Khoa học vui: Bí mật hệ Mặt Trời', N'Truyện tranh', 25000, 'tk_tranh_07.jpg', 6),
(133, 17, N'Ngụ ngôn Aesop bằng tranh', N'Truyện tranh', 32000, 'tk_tranh_08.jpg', 7),
(134, 18, N'Tấm Cám', N'Truyện cổ tích', 18000, 'tk_cotich_01.jpg', 8),
(135, 18, N'Sọ Dừa', N'Truyện cổ tích', 18000, 'tk_cotich_02.jpg', 9),
(136, 18, N'Thạch Sanh', N'Truyện cổ tích', 20000, 'tk_cotich_03.jpg', 10),
(137, 18, N'Cây khế', N'Truyện cổ tích', 16000, 'tk_cotich_04.jpg', 11),
(138, 18, N'Sự tích cây vú sữa', N'Truyện cổ tích', 16000, 'tk_cotich_05.jpg', 12),
(139, 18, N'Sơn Tinh – Thủy Tinh', N'Truyện cổ tích', 18000, 'tk_cotich_06.jpg', 13),
(140, 18, N'Thánh Gióng', N'Truyện cổ tích', 18000, 'tk_cotich_07.jpg', 14),
(141, 18, N'Sự tích trầu cau', N'Truyện cổ tích', 16000, 'tk_cotich_08.jpg', 15),
(142, 19, N'Giải bài tập Toán 3', N'Sách giải bài tập', 32000, 'tk_giai_01.jpg', 16),
(143, 19, N'Giải bài tập Tiếng Việt 5', N'Sách giải bài tập', 34000, 'tk_giai_02.jpg', 17),
(144, 19, N'Giải bài tập Toán 6', N'Sách giải bài tập', 38000, 'tk_giai_03.jpg', 18),
(145, 19, N'Giải bài tập Ngữ văn 7', N'Sách giải bài tập', 38000, 'tk_giai_04.jpg', 19),
(146, 19, N'Giải bài tập Vật lí 8', N'Sách giải bài tập', 36000, 'tk_giai_05.jpg', 20),
(147, 19, N'Giải bài tập Hóa học 9', N'Sách giải bài tập', 39000, 'tk_giai_06.jpg', 21),
(148, 19, N'Giải bài tập Toán 10', N'Sách giải bài tập', 42000, 'tk_giai_07.jpg', 22),
(149, 19, N'Giải bài tập Tiếng Anh 12', N'Sách giải bài tập', 45000, 'tk_giai_08.jpg', 23);

INSERT INTO PageItems (ID_P, ID_MN, Title, Sumary, Contents, Image, Author, Publisher, Price, Stock, OrderKey, CreaDate, ModiDate, Hide)
SELECT  t.ID, t.MaDM, t.Ten,
        t.Loai + N' “' + t.Ten + N'” – khổ 19 x 26 cm, in màu, giấy dày, phù hợp học sinh tiểu học và trung học.',
        N'<p><strong>' + t.Ten + N'</strong></p><p>' + t.Loai + N' do Nhà Sách SGK tuyển chọn. '
            + CASE WHEN t.MaDM = 19 THEN N'Lời giải chi tiết từng bài, bám sát sách giáo khoa, có phần mẹo ghi nhớ cuối chương.'
                   ELSE N'Tranh minh họa nhiều màu, chữ to dễ đọc, giúp bé yêu thích đọc sách.' END + N'</p>',
        t.Anh, N'Nhiều tác giả', N'Nhà Sách SGK tuyển chọn', t.Gia,
        40 + (t.STT * 13) % 60,
        (t.STT * 29) % 150,
        DATEADD(HOUR, -((t.STT % 8) * 3 + t.STT / 8), CAST(GETDATE() AS SMALLDATETIME)),   -- xen ke: tranh, co tich, giai, tranh...
        NULL, 0
FROM @TK t;
GO

/* Don hang mau: 60 don trong 60 ngay gan day, du trang thai va cach thanh toan (de thong ke) */
DECLARE @i INT = 1, @user VARCHAR(50), @st TINYINT, @pm TINYINT, @ps TINYINT, @n INT, @j INT, @book BIGINT, @d SMALLDATETIME;
DECLARE @soSach INT = (SELECT COUNT(*) FROM PageItems);
WHILE @i <= 60
BEGIN
    SET @user = CASE @i % 4 WHEN 0 THEN 'khach' WHEN 1 THEN 'lanhuong' WHEN 2 THEN 'minhtuan' ELSE 'thuytien' END;
    SET @st = CASE WHEN @i % 11 = 0 THEN 5 WHEN @i <= 45 THEN 4 ELSE @i % 4 END;
    SET @pm = CASE WHEN @i % 3 = 0 THEN 1 ELSE 0 END;                       -- 1/3 so don tra qua VNPay
    SET @ps = CASE WHEN @pm = 1 AND @st <> 5 THEN 1                         -- VNPay: da thanh toan
                   WHEN @pm = 0 AND @st = 4 THEN 1                          -- COD: thu tien khi giao xong
                   ELSE 0 END;
    SET @d = DATEADD(HOUR, (@i * 7) % 12 + 8, DATEADD(DAY, -(60 - @i), CAST(CAST(GETDATE() AS DATE) AS SMALLDATETIME)));

    INSERT INTO Orders (ID_OD, Username, Fullname, Phone, Address, Note, Total, CreaDate, Status, PaymentMethod, PaymentStatus)
    SELECT @i, Username, Fullname, Phone, Address, NULL, 0, @d, @st, @pm, @ps FROM Accounts WHERE Username = @user;

    SET @n = 1 + @i % 3; SET @j = 0;
    WHILE @j < @n
    BEGIN
        SET @book = 1 + (@i * 37 + @j * 53) % @soSach;
        IF NOT EXISTS (SELECT 1 FROM OrderDetails WHERE ID_OD = @i AND ID_P = @book)
            INSERT INTO OrderDetails (ID_OD, ID_P, Quantity, Price)
            SELECT @i, ID_P, 1 + (@i + @j) % 3, Price FROM PageItems WHERE ID_P = @book;
        SET @j = @j + 1;
    END
    UPDATE Orders SET Total = (SELECT SUM(Quantity * Price) FROM OrderDetails WHERE ID_OD = @i) WHERE ID_OD = @i;

    IF @pm = 1 AND @ps = 1
        INSERT INTO Payments (ID_PM, ID_OD, Amount, TxnRef, BankCode, ResponseCode, PayDate)
        SELECT (SELECT ISNULL(MAX(ID_PM), 0) + 1 FROM Payments), @i, Total,
               CONCAT(@i, '-', FORMAT(@d, 'yyyyMMddHHmm')), 'NCB', '00', DATEADD(MINUTE, 2, @d)
        FROM Orders WHERE ID_OD = @i;
    SET @i = @i + 1;
END
GO

/* Danh gia mau cho don da giao thanh cong */
INSERT INTO Reviews (ID_DG, ID_OD, Username, Stars, Contents, CreaDate)
SELECT ROW_NUMBER() OVER (ORDER BY ID_OD), ID_OD, Username,
       CASE ID_OD % 5 WHEN 0 THEN 4 WHEN 3 THEN 3 ELSE 5 END,
       CASE ID_OD % 3 WHEN 0 THEN N'Sách mới, đóng gói cẩn thận, giao nhanh.'
                      WHEN 1 THEN N'Đúng sách con cần, giá tốt. Sẽ ủng hộ tiếp!'
                      ELSE N'Giao hơi chậm nhưng sách đẹp.' END,
       DATEADD(DAY, 3, CreaDate)
FROM Orders WHERE Status = 4 AND ID_OD % 3 = 0;
GO

/* Tin nhan tu van mau */
INSERT INTO ChatMessages (ID_TN, Username, AdminUser, Contents, FromAdmin, IsRead, CreaDate) VALUES
(1, 'khach',    NULL,    N'Shop ơi, sách Toán 5 còn hàng không ạ?', 0, 1, DATEADD(MINUTE, -50, GETDATE())),
(2, 'khach',    'admin', N'Dạ còn ạ, bạn đặt hàng trên web là shop giao trong 2-3 ngày nhé.', 1, 1, DATEADD(MINUTE, -45, GETDATE())),
(3, 'lanhuong', NULL,    N'Cho mình hỏi có bán trọn bộ lớp 1 không?', 0, 0, DATEADD(MINUTE, -5, GETDATE()));
GO

/* >>> TRUYEN TRANH (sinh boi ThemTruyenTranh.py) */
/* Truyen tranh co anh bia that (189 cuon, nguon: TruyenTranh.csv). Chay lai nhieu lan van dung:
   sach da co (theo ten anh) thi bo qua. Ngay tao cu hon sach tham khao o tren de muc "Sach moi" van xen ke. */
DECLARE @TT TABLE (STT INT, Ten NVARCHAR(200), TacGia NVARCHAR(100), NXB NVARCHAR(100), Gia DECIMAL(18,0), Anh VARCHAR(100));
INSERT INTO @TT VALUES
(0, N'Thám tử lừng danh Conan – Tập 1', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_001.jpg'),
(1, N'Thám tử lừng danh Conan – Tập 2', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_002.jpg'),
(2, N'Thám tử lừng danh Conan – Tập 4', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_004.jpg'),
(3, N'Thám tử lừng danh Conan – Tập 6', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_006.jpg'),
(4, N'Thám tử lừng danh Conan – Tập 7', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_007.jpg'),
(5, N'Thám tử lừng danh Conan – Tập 28', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_028.jpg'),
(6, N'Thám tử lừng danh Conan – Tập 33', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_033.jpg'),
(7, N'Thám tử lừng danh Conan – Tập 34', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_034.jpg'),
(8, N'Thám tử lừng danh Conan – Tập 40', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_040.jpg'),
(9, N'Thám tử lừng danh Conan – Tập 42', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_042.jpg'),
(10, N'Thám tử lừng danh Conan – Tập 48', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_048.jpg'),
(11, N'Thám tử lừng danh Conan – Tập 51', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_051.jpg'),
(12, N'Thám tử lừng danh Conan – Tập 53', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_053.jpg'),
(13, N'Thám tử lừng danh Conan – Tập 59', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_059.jpg'),
(14, N'Thám tử lừng danh Conan – Tập 60', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_060.jpg'),
(15, N'Thám tử lừng danh Conan – Tập 61', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_061.jpg'),
(16, N'Thám tử lừng danh Conan – Tập 63', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_063.jpg'),
(17, N'Thám tử lừng danh Conan – Tập 65', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_065.jpg'),
(18, N'Thám tử lừng danh Conan – Tập 66', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_066.jpg'),
(19, N'Thám tử lừng danh Conan – Tập 69', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_069.jpg'),
(20, N'Thám tử lừng danh Conan – Tập 76', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_076.jpg'),
(21, N'Thám tử lừng danh Conan – Tập 77', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_077.jpg'),
(22, N'Thám tử lừng danh Conan – Tập 79', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_079.jpg'),
(23, N'Thám tử lừng danh Conan – Tập 80', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_080.jpg'),
(24, N'Thám tử lừng danh Conan – Tập 88', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_088.jpg'),
(25, N'Thám tử lừng danh Conan – Tập 89', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_089.jpg'),
(26, N'Thám tử lừng danh Conan – Tập 94', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_094.jpg'),
(27, N'Thám tử lừng danh Conan – Tập 95', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_095.jpg'),
(28, N'Thám tử lừng danh Conan – Tập 96', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_096.jpg'),
(29, N'Thám tử lừng danh Conan – Tập 97', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_097.jpg'),
(30, N'Thám tử lừng danh Conan – Tập 98', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_098.jpg'),
(31, N'Thám tử lừng danh Conan – Tập 103', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_103.jpg'),
(32, N'Thám tử lừng danh Conan – Tập 105', N'Gosho Aoyama', N'NXB Kim Đồng', 25000, 'tt_conan_105.jpg'),
(33, N'Dragon Ball – Tập 1', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_001.jpg'),
(34, N'Dragon Ball – Tập 2', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_002.jpg'),
(35, N'Dragon Ball – Tập 3', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_003.jpg'),
(36, N'Dragon Ball – Tập 4', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_004.jpg'),
(37, N'Dragon Ball – Tập 5', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_005.jpg'),
(38, N'Dragon Ball – Tập 6', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_006.jpg'),
(39, N'Dragon Ball – Tập 7', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_007.jpg'),
(40, N'Dragon Ball – Tập 8', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_008.jpg'),
(41, N'Dragon Ball – Tập 9', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_009.jpg'),
(42, N'Dragon Ball – Tập 13', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_013.jpg'),
(43, N'Dragon Ball – Tập 14', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_014.jpg'),
(44, N'Dragon Ball – Tập 16', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_016.jpg'),
(45, N'Dragon Ball – Tập 17', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_017.jpg'),
(46, N'Dragon Ball – Tập 19', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_019.jpg'),
(47, N'Dragon Ball – Tập 21', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_021.jpg'),
(48, N'Dragon Ball – Tập 22', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_022.jpg'),
(49, N'Dragon Ball – Tập 23', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_023.jpg'),
(50, N'Dragon Ball – Tập 24', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_024.jpg'),
(51, N'Dragon Ball – Tập 25', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_025.jpg'),
(52, N'Dragon Ball – Tập 26', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_026.jpg'),
(53, N'Dragon Ball – Tập 27', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_027.jpg'),
(54, N'Dragon Ball – Tập 28', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_028.jpg'),
(55, N'Dragon Ball – Tập 31', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_031.jpg'),
(56, N'Dragon Ball – Tập 33', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_033.jpg'),
(57, N'Dragon Ball – Tập 36', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_036.jpg'),
(58, N'Dragon Ball – Tập 37', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_037.jpg'),
(59, N'Dragon Ball – Tập 39', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_039.jpg'),
(60, N'Dragon Ball – Tập 40', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_040.jpg'),
(61, N'Dragon Ball – Tập 41', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_041.jpg'),
(62, N'Dragon Ball – Tập 42', N'Akira Toriyama', N'NXB Kim Đồng', 25000, 'tt_db_042.jpg'),
(63, N'Doraemon – Tập 1', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_001.jpg'),
(64, N'Doraemon – Tập 2', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_002.jpg'),
(65, N'Doraemon – Tập 3', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_003.jpg'),
(66, N'Doraemon – Tập 4', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_004.jpg'),
(67, N'Doraemon – Tập 5', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_005.jpg'),
(68, N'Doraemon – Tập 6', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_006.jpg'),
(69, N'Doraemon – Tập 9', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_009.jpg'),
(70, N'Doraemon – Tập 16', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_016.jpg'),
(71, N'Doraemon – Tập 19', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_019.jpg'),
(72, N'Doraemon – Tập 25', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_025.jpg'),
(73, N'Doraemon – Tập 27', N'Fujiko F. Fujio', N'NXB Kim Đồng', 22000, 'tt_dora_027.jpg'),
(74, N'Chú thuật hồi chiến – Tập 1', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_001.jpg'),
(75, N'Chú thuật hồi chiến – Tập 2', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_002.jpg'),
(76, N'Chú thuật hồi chiến – Tập 4', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_004.jpg'),
(77, N'Chú thuật hồi chiến – Tập 5', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_005.jpg'),
(78, N'Chú thuật hồi chiến – Tập 6', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_006.jpg'),
(79, N'Chú thuật hồi chiến – Tập 7', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_007.jpg'),
(80, N'Chú thuật hồi chiến – Tập 8', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_008.jpg'),
(81, N'Chú thuật hồi chiến – Tập 9', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_009.jpg'),
(82, N'Chú thuật hồi chiến – Tập 11', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_011.jpg'),
(83, N'Chú thuật hồi chiến – Tập 12', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_012.jpg'),
(84, N'Chú thuật hồi chiến – Tập 13', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_013.jpg'),
(85, N'Chú thuật hồi chiến – Tập 14', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_014.jpg'),
(86, N'Chú thuật hồi chiến – Tập 15', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_015.jpg'),
(87, N'Chú thuật hồi chiến – Tập 16', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_016.jpg'),
(88, N'Chú thuật hồi chiến – Tập 18', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_018.jpg'),
(89, N'Chú thuật hồi chiến – Tập 20', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_020.jpg'),
(90, N'Chú thuật hồi chiến – Tập 21', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_021.jpg'),
(91, N'Chú thuật hồi chiến – Tập 22', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_022.jpg'),
(92, N'Chú thuật hồi chiến – Tập 23', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_023.jpg'),
(93, N'Chú thuật hồi chiến – Tập 24', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_024.jpg'),
(94, N'Chú thuật hồi chiến – Tập 25', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_025.jpg'),
(95, N'Chú thuật hồi chiến – Tập 26', N'Gege Akutami', N'NXB Kim Đồng', 30000, 'tt_jjk_026.jpg'),
(96, N'Thanh gươm diệt quỷ – Tập 1', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_001.jpg'),
(97, N'Thanh gươm diệt quỷ – Tập 2', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_002.jpg'),
(98, N'Thanh gươm diệt quỷ – Tập 3', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_003.jpg'),
(99, N'Thanh gươm diệt quỷ – Tập 4', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_004.jpg'),
(100, N'Thanh gươm diệt quỷ – Tập 5', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_005.jpg'),
(101, N'Thanh gươm diệt quỷ – Tập 6', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_006.jpg'),
(102, N'Thanh gươm diệt quỷ – Tập 7', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_007.jpg'),
(103, N'Thanh gươm diệt quỷ – Tập 8', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_008.jpg'),
(104, N'Thanh gươm diệt quỷ – Tập 9', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_009.jpg'),
(105, N'Thanh gươm diệt quỷ – Tập 10', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_010.jpg'),
(106, N'Thanh gươm diệt quỷ – Tập 11', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_011.jpg'),
(107, N'Thanh gươm diệt quỷ – Tập 12', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_012.jpg'),
(108, N'Thanh gươm diệt quỷ – Tập 13', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_013.jpg'),
(109, N'Thanh gươm diệt quỷ – Tập 14', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_014.jpg'),
(110, N'Thanh gươm diệt quỷ – Tập 15', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_015.jpg'),
(111, N'Thanh gươm diệt quỷ – Tập 16', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_016.jpg'),
(112, N'Thanh gươm diệt quỷ – Tập 17', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_017.jpg'),
(113, N'Thanh gươm diệt quỷ – Tập 18', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_018.jpg'),
(114, N'Thanh gươm diệt quỷ – Tập 19', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_019.jpg'),
(115, N'Thanh gươm diệt quỷ – Tập 20', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_020.jpg'),
(116, N'Thanh gươm diệt quỷ – Tập 21', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_021.jpg'),
(117, N'Thanh gươm diệt quỷ – Tập 22', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_022.jpg'),
(118, N'Thanh gươm diệt quỷ – Tập 23', N'Koyoharu Gotouge', N'NXB Kim Đồng', 25000, 'tt_kny_023.jpg'),
(119, N'Naruto – Tập 1', N'Masashi Kishimoto', N'NXB Kim Đồng', 25000, 'tt_naruto_001.jpg'),
(120, N'One Piece – Tập 1', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_001.jpg'),
(121, N'One Piece Party – Tập 2', N'Eiichiro Oda', N'NXB Kim Đồng', 30000, 'tt_op_002.jpg'),
(122, N'One Piece Party – Tập 3', N'Eiichiro Oda', N'NXB Kim Đồng', 30000, 'tt_op_003.jpg'),
(123, N'One Piece Party – Tập 4', N'Eiichiro Oda', N'NXB Kim Đồng', 30000, 'tt_op_004.jpg'),
(124, N'One Piece Party – Tập 5', N'Eiichiro Oda', N'NXB Kim Đồng', 30000, 'tt_op_005.jpg'),
(125, N'One Piece – Tập 6', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_006.jpg'),
(126, N'One Piece – Tập 13', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_013.jpg'),
(127, N'One Piece – Tập 14', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_014.jpg'),
(128, N'One Piece – Tập 18', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_018.jpg'),
(129, N'One Piece – Tập 22', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_022.jpg'),
(130, N'One Piece – Tập 23', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_023.jpg'),
(131, N'One Piece – Tập 25', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_025.jpg'),
(132, N'One Piece – Tập 26', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_026.jpg'),
(133, N'One Piece – Tập 27', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_027.jpg'),
(134, N'One Piece – Tập 34', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_034.jpg'),
(135, N'One Piece – Tập 42', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_042.jpg'),
(136, N'One Piece – Tập 54', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_054.jpg'),
(137, N'One Piece – Tập 57', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_057.jpg'),
(138, N'One Piece – Tập 79', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_079.jpg'),
(139, N'One Piece – Tập 82', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_082.jpg'),
(140, N'One Piece – Tập 94', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_094.jpg'),
(141, N'One Piece – Tập 101', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_101.jpg'),
(142, N'One Piece – Tập 102', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_102.jpg'),
(143, N'One Piece – Tập 103', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_103.jpg'),
(144, N'One Piece – Tập 106', N'Eiichiro Oda', N'NXB Kim Đồng', 25000, 'tt_op_106.jpg'),
(145, N'Shin – Cậu bé bút chì – Tập 1', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_001.jpg'),
(146, N'Shin – Cậu bé bút chì – Tập 2', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_002.jpg'),
(147, N'Shin – Cậu bé bút chì – Tập 3', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_003.jpg'),
(148, N'Shin – Cậu bé bút chì – Tập 4', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_004.jpg'),
(149, N'Shin – Cậu bé bút chì – Tập 5', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_005.jpg'),
(150, N'Shin – Cậu bé bút chì – Tập 6', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_006.jpg'),
(151, N'Shin – Cậu bé bút chì – Tập 8', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_008.jpg'),
(152, N'Shin – Cậu bé bút chì – Tập 11', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_011.jpg'),
(153, N'Shin – Cậu bé bút chì – Tập 12', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_012.jpg'),
(154, N'Shin – Cậu bé bút chì – Tập 13', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_013.jpg'),
(155, N'Shin – Cậu bé bút chì – Tập 14', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_014.jpg'),
(156, N'Shin – Cậu bé bút chì – Tập 15', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_015.jpg'),
(157, N'Shin – Cậu bé bút chì – Tập 16', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_016.jpg'),
(158, N'Shin – Cậu bé bút chì – Tập 17', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_017.jpg'),
(159, N'Shin – Cậu bé bút chì – Tập 18', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_018.jpg'),
(160, N'Shin – Cậu bé bút chì – Tập 19', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_019.jpg'),
(161, N'Shin – Cậu bé bút chì – Tập 20', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_020.jpg'),
(162, N'Shin – Cậu bé bút chì – Tập 21', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_021.jpg'),
(163, N'Shin – Cậu bé bút chì – Tập 23', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_023.jpg'),
(164, N'Shin – Cậu bé bút chì – Tập 24', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_024.jpg'),
(165, N'Shin – Cậu bé bút chì – Tập 25', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_025.jpg'),
(166, N'Shin – Cậu bé bút chì – Tập 27', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_027.jpg'),
(167, N'Shin – Cậu bé bút chì – Tập 28', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_028.jpg'),
(168, N'Shin – Cậu bé bút chì – Tập 29', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_029.jpg'),
(169, N'Shin – Cậu bé bút chì – Tập 30', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_030.jpg'),
(170, N'Shin – Cậu bé bút chì – Tập 31', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_031.jpg'),
(171, N'Shin – Cậu bé bút chì – Tập 32', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_032.jpg'),
(172, N'Shin – Cậu bé bút chì – Tập 33', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_033.jpg'),
(173, N'Shin – Cậu bé bút chì – Tập 34', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_034.jpg'),
(174, N'Shin – Cậu bé bút chì – Tập 35', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_035.jpg'),
(175, N'Shin – Cậu bé bút chì – Tập 36', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_036.jpg'),
(176, N'Shin – Cậu bé bút chì – Tập 37', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_037.jpg'),
(177, N'Shin – Cậu bé bút chì – Tập 38', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_038.jpg'),
(178, N'Shin – Cậu bé bút chì – Tập 39', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_039.jpg'),
(179, N'Shin – Cậu bé bút chì – Tập 40', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_040.jpg'),
(180, N'Shin – Cậu bé bút chì – Tập 41', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_041.jpg'),
(181, N'Shin – Cậu bé bút chì – Tập 42', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_042.jpg'),
(182, N'Shin – Cậu bé bút chì – Tập 44', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_044.jpg'),
(183, N'Shin – Cậu bé bút chì – Tập 45', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_045.jpg'),
(184, N'Shin – Cậu bé bút chì – Tập 47', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_047.jpg'),
(185, N'Shin – Cậu bé bút chì – Tập 48', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_048.jpg'),
(186, N'Shin – Cậu bé bút chì – Tập 49', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_049.jpg'),
(187, N'Shin – Cậu bé bút chì – Tập 50', N'Yoshito Usui', N'NXB Kim Đồng', 22000, 'tt_shin_050.jpg'),
(188, N'Thần đồng Đất Việt – Tập 17: Trận chiến gia tài', N'Lê Linh', N'Phan Thị', 20000, 'tt_thandong_017.jpg');

DECLARE @base BIGINT = (SELECT ISNULL(MAX(ID_P), 0) FROM PageItems);
INSERT INTO PageItems (ID_P, ID_MN, Title, Sumary, Contents, Image, Author, Publisher, Price, Stock, OrderKey, CreaDate, ModiDate, Hide)
SELECT  @base + ROW_NUMBER() OVER (ORDER BY t.STT), 17, t.Ten,
        N'Truyện tranh “' + t.Ten + N'” – tác giả ' + t.TacGia + N', ' + t.NXB + N' phát hành, khổ 11,3 x 17,6 cm.',
        N'<p><strong>' + t.Ten + N'</strong></p><p>Tác giả: ' + t.TacGia + N'. Nhà xuất bản: ' + t.NXB + N'.</p>',
        t.Anh, t.TacGia, t.NXB, t.Gia,
        15 + (t.STT * 37) % 90,
        (t.STT * 53) % 400,
        DATEADD(DAY, -(2 + t.STT % 60), CAST(GETDATE() AS SMALLDATETIME)),
        NULL, 0
FROM @TT t
WHERE NOT EXISTS (SELECT 1 FROM PageItems p WHERE p.Image = t.Anh);
GO
/* <<< TRUYEN TRANH */

/* 11. AdminMenus & 12. AccountMenuPermissions: phan quyen tai khoan den tung menu quan tri */
CREATE TABLE AdminMenus (
    Code        VARCHAR(30)   NOT NULL PRIMARY KEY,
    Title       NVARCHAR(100) NOT NULL,
    Url         VARCHAR(200)  NOT NULL,
    Icon        NVARCHAR(10)  NOT NULL,
    Description NVARCHAR(250) NULL,
    SortOrder   INT           NOT NULL CONSTRAINT DF_AdminMenus_SortOrder DEFAULT 1
);
GO

CREATE TABLE AccountMenuPermissions (
    Username    VARCHAR(50)   NOT NULL,
    MenuCode    VARCHAR(30)   NOT NULL,
    GrantedAt   SMALLDATETIME NOT NULL CONSTRAINT DF_AMP_GrantedAt DEFAULT GETDATE(),
    GrantedBy   VARCHAR(50)   NULL,
    CONSTRAINT PK_AccountMenuPermissions PRIMARY KEY (Username, MenuCode),
    CONSTRAINT FK_AMP_Accounts FOREIGN KEY (Username) REFERENCES Accounts(Username) ON DELETE CASCADE,
    CONSTRAINT FK_AMP_AdminMenus FOREIGN KEY (MenuCode) REFERENCES AdminMenus(Code) ON DELETE CASCADE
);
GO

INSERT INTO AdminMenus (Code, Title, Url, Icon, Description, SortOrder) VALUES
('home',       N'Tổng quan',      '~/admin/Default.aspx',    N'🏠', N'Xem nhanh số lượng sách, danh mục và việc cần làm', 1),
('categories', N'Danh mục',       '~/admin/Categories.aspx', N'🗂', N'Thêm, sửa, xóa cấp học và lớp',                     2),
('books',      N'Sách',           '~/admin/Books.aspx',      N'📚', N'Quản lý danh sách sách, tồn kho, thêm và sửa sách', 3),
('orders',     N'Đơn hàng',       '~/admin/Orders.aspx',     N'📦', N'Xem, duyệt trạng thái và hủy đơn hàng',             4),
('accounts',   N'Tài khoản',      '~/admin/Accounts.aspx',   N'👥', N'Khóa/mở khóa, cấp quyền và phân quyền menu',        5),
('chat',       N'Chat với khách', '~/admin/Chat.aspx',       N'💬', N'Xem và trả lời tin nhắn hỗ trợ khách hàng',         6),
('dashboard',  N'Thống kê',       '~/admin/Dashboard.aspx',  N'📈', N'Xem biểu đồ doanh thu, KPI và top sách bán chạy',   7),
('reviews',    N'Đánh giá',       '~/admin/Reviews.aspx',    N'⭐', N'Xem, ẩn/hiện nhận xét spam và phản hồi đánh giá',    8),
('audit',      N'Nhật ký',        '~/admin/AuditLogs.aspx',  N'🧾', N'Theo dõi lịch sử thao tác quản trị hệ thống',       9);
GO

ALTER TABLE Orders ADD CancelReason NVARCHAR(300) NULL;
ALTER TABLE Reviews ADD IsHidden BIT NOT NULL CONSTRAINT DF_Reviews_IsHidden DEFAULT 0,
                        AdminReply NVARCHAR(500) NULL,
                        RepliedAt SMALLDATETIME NULL;
GO

CREATE TABLE Wishlists (
    Username VARCHAR(50)   NOT NULL,
    ID_P     BIGINT        NOT NULL,
    CreaDate SMALLDATETIME NOT NULL CONSTRAINT DF_Wishlists_Crea DEFAULT GETDATE(),
    CONSTRAINT PK_Wishlists PRIMARY KEY (Username, ID_P),
    CONSTRAINT FK_Wishlists_Accounts FOREIGN KEY (Username) REFERENCES Accounts(Username) ON DELETE CASCADE,
    CONSTRAINT FK_Wishlists_PageItems FOREIGN KEY (ID_P) REFERENCES PageItems(ID_P) ON DELETE CASCADE
);
GO

CREATE TABLE AuditLogs (
    ID_AL    BIGINT        NOT NULL PRIMARY KEY,
    Username VARCHAR(50)   NOT NULL,
    Action   NVARCHAR(100) NOT NULL,
    Target   NVARCHAR(120) NULL,
    Detail   NVARCHAR(500) NULL,
    CreaDate SMALLDATETIME NOT NULL CONSTRAINT DF_AuditLogs_Crea DEFAULT GETDATE(),
    CONSTRAINT FK_AuditLogs_Accounts FOREIGN KEY (Username) REFERENCES Accounts(Username)
);
GO

INSERT INTO AccountMenuPermissions (Username, MenuCode, GrantedAt, GrantedBy)
SELECT a.Username, m.Code, GETDATE(), 'system'
FROM Accounts a
CROSS JOIN AdminMenus m
WHERE a.Permission = 1;
GO

SELECT 'Accounts' AS Bang, COUNT(*) AS SoDong FROM Accounts
UNION ALL SELECT 'Menus', COUNT(*) FROM Menus
UNION ALL SELECT 'PageItems', COUNT(*) FROM PageItems
UNION ALL SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL SELECT 'OrderDetails', COUNT(*) FROM OrderDetails
UNION ALL SELECT 'Carts', COUNT(*) FROM Carts
UNION ALL SELECT 'Payments', COUNT(*) FROM Payments
UNION ALL SELECT 'PasswordResets', COUNT(*) FROM PasswordResets
UNION ALL SELECT 'ChatMessages', COUNT(*) FROM ChatMessages
UNION ALL SELECT 'Reviews', COUNT(*) FROM Reviews
UNION ALL SELECT 'AdminMenus', COUNT(*) FROM AdminMenus
UNION ALL SELECT 'AccountMenuPermissions', COUNT(*) FROM AccountMenuPermissions;
GO
