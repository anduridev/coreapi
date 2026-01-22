
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'MembershipApplicableFor')
BEGIN
    ALTER TABLE [Master].[Products] ADD MembershipApplicableFor nvarchar(256) NULL;
END

-------------------------------------------------Products-----------------------------

IF EXISTS (SELECT 1 FROM [Master].[Products] WHERE [Type] = 'cards')
BEGIN
    UPDATE [Master].[Products] SET MembershipApplicableFor = 'NX Hero,NX Mighty,NX Ultimate,NX Supreme' WHERE [Type] = 'cards'
END
GO


------------------07-06-2025---------------------------------------
------------Need to execute this only for arthapay--------------------
UPDATE [Master].[Products] SET MembershipApplicableFor='Free,Gold,Premium,Standard,VIP'WHERE [Type]='cards';

IF EXISTS (SELECT 1 FROM [Master].[Products] WHERE [Type] = 'cards')
BEGIN
    UPDATE [Master].[Products] SET MembershipApplicableFor = 'Free,Gold,Premium,Standard,VIP' WHERE [Type] = 'cards'
END
GO