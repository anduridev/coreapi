

--21-07-2025----

IF NOT EXISTS (SELECT *  FROM INFORMATION_SCHEMA.TABLES  WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer')

BEGIN

Alter table Member.Customer add MaxPhoneVerificationAttempts int

Alter table Member.Customer add MaxEmailVerificationAttempts int

End

Go
IF Not EXISTS (SELECT *  FROM Common.TenantConfigurations where Name='RateLimit')
BEGIN
insert into Common.TenantConfigurations(Id,Name,ValueorJson,CreatedDate,Createdby,Status)Values(NEWID(),'RateLimit','{"emailVerificationLimit":3,"phoneVerificationLimit":3}',GETDATE(),'System',1)
End
Go 

 



 ----22-07-2025

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'PayeeAccounts' AND COLUMN_NAME = 'IsCoolingPeriod')
BEGIN
 ALTER TABLE Common.PayeeAccounts
 ADD IsCoolingPeriod BIT  NULL DEFAULT 1;
END
GO
 
IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'IsCoolingPeriod')
BEGIN
INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
 VALUES ( NEWID(),'IsCoolingPeriod','{"IsCoolingPeriod":"01:00:00"}',GETDATE(),'System', 1)
 END
GO
 


 ----------Payoutfiat Dbscript and comissions -------

 IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR',  'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;


INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat'),
    'ArthaPay', 'SGD', 'SGD',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 


INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat'),
    'ArthaPay', 'USD', 'USD',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);


    IF NOT EXISTS (SELECT 1  FROM Common.JsonList  WHERE Name = 'payoutfiat')
BEGIN
 INSERT INTO Common.JsonList (Id,ModuleName,ScreenName, Code, Name, JsonData,CreatedDate, Createdby,Status)

    VALUES (NEWID(),'Payments','PayoutFiat','PayoutFiat','{"PayoutFiat":[{"Name":"USD","Code":"USD","Recorder":1},{"Name":"SGD","Code":"SGD","Recorder":2}]}',
 GETDATE(), 'System', 1)

END

 
 
IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE [Name] = 'TransactionApproval')
BEGIN
    INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(), 'TransactionApproval', '{"vault_withdraw_fiat_requires_admin_approval":true,"vault_withdraw_deposit_requires_admin_approval":true,"payee_fiat_requires_admin_approval":true,"payment_payout_fiat_requires_admin_approval":true,"payment_payout_crypto_requires_admin_approval":true,"payment_payin_fiat_requires_admin_approval":true,"payment_payin_crypto_requires_admin_approval":true,"bank_account_creation_requires_admin_approval":true,"bank_withdraw_fiat_requires_admin_approval":true,"bank_deposit_crypto_requires_admin_approval":true}', GETDATE(), 'System', 1)
END
GO

IF NOT EXISTS (SELECT 1 FROM [Master].[WalletConfigurations] WHERE WalletCode = 'IDR' AND Provider = 'Exchange')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] (Id, Provider, WalletCode, Network, WalletName, CoinNetworkId, CurrencyType, Logo, Status, IsDefault, DfnsCoinNetwork, DfnsCoinCode, ContractAddress, SelfSignedMaxValue, SelfSignedToAddress, SelfSignedMinValue)
    VALUES (NEWID(), 'Exchange', 'IDR', 'IDR-Network', 'Indonesian Rupiah', NULL, 'fiat', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/indonesia - Icon.svg', 1, 0, NULL, NULL, NULL, NULL, NULL, NULL);
END
GO

----23-07-2025

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerWallet' 
      AND COLUMN_NAME = 'BankReferenceId')
BEGIN
    ALTER TABLE Member.CustomerWallet ADD BankReferenceId NVARCHAR(100);
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'BankFiatAccountId')
BEGIN
    ALTER TABLE Master.Products ADD BankFiatAccountId NVARCHAR(100);
END
GO

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) AS TABLENAME
             FROM INFORMATION_SCHEMA.TABLES
             WHERE CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) = '[Common].[Metadata]')
