----------------------------------------------------Kyc.CustomerIdTypes

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'FirstName') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD FirstName nvarchar(125) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'LastName') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD LastName nvarchar(125) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'Email') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD Email  nvarchar(100) NULL;
END

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'ProductId') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD ProductId uniqueidentifier NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'ProductType') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD ProductType nvarchar(250) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'IsDefault') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD IsDefault bit NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'MobileNumber') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD MobileNumber nvarchar(20) NULL;
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'MobileCode') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
ALTER TABLE kyc.CustomerIdTypes ADD MobileCode nvarchar(10) NULL;
END
GO
----------------------------------------------------------Member.Address


IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'KycId') AND Object_ID = Object_ID(N'Member.Address'))
BEGIN
ALTER TABLE Member.Address ADD KycId uniqueidentifier NULL;
END
GO

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in('IsAutoSettlemet') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN 
ALTER TABLE Master.Products add IsAutoSettlemet bit null 
END 
GO

-------------------------------------------------------Consume and Refund save the Transaction OriginalId

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'TransactionReferenceId') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
alter table Finance.[Transaction]  add TransactionReferenceId nvarchar(256) NULl
END
GO

IF NOT EXISTS (SELECT 1   FROM sys.columns  WHERE Name = N'PreSettlementAmount' AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
    ALTER TABLE Finance.[Transaction] ADD PreSettlementAmount  decimal(36,18) null; 
END
GO

IF NOT EXISTS (SELECT 1   FROM sys.columns  WHERE Name = N'PreSettlementDate' AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
    ALTER TABLE Finance.[Transaction] ADD PreSettlementDate datetime2(7) null; 
END
GO

------------------------------------------TenantConfigurations-----------------------------
--------------------------------------Admin Approval
IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'CardAdminApproval')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'CardAdminApproval','{"IsCardAdminApproval":true}',GETDATE(),'System',1)
END
GO

IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'CardAdminApproval')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'CardAdminApproval','{"IsCardAdminApproval":true}',GETDATE(),'System',1)
END
GO


--------------------configurations-------------------

IF NOT EXISTS (
    SELECT 1 
    FROM Common.TenantConfigurations 
    WHERE Name = 'ProvidersAndServices'
)
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, CreatedBy, Status)
    VALUES (
        NEWID(),
        'ProvidersAndServices',
        '{"PayoutCrypto":[{"Provider":"Mesta","isEnabled":true},{"Provider":"Ayolinx","isEnabled":false}]}',
        GETDATE(),
        'System',
        1
    );
END
