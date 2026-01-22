IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'member'AND TABLE_NAME = 'ProviderCustomers' AND COLUMN_NAME = 'Remarks')
BEGIN
    ALTER TABLE member.ProviderCustomers ADD Remarks NVARCHAR(256) NULL;  
END



IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'common.Commissions') AND name IN ('RefMinFee', 'RefMaxFee', 'RefType'))
BEGIN
    ALTER TABLE common.Commissions
    ADD 
        RefMinFee DECIMAL(36, 18) NULL,
        RefMaxFee DECIMAL(36, 18) NULL,
        RefType   NVARCHAR(50) NULL;
END


GO
IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE Code = 'CommissionReferralType')
BEGIN
    INSERT INTO Common.JsonList(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,Status)
    VALUES(NEWID(),'Commissions','Commissions','CommissionReferralType','CommissionReferralType','{"ReferralType":[{"Name":"Net Profit","Code":"netprofit","Recorder":1},{"Name":"Transaction Amount","Code":"transactionamount","Recorder":2}',GETUTCDATE(),'System',GETUTCDATE(),null,1);
END
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'common' AND TABLE_NAME = 'Commissions' AND COLUMN_NAME = 'IsRefMinMax')
BEGIN
    ALTER TABLE common.Commissions
    ADD IsRefMinMax BIT NULL DEFAULT 1;
END



IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'common' AND TABLE_NAME = 'Commissions' AND COLUMN_NAME = 'Levels')
BEGIN
    ALTER TABLE common.Commissions
    ADD Levels NVARCHAR(50) NULL;
END



IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Invoice_Merchant_Id')
BEGIN
    ALTER TABLE [Master].[Invoice] DROP CONSTRAINT FK_Invoice_Merchant_Id;
END
GO
 
IF EXISTS (SELECT 1 FROM sys.columns WHERE name = 'MerchantId' AND object_id = OBJECT_ID('[Master].[Invoice]'))
BEGIN
    ALTER TABLE [Master].[Invoice] DROP COLUMN MerchantId;
END
GO
 



IF EXISTS (SELECT 1 FROM sys.columns WHERE name = 'MerchantId' AND object_id = OBJECT_ID('Member.CustomerWallet'))
BEGIN
    ALTER TABLE Member.CustomerWallet DROP COLUMN MerchantId;
END
GO


IF OBJECT_ID('Master.Merchants', 'U') IS NOT NULL
BEGIN
    IF OBJECT_ID('Master.Merchants_Archive', 'U') IS NULL
    BEGIN
        EXEC sp_rename 'Master.Merchants', 'Merchants_Archive';
    END
END
GO


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ExchangeapiRates_Latest' AND object_id = OBJECT_ID('marketdata.ExchangeapiRates'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_ExchangeapiRates_Latest ON marketdata.ExchangeapiRates (ToCoin, FromCoin, [Date] DESC) INCLUDE (Rate);
END
GO
