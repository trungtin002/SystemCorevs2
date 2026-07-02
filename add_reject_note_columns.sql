-- Thêm 3 cột lý do từ chối vào bảng Asset
-- Chạy script này trên SQL Server để đồng bộ với model C#
-- null = chưa từ chối, có giá trị = lý do từ chối

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Asset' AND COLUMN_NAME = 'PMRejectNote'
)
BEGIN
    ALTER TABLE [Asset] ADD [PMRejectNote] NVARCHAR(500) NULL;
    PRINT 'Đã thêm cột PMRejectNote';
END
ELSE
    PRINT 'Cột PMRejectNote đã tồn tại';

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Asset' AND COLUMN_NAME = 'OwnerRejectNote'
)
BEGIN
    ALTER TABLE [Asset] ADD [OwnerRejectNote] NVARCHAR(500) NULL;
    PRINT 'Đã thêm cột OwnerRejectNote';
END
ELSE
    PRINT 'Cột OwnerRejectNote đã tồn tại';

IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Asset' AND COLUMN_NAME = 'FinanceRejectNote'
)
BEGIN
    ALTER TABLE [Asset] ADD [FinanceRejectNote] NVARCHAR(500) NULL;
    PRINT 'Đã thêm cột FinanceRejectNote';
END
ELSE
    PRINT 'Cột FinanceRejectNote đã tồn tại';

PRINT 'Hoàn thành!';
