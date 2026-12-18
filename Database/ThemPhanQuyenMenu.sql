/* =====================================================================
   BO SUNG PHAN QUYEN TAI KHOAN DEN TUNG MENU QUAN TRI (/admin)
   - AdminMenus: danh sach 7 menu chuc nang trong khu quan tri
   - AccountMenuPermissions: bang noi quyen giua Accounts va AdminMenus
   Chay lai nhieu lan van an toan (idempotent).
   ===================================================================== */
USE BOOKSTORE;
GO
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.AdminMenus', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AdminMenus (
        Code        VARCHAR(30)   NOT NULL PRIMARY KEY,
        Title       NVARCHAR(100) NOT NULL,
        Url         VARCHAR(200)  NOT NULL,
        Icon        NVARCHAR(10)  NOT NULL,
        Description NVARCHAR(250) NULL,
        SortOrder   INT           NOT NULL CONSTRAINT DF_AdminMenus_SortOrder DEFAULT 1
    );
END
GO

IF OBJECT_ID('dbo.AccountMenuPermissions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AccountMenuPermissions (
        Username    VARCHAR(50)   NOT NULL,
        MenuCode    VARCHAR(30)   NOT NULL,
        GrantedAt   SMALLDATETIME NOT NULL CONSTRAINT DF_AMP_GrantedAt DEFAULT GETDATE(),
        GrantedBy   VARCHAR(50)   NULL,
        CONSTRAINT PK_AccountMenuPermissions PRIMARY KEY (Username, MenuCode),
        CONSTRAINT FK_AMP_Accounts FOREIGN KEY (Username) REFERENCES dbo.Accounts(Username) ON DELETE CASCADE,
        CONSTRAINT FK_AMP_AdminMenus FOREIGN KEY (MenuCode) REFERENCES dbo.AdminMenus(Code) ON DELETE CASCADE
    );
END
GO

/* Seed 7 menu quan tri */
MERGE dbo.AdminMenus AS tgt
USING (VALUES
    ('home',       N'Tổng quan',      '~/admin/Default.aspx',    N'🏠', N'Xem nhanh số lượng sách, danh mục và việc cần làm', 1),
    ('categories', N'Danh mục',       '~/admin/Categories.aspx', N'🗂', N'Thêm, sửa, xóa cấp học và lớp',                     2),
    ('books',      N'Sách',           '~/admin/Books.aspx',      N'📚', N'Quản lý danh sách sách, tồn kho, thêm và sửa sách', 3),
    ('orders',     N'Đơn hàng',       '~/admin/Orders.aspx',     N'📦', N'Xem, duyệt trạng thái và hủy đơn hàng',             4),
    ('accounts',   N'Tài khoản',      '~/admin/Accounts.aspx',   N'👥', N'Khóa/mở khóa, cấp quyền và phân quyền menu',        5),
    ('chat',       N'Chat với khách', '~/admin/Chat.aspx',       N'💬', N'Xem và trả lời tin nhắn hỗ trợ khách hàng',         6),
    ('dashboard',  N'Thống kê',       '~/admin/Dashboard.aspx',  N'📈', N'Xem biểu đồ doanh thu, KPI và top sách bán chạy',   7)
) AS src (Code, Title, Url, Icon, Description, SortOrder)
ON tgt.Code = src.Code
WHEN MATCHED THEN
    UPDATE SET Title = src.Title, Url = src.Url, Icon = src.Icon, Description = src.Description, SortOrder = src.SortOrder
WHEN NOT MATCHED THEN
    INSERT (Code, Title, Url, Icon, Description, SortOrder)
    VALUES (src.Code, src.Title, src.Url, src.Icon, src.Description, src.SortOrder);
GO

/* Cap du 7 menu cho moi tai khoan quan tri hien co (chua co dong quyen nao) */
INSERT INTO dbo.AccountMenuPermissions (Username, MenuCode, GrantedAt, GrantedBy)
SELECT a.Username, m.Code, GETDATE(), 'system'
FROM dbo.Accounts a
CROSS JOIN dbo.AdminMenus m
WHERE a.Permission = 1
  AND NOT EXISTS (
      SELECT 1 FROM dbo.AccountMenuPermissions p WHERE p.Username = a.Username
  );
GO

SELECT 'AdminMenus' AS Bang, COUNT(*) AS SoDong FROM dbo.AdminMenus
UNION ALL
SELECT 'AccountMenuPermissions', COUNT(*) FROM dbo.AccountMenuPermissions;
GO