BEGIN
   CREATE TABLE [Common].[Metadata] (
       [Id] uniqueidentifier NOT NULL,                               -- Primary key ID
       [Type] nvarchar(50)  NULL,   
       [TypeId] uniqueidentifier  NULL,                               
       [Data] nvarchar(max) NOT  NULL,                               -- Field to store byte array (binary data)
       [CreatedDate] datetime DEFAULT GETUTCDATE(),                       -- Timestamp for creation
       CONSTRAINT [PK_Metadata_Id] PRIMARY KEY CLUSTERED ([Id] ASC) -- Primary key constraint
   )
END
GO

if exists(select 1 from Security.RolePermission where AppName='Admin' and FeatureName='Accounts' and ScreenName='Accounts' and Permissionkey='Admin_BankAccounts' and RoleId=(select Id from Security.Role where Role='Finance'))
begin 
update Security.RolePermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"}],"Tabs":[]}' where AppName='Admin' and FeatureName='Accounts' and ScreenName='Accounts' and Permissionkey='Admin_BankAccounts' and RoleId=(select Id from Security.Role where Role='Finance')
end 
GO



 IF NOT EXISTS (SELECT 1 FROM Security.RolePermission  WHERE appname='admin' AND   FeatureName = 'Notifications' AND ScreenName = 'Notifications')
BEGIN
    INSERT INTO Security.RolePermission 
    (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, [Permissions], [Permissionkey], Status, RecOrder, CreatedDate, CreatedBy,Path,ClassName)
    VALUES (NEWID(), 
        null, 
        'Admin', 
        'Notifications', 
        'Notifications', 
        1, 
        '', 
        'Admin_Notifications', 
        1, 
        13, 
        GETUTCDATE(), 
        'System',
		'/Notifications',
		'icon Notifications-icon'
    );
END;


update Master.Products set BankFiatAccountId='fac_xpn6le15j4pe0v9jo4' where Type='bankaccountcreation' and Code='usd'



----notifications rolepermissions--
IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE RoleId = (SELECT Id FROM [Security].[Role] WHERE Role = 'Admin') AND AppName = 'Admin' AND FeatureName = 'Notifications' AND ScreenName = 'Notifications' AND Permissionkey = 'Admin_Notifications') INSERT INTO [Security].[RolePermission] (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, Permissions, Permissionkey, Status, RecOrder, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, ParentId, Path, ClassName, IsAnalytics) VALUES (NEWID(),(SELECT Id FROM [Security].[Role] WHERE Role='Admin'),'Admin','Notifications','Notifications',1,'{\"actions\":[{\"name\":\"View\",\"isEnabled\":true,\"icon\":\"\"}],\"tabs\":[]}','Admin_Notifications',1,13,'2025-06-30 09:09:52.9066667','System',NULL,NULL,NULL,'/notifications','icon notifications-icon',NULL);



IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE RoleId = (SELECT Id FROM [Security].[Role] WHERE Role = 'Finance') AND AppName = 'Admin' AND FeatureName = 'Notifications' AND ScreenName = 'Notifications' AND Permissionkey = 'Admin_Notifications') INSERT INTO [Security].[RolePermission] (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, Permissions, Permissionkey, Status, RecOrder, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, ParentId, Path, ClassName, IsAnalytics) VALUES (NEWID(),(SELECT Id FROM [Security].[Role] WHERE Role='Admin'),'Admin','Notifications','Notifications',1,'{\"actions\":[{\"name\":\"View\",\"isEnabled\":true,\"icon\":\"\"}],\"tabs\":[]}','Admin_Notifications',1,13,'2025-06-30 09:09:52.9066667','System',NULL,NULL,NULL,'/notifications','icon notifications-icon',NULL);


IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE RoleId = (SELECT Id FROM [Security].[Role] WHERE Role = 'Compliance') AND AppName = 'Admin' AND FeatureName = 'Notifications' AND ScreenName = 'Notifications' AND Permissionkey = 'Admin_Notifications') INSERT INTO [Security].[RolePermission] (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, Permissions, Permissionkey, Status, RecOrder, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, ParentId, Path, ClassName, IsAnalytics) VALUES (NEWID(),(SELECT Id FROM [Security].[Role] WHERE Role='Admin'),'Admin','Notifications','Notifications',1,'{\"actions\":[{\"name\":\"View\",\"isEnabled\":true,\"icon\":\"\"}],\"tabs\":[]}','Admin_Notifications',1,13,'2025-06-30 09:09:52.9066667','System',NULL,NULL,NULL,'/notifications','icon notifications-icon',NULL);


IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE RoleId = (SELECT Id FROM [Security].[Role] WHERE Role = 'Support') AND AppName = 'Admin' AND FeatureName = 'Notifications' AND ScreenName = 'Notifications' AND Permissionkey = 'Admin_Notifications') INSERT INTO [Security].[RolePermission] (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, Permissions, Permissionkey, Status, RecOrder, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, ParentId, Path, ClassName, IsAnalytics) VALUES (NEWID(),(SELECT Id FROM [Security].[Role] WHERE Role='Admin'),'Admin','Notifications','Notifications',1,'{\"actions\":[{\"name\":\"View\",\"isEnabled\":true,\"icon\":\"\"}],\"tabs\":[]}','Admin_Notifications',1,13,'2025-06-30 09:09:52.9066667','System',NULL,NULL,NULL,'/notifications','icon notifications-icon',NULL);


-----Date:24-07-2025--------

-- TransactionScreen
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'TransactionScreen')
BEGIN
    UPDATE Common.JsonList
    SET JsonData = '{
        "TransactionScreens":[
            {"Name":"All","Code":"All","Recorder":1},
            {"Name":"Vaults","Code":"Vaults","Recorder":2},
            {"Name":"Exchange","Code":"Exchange","Recorder":3},
            {"Name":"Banks","Code":"Banks","Recorder":4},
            {"Name":"Cards","Code":"Cards","Recorder":5},
            {"Name":"Payments","Code":"Payments","Recorder":6}
        ]}'
    WHERE Name = 'TransactionScreen';
END

-- TransactionTypesLookUp
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'TransactionTypesLookUp')
BEGIN
    UPDATE Common.JsonList
    SET JsonData = '{
        "TransactionTypes":[
            {"Name":"All","Code":"all","Recorder":1},
            {"Name":"Deposit Crypto","Code":"depositcrypto","Recorder":2},
            {"Name":"Deposit Fiat","Code":"depositfiat","Recorder":3},
            {"Name":"Withdraw Crypto","Code":"withdrawcrypto","Recorder":4},
            {"Name":"Withdraw Fiat","Code":"withdrawfiat","Recorder":5},
            {"Name":"Cards","Code":"cards","Recorder":6},
            {"Name":"Consume","Code":"consume","Recorder":7},
            {"Name":"Pay In","Code":"Pay In","Recorder":8},
            {"Name":"Payout Fiat","Code":"Payout Fiat","Recorder":9},
            {"Name":"Payout Crypto","Code":"Payout Crypto","Recorder":10}
        ]}'
    WHERE Name = 'TransactionTypesLookUp';
END

-- CardTypeLookup
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'CardTypeLookup')
BEGIN
    UPDATE Common.JsonList
    SET JsonData = '{
        "CardTypeLookup":[
            {"Name":"All","Code":"All","Recorder":1},
            {"Name":"Virtual","Code":"Virtual","Recorder":2},
            {"Name":"Physical","Code":"Physical","Recorder":3}
        ]}'
    WHERE Name = 'CardTypeLookup';
END


update Master.Products set BankFiatAccountId='fac_xpn6le15j4pe0v9jo4' where Type='bankaccountcreation' and Code='usd'


IF NOT EXISTS (SELECT 1  FROM [Master].[Products] WHERE [Type] = 'payinfiat'  AND [Name] = 'IDR' )
BEGIN

    INSERT INTO [Master].[Products] (Id, Type, Provider, Name, Code, Network, CurrencyType,Logo, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated, ModifiedBy, State, Status, RecOrder,IsAutoSettlemet) VALUES (NEWID(),'payinfiat','ArthaPay','IDR',  'IDR','IDR','Fiat','https://devdottstoragespace.blob.core.windows.net/arthaimages/indonesia - Icon.svg', 'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END
GO

IF EXISTS (SELECT 1 FROM master.Products WHERE type = 'payinfiat') INSERT INTO master.ProductPairs (Id, ProductId, Provider, Pair, PairName, Explorer, Status, GasCoinNetworkId, Logo) VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products WHERE type = 'payinfiat'), 'ArthaPay', 'IDR', 'IDR', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);
IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE RoleId = (SELECT Id FROM [Security].[Role] WHERE Role = 'Support') AND AppName = 'Admin' AND FeatureName = 'Notifications' AND ScreenName = 'Notifications' AND Permissionkey = 'Admin_Notifications') INSERT INTO [Security].[RolePermission] (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, Permissions, Permissionkey, Status, RecOrder, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, ParentId, Path, ClassName, IsAnalytics) VALUES (NEWID(),(SELECT Id FROM [Security].[Role] WHERE Role='Admin'),'Admin','Notifications','Notifications',1,'{\"actions\":[{\"name\":\"View\",\"isEnabled\":true,\"icon\":\"\"}],\"tabs\":[]}','Admin_Notifications',1,13,'2025-06-30 09:09:52.9066667','System',NULL,NULL,NULL,'/notifications','icon notifications-icon',NULL);


