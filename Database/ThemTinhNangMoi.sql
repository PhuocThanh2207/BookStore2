/* =====================================================================
   NANG CAP CSDL BOOKSTORE:
   - Orders.CancelReason: ly do huy don (khach hoac cua hang)
   - Reviews.IsHidden, AdminReply, RepliedAt: quan ly & phan hoi danh gia
   - Wishlists: danh sach sach yeu thich cua khach hang
   - AuditLogs: nhat ky thao tac quan tri
   - Bo sung 2 menu quan tri (reviews, audit) vao AdminMenus (tong 9 menu)
   Idempotent: chay lai nhieu lan an toan.
   ===================================================================== */
USE BOOKSTORE;
GO
SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.Orders', 'CancelReason') IS NULL
    ALTER TABLE dbo.Orders ADD CancelReason NVARCHAR(300) NULL;
GO

IF COL_LENGTH('dbo.Reviews', 'IsHidden') IS NULL
    ALTER TABLE dbo.Reviews ADD IsHidden BIT NOT NULL CONSTRAINT DF_Reviews_IsHidden DEFAULT 0;
GO
IF COL_LENGTH('dbo.Reviews', 'AdminReply') IS NULL
    ALTER TABLE dbo.Reviews ADD AdminReply NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.Reviews', 'RepliedAt') IS NULL
    ALTER TABLE dbo.Reviews ADD RepliedAt SMALLDATETIME NULL;
GO

IF OBJECT_ID('dbo.Wishlists', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Wishlists (
        Username VARCHAR(50)   NOT NULL,
        ID_P     BIGINT        NOT NULL,
        CreaDate SMALLDATETIME NOT NULL CONSTRAINT DF_Wishlists_Crea DEFAULT GETDATE(),
        CONSTRAINT PK_Wishlists PRIMARY KEY (Username, ID_P),
        CONSTRAINT FK_Wishlists_Accounts FOREIGN KEY (Username) REFERENCES dbo.Accounts(Username) ON DELETE CASCADE,
        CONSTRAINT FK_Wishlists_PageItems FOREIGN KEY (ID_P) REFERENCES dbo.PageItems(ID_P) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID('dbo.AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs (
        ID_AL    BIGINT        NOT NULL PRIMARY KEY,
        Username VARCHAR(50)   NOT NULL,
        Action   NVARCHAR(100) NOT NULL,
        Target   NVARCHAR(120) NULL,
        Detail   NVARCHAR(500) NULL,
        CreaDate SMALLDATETIME NOT NULL CONSTRAINT DF_AuditLogs_Crea DEFAULT GETDATE(),
        CONSTRAINT FK_AuditLogs_Accounts FOREIGN KEY (Username) REFERENCES dbo.Accounts(Username)
    );
END
GO

MERGE dbo.AdminMenus AS tgt
USING (VALUES
    ('reviews', N'Đánh giá', '~/admin/Reviews.aspx',   N'⭐', N'Xem, ẩn/hiện nhận xét spam và phản hồi đánh giá của khách', 8),
    ('audit',   N'Nhật ký',  '~/admin/AuditLogs.aspx', N'🧾', N'Theo dõi lịch sử thao tác quản trị (đơn, sách, tài khoản)', 9)
) AS src (Code, Title, Url, Icon, Description, SortOrder)
ON tgt.Code = src.Code
WHEN MATCHED THEN
    UPDATE SET Title = src.Title, Url = src.Url, Icon = src.Icon, Description = src.Description, SortOrder = src.SortOrder
WHEN NOT MATCHED THEN
    INSERT (Code, Title, Url, Icon, Description, SortOrder)
    VALUES (src.Code, src.Title, src.Url, src.Icon, src.Description, src.SortOrder);
GO

/* Cap 2 menu moi cho cac tai khoan quan tri dang co quyen toan bo hoac dang co quyen accounts */
INSERT INTO dbo.AccountMenuPermissions (Username, MenuCode, GrantedAt, GrantedBy)
SELECT a.Username, m.Code, GETDATE(), 'system'
FROM dbo.Accounts a
CROSS JOIN dbo.AdminMenus m
WHERE a.Permission = 1
  AND m.Code IN ('reviews', 'audit')
  AND EXISTS (SELECT 1 FROM dbo.AccountMenuPermissions p WHERE p.Username = a.Username AND p.MenuCode = 'accounts')
  AND NOT EXISTS (SELECT 1 FROM dbo.AccountMenuPermissions p2 WHERE p2.Username = a.Username AND p2.MenuCode = m.Code);
GO

SELECT 'AdminMenus' AS Bang, COUNT(*) AS SoDong FROM dbo.AdminMenus
UNION ALL SELECT 'Wishlists', COUNT(*) FROM dbo.Wishlists
UNION ALL SELECT 'AuditLogs', COUNT(*) FROM dbo.AuditLogs;
GO
