IF NOT EXISTS ( SELECT 1  FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products'  AND COLUMN_NAME = 'KycType')
BEGIN
    ALTER TABLE Master.Products  ADD KycType NVARCHAR(100) NULL;
END
GO


UPDATE Master.Products SET KycType='NA' where type='cards' AND Provider='Wasabi'