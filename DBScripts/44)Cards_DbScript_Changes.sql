Update Security.[RolePermission] set Permissions = '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"DepositFiat Add","isEnabled":true,"icon":"add-icon"},{"name":"DepositFiat Edit","isEnabled":true,"icon":"add-icon"},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"Name":"Fund Reversal","IsEnabled":true,"Icon":"fundreversal"}],"tabs":[]}' where FeatureName = 'Transactions' and AppName = 'Admin' and IsEnabled = 1


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'DepositCryptoTransaction') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'DepositCryptoTransaction ','DepositCryptoTransaction','DepositCryptoTransaction','DepositCryptoTransaction',
'{"DepositCryptoTransaction":[{"Name":"AML REJECTED","Code":"AML","Recorder":1},{"Name":"UNHOLD","Code":"UNHOLD","Recorder":2}]}',GETUTCDATE(),'System',1)
end
GO




-----------------------------------Cards Changes dev 

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'DocIssueDate') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add DocIssueDate datetime2(7) null
END


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'IpAdress') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add IpAdress nvarchar(30) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Occupation') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add Occupation nvarchar(200) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'AnnualSalary') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add AnnualSalary decimal(36,18) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'AccountPurpose') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add AccountPurpose nvarchar(50) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'ExpectedMonthlyVolume') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add ExpectedMonthlyVolume  decimal(36,18) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Country') AND Object_ID = Object_ID(N'Kyc.CustomerIdTypes'))
BEGIN
alter table Kyc.CustomerIdTypes add Country  nvarchar(256) null
END


IF NOT EXISTS (SELECT 1 FROM sys.tables t INNER JOIN sys.schemas s ON t.schema_id = s.schema_id  WHERE t.name = 'Occupations' AND s.name = 'Common')
BEGIN
    CREATE TABLE [Common].[Occupations](
        [Id]                   UNIQUEIDENTIFIER NOT NULL,
        [Name]                 NVARCHAR(100)         NULL,
        [Code]                 NVARCHAR(50)         NULL,
		ProviderId             NVARCHAR(100)        NULL,
		Status                 INT                  NULL                   
        CONSTRAINT [PK_Occupations] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END;



IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'ProductId') AND Object_ID = Object_ID(N'Common.Towns'))
BEGIN
alter table Common.Towns add ProductId nvarchar(100) null
END


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'CountryOrRegion') AND Object_ID = Object_ID(N'Common.Towns'))
BEGIN
alter table Common.Towns add CountryOrRegion nvarchar(20) null
END


IF NOT EXISTS (SELECT * FROM sysobjects WHERE name = 'ProviderKeys' AND xtype = 'Master')
BEGIN
    CREATE TABLE [Master].[ProviderKeys]
    (
        [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
        [PublicKey] NVARCHAR(MAX) NOT NULL,
        [PrivateKey] NVARCHAR(MAX) NOT NULL,
        [ApiKey] NVARCHAR(MAX) NOT NULL,
        [Kid] NVARCHAR(400) NOT NULL,
        [Status] INT NOT NULL,
        [CreatedBy] NVARCHAR(200) NOT NULL,
        [ModifiedBy] NVARCHAR(200) NOT NULL,
        [CreationTime] DATETIME2 NOT NULL DEFAULT GETDATE(),
        [Provider] NVARCHAR(200) NOT NULL
    )
END


Update Master.Products set TransactionAdditionalFields = '{"IsAllowDecimalValue":true,"IsCardAssignedValue":false,"WalletType":"TopUp"}' where Type = 'cards'