-----------------24-07-2025---------------

IF  EXISTS (SELECT *  FROM INFORMATION_SCHEMA.TABLES  WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'JsonList')
BEGIN
insert into Common.JsonList(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,ModifiedDate,ModifiedBy,Status)values(NEWID(),'Kyc-Kyb','Address','AddressType','AddressType','{"DataAddressType":[{"Name":"Registered Address","Code":"Registered Address","Recorder":1},{"Name":"Trading Address","Code":"Trading Address","Recorder":2},{"Name":"Residential Address","Code":"Residential Address","Recorder":3},{"Name":"Mailing Address","Code":"Mailing Address","Recorder":4}]}',GETDATE(),'System',null,null,1)
END
GO

update Common.JsonList set JsonData='{"AddressTypes":{"KYC":[{"Name":"Residential Address","Code":"Residential Address","Recorder":1},{"Name":"Mailing Address","Code":"Mailing Address","Recorder":2}],"KYB":[{"Name":"Registered Address","Code":"Registered Address","Recorder":1},{"Name":"Trading Address","Code":"Trading Address","Recorder":2},{"Name":"Residential Address","Code":"Residential Address","Recorder":3},{"Name":"Mailing Address","Code":"Mailing Address","Recorder":4}]}}' where Name='AddressType'


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Address' AND COLUMN_NAME = 'AddressType')
BEGIN
    ALTER TABLE Member.Address ADD AddressType NVARCHAR(200);
END
GO

IF  EXISTS (SELECT *  FROM INFORMATION_SCHEMA.TABLES  WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'TenantConfigurations')
BEGIN
INSERT INTO Common.TenantConfigurations(Id,Name,ValueorJson,CreatedDate,Createdby,Status)values(NEWID(),'Sector','{"Sector":[{"Name":"OTHER_PRODUCTS_SERVICES","Code":"OTHER_PRODUCTS_SERVICES","Recorder":1},{"Name":"BLOCKCHAIN","Code":"BLOCKCHAIN","Recorder":2},{"Name":"CRYPTOCURRENCY","Code":"CRYPTOCURRENCY","Recorder":3},{"Name":"ART_MARKET_PARTICIPANTS","Code":"ART_MARKET_PARTICIPANTS","Recorder":4},{"Name":"LICENSED_ALCOHOL_SERVICES","Code":"LICENSED_ALCOHOL_SERVICES","Recorder":5},{"Name":"LEGAL_SERVICES","Code":"LEGAL_SERVICES","Recorder":6},{"Name":"LICENSED_PHARMACEUTICALS","Code":"LICENSED_PHARMACEUTICALS","Recorder":7},{"Name":"LICENSED_TELECOM_SERVICES","Code":"LICENSED_TELECOM_SERVICES","Recorder":8},{"Name":"MEDICAL_SERVICES","Code":"MEDICAL_SERVICES","Recorder":9},{"Name":"PRECIOUS_METALS_DEALERS","Code":"PRECIOUS_METALS_DEALERS","Recorder":10},{"Name":"TICKET_BROKERS","Code":"TICKET_BROKERS","Recorder":11},{"Name":"TRAVEL_SERVICES","Code":"TRAVEL_SERVICES","Recorder":12},{"Name":"TRUST","Code":"TRUST","Recorder":13}]}',GETDATE(),'System',1)
END
GO
GO
------------------------------------------- 25-07-2025 -------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Activity' AND TABLE_SCHEMA = 'Common' AND COLUMN_NAME = 'ProviderResponse')
BEGIN
    ALTER TABLE Common.Activity ADD ProviderResponse NVARCHAR(MAX);
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CustomerWallet' AND TABLE_SCHEMA = 'Member'
      AND COLUMN_NAME = 'BankVAId')
BEGIN
    ALTER TABLE Member.CustomerWallet ADD BankVAId NVARCHAR(150);
END


IF Not EXISTS (SELECT *  FROM Common.Configurations where Name='RateLimit')
BEGIN
insert into Common.Configurations(ID,Name,[Key],Value,[Description ],Status)values(NEWID(),'RateLimit','RateLimit','{"emailVerificationLimit":3,"phoneVerificationLimit":3}','Max attempts for Phone and Email verification',1) 
End
Go

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Invoice' AND COLUMN_NAME = 'InvoiceType')
BEGIN
	ALTER TABLE Master.Invoice ADD InvoiceType NVARCHAR(50) NULL;
END
GO
GO

IF EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'CompanyConfiguration')
BEGIN
    UPDATE [Common].[TenantConfigurations]
    SET ValueorJson = '[{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TLrwaCFPmjwKgTXNdyRCSNLc58NsWazaQG"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0x0Fd9e8d3aF1aaee056EB9e802c3A762a667b1904"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"USDT","NetWork":"POLYGON","NetworkId":"LINK_AMOY_POLYGON_TEST_37NI","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"GasStation","VaultId":"6802","Amount":"30","Coin":"TRX","NetWork":"TRC-20","NetworkId":"TRX_TEST","Address":"TP2RgQcpkL84JGDv8Y7qhg6wbHsAxkzF47"},{"AddressType":"ProfitWallet","VaultId":"7291","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TL6sJvv5U9DxHViVS18Vs3P1eDiDqNk86B"},{"AddressType":"GasStation","VaultId":"6802","Amount":"2","Coin":"POL","NetWork":"POLYGON","NetworkId":"AMOY_POLYGON_TEST","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1qmny9550p8ljg957nw3tx2ttrjs0pzg33jvd2l8"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TTzFrqg6so2rZUZZpFwR5krMVA9pbmtYSQ"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST5_X1XS","Address":"0xC5A510E8DB1DcEB65A86dFfAC55cfbb3Ba64acE9"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1q5f436xz428m8ztugv4nptf779uju4tz6tj2d87"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0xC5A510E8DB1DcEB65A86dFfAC55cfbb3Ba64acE9"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0xC5A510E8DB1DcEB65A86dFfAC55cfbb3Ba64acE9"}]'
    WHERE Name = 'CompanyConfiguration'
END
GO
-----
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'Customer'
      AND COLUMN_NAME = 'ReKYC'
)
BEGIN
    -- Step 2: Add the 'ReKYC' column with VARCHAR type
    ALTER TABLE Member.Customer
    ADD ReKYC VARCHAR(100) NULL;  -- Add the column with a maximum length of 100 characters
END

IF(NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='Configuration' AND TABLE_NAME = 'MailConfiguration'))
BEGIN
CREATE TABLE [Configuration].[MailConfiguration](
    [Id] [uniqueidentifier] NOT NULL,
    [Type] [nvarchar](50) NOT NULL,
    [ApiKey] [nvarchar](128) NOT NULL,
    [BaseUri] [nvarchar](256) NOT NULL,
    [Domain] [nvarchar](250) NOT NULL,
    [FromMail] [nvarchar](50) NULL,
CONSTRAINT [PK_Customers_Id] primary key clustered ([Id] ASC)
)
ENd
GO

IF NOT EXISTS (SELECT 1 FROM [Configuration].[MailConfiguration] WHERE [Type] = 'Mailgun')
Begin
INSERT INTO [Configuration].[MailConfiguration] (Id, [Type], ApiKey, BaseUri, Domain, FromMail) VALUES (NEWID(), 'Mailgun', '9520a0944dfae492139d11b01bf8b4bd-2b77fbb2-214fde75', 'https://api.mailgun.net/v3/artha.work', 'artha.work', 'artha<no-reply@artha.work>');
END
GO