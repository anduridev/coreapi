IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'IbBlockChainId') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
	ALTER TABLE Member.CustomerWallet ADD IbBlockChainId nvarchar(50) null
END
GO
 
IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'IbBlockChainId') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
	ALTER TABLE Master.Products ADD IbBlockChainId nvarchar(50) null
END
GO
 
IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'IbBlockChainId') AND Object_ID = Object_ID(N'Master.WalletConfigurations'))
BEGIN
	ALTER TABLE Master.WalletConfigurations ADD IbBlockChainId nvarchar(50) null
END
GO

---cards

--update  Master.Products set KycRequirements='FullName,Basic' where type='cards' and CardType='Virtual'
--update  Master.Products set KycRequirements='FullName,Basic,PFC,PB,PPHS,Address' where type='cards' and CardType='physical'

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'TeamStatus') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Team ','Team','TeamStatus','TeamStatus',
'{"TeamStatus":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Registered","Code":"Registered","Recorder":2},{"Name":"Pending","Code":"Pending","Recorder":3}]}',GETUTCDATE(),'System',1)
end
GO
 
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'ReferralStatus') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Referral ','Referral','ReferralStatus','ReferralStatus',
'{"ReferralStatus":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Active","Code":"Active","Recorder":2},{"Name":"InActive","Code":"InActive","Recorder":3}]}',GETUTCDATE(),'System',1)
end
GO
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'TeamStatus') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Payee ','Payee','ProofTypes','ProofTypes',
'{"ProofTypes":[{"Name":"Self","Code":"Self","Recorder":1},{"Name":"Satoshi Test","Code":"Satoshi Test","Recorder":2}]}',GETUTCDATE(),'System',1)
end
GO

-- 1. FirstParty-WalletSource
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'FirstParty-WalletSource')
BEGIN
    UPDATE Common.JsonList 
    SET JsonData = '{"FirstParty-WalletSources":[{"name":"Binance","code":"Binance","recorder":1,"stateLookUp":null},{"name":"Gemini","code":"Gemini","recorder":2,"stateLookUp":null},{"name":"Kraken","code":"Kraken","recorder":4,"stateLookUp":null},{"name":"Kucoin","code":"Kucoin","recorder":5,"stateLookUp":null},{"name":"Bitcoin Suisse","code":"Bitcoin Suisse","recorder":6,"stateLookUp":null},{"name":"Bity","code":"Bity","recorder":7,"stateLookUp":null},{"name":"Six Digital","code":"Six Digital","recorder":8,"stateLookUp":null},{"name":"Bitstamp","code":"Bitstamp","recorder":9,"stateLookUp":null},{"name":"Non Custodial - Self Sign","code":"Self Sign","recorder":10,"stateLookUp":null},{"name":"Non Custodial - Satoshi Test","code":"Satoshi Test","recorder":11,"stateLookUp":null},{"name":"Others","code":"Others","recorder":12,"stateLookUp":null}]}'
    WHERE Name = 'FirstParty-WalletSource';
END
GO

-- 2. ExchangeTransactionLookUp
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'ExchangeTransactionLookUp')
BEGIN
    UPDATE Common.JsonList 
    SET JsonData = '{"BuyTransactionLookUp":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Buy","Code":"Buy","Recorder":2},{"Name":"Sell","Code":"Sell","Recorder":2}]}'
    WHERE Name = 'ExchangeTransactionLookUp';
END
GO

-- 3. KycDocumentTypes
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'KycDocumentTypes')
BEGIN
    UPDATE Common.JsonList 
    SET JsonData = '{"KycDocumentTypes":[{"Name":"Passport","Code":"PASSPORT","recorder":1},{"Name":"Driver License","Code":"DRIVER_LICENSE","Recorder":2},{"Name":"ID Card","Code":"ID_Card","Recorder":3},{"Name":"National Id","Code":"NATIONAL_ID","Recorder":4},{"Name":"Resident Card","Code":"RESIDENT_CARD","Recorder":5}]}'
    WHERE Name = 'KycDocumentTypes';
END;

-- 4. KybDocumentTypes
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'KybDocumentTypes')
BEGIN
    UPDATE Common.JsonList 
    SET JsonData = '{"KybDocumentTypes":[{"Name":"ShareHolder Registry","Code":"ShareHolder Registry","Recorder":1},{"Name":"Certification Of Incorporation","code":"Certification Of Incorporation","Recorder":2}]}'
    WHERE Name = 'KybDocumentTypes';
END
GO

-- 5. Payee_USD
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'Payee_USD')
BEGIN
    UPDATE Common.JsonList 
    SET JsonData = '{"Payee-USD":[{"label":"Account Number","key":"accountNumber","value":"","isMandatory":"true","validation":"^(?:[A-Z]{2}\\d{2}[A-Z0-9]{11,30}|\\d{6,18})$","fieldType":"string","url":""},{"label":"Routing Number (ABA)","key":"bankTransferCode","value":"","isMandatory":"true","validation":"^[A-Z0-9-]*$","fieldType":"string","url":""},{"label":"Bank Name","key":"bankName","value":"","isMandatory":"true","validation":"","fieldType":"lookUp","url":"Common/BankProvidersLu"},{"label":"Bank Address","key":"bankAddress","value":"","isMandatory":"true","validation":"^[a-zA-Z0-9!@#$%^&*()_+\\-=[\\]{};'':\"\\\\|,.<>/?\\s]+$","fieldType":"string","url":""},{"label":"Payment Account Type","key":"paymentAccountType","value":"","isMandatory":"true","validation":"","fieldType":"lookUp","url":"Common/PayeeAccountTypeLu"}]}' WHERE Name = 'Payee_USD';
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'PVPoints')
BEGIN
    ALTER TABLE [Member].[Customer] ADD PVPoints decimal(18,2) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'Amount')
BEGIN
    ALTER TABLE [Member].[Customer] ADD Amount decimal(18,2) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'PlacementAccId')
BEGIN
    ALTER TABLE [Member].[Customer] ADD PlacementAccId uniqueidentifier NULL;
END
GO

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Bonus Types') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Transactions','Transactions','Bonus Types','Bonus Types',
'{"Bonus Types":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Level Bonus","Code":"Level Bonus","Recorder":2},{"Name":"Group Bonus","Code":"GDB","Recorder":3},{"Name":"Consumer Bonus","Code":"Consumer Bonus","Recorder":4},{"Name":"Dividend","Code":"Dividend","Recorder":5}]}',GETUTCDATE(),'System',1)
end
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'PaymentAccountType' AND Object_ID = OBJECT_ID(N'Common.PayeeAccounts'))
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD PaymentAccountType NVARCHAR(50) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM Common.JsonList WHERE Name = 'PayeeAccountTypes')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code,Name,JsonData,CreatedDate, Createdby,ModifiedDate,ModifiedBy, Status)
    VALUES (NEWID(),'PayeeAccountTypes','PayeeAccountTypes','PayeeAccountTypes','PayeeAccountTypes','{"AccountTypes":[{"name":"savings","code":"savings","recorder":1},{"name":"checking","code":"checking","recorder":2}]}',GETDATE(),'System',GETDATE(),'System',1)
END
GO

----------------------------------------------Role Permissions and Tenant Configurations----------------------

IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE FeatureName = 'Settings' AND ScreenName = 'roles')
BEGIN
    UPDATE Security.RolePermission SET Permissions = '{"Actions": [{ "Name": "View", "IsEnabled": true, "Icon": "" },{ "Name": "Disable", "IsEnabled": true, "Icon": "" }],"Tabs": []}'
    WHERE FeatureName = 'Settings' AND ScreenName = 'roles';
END
GO

IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'Application Name' and ValueorJson='Mlm')
BEGIN
    INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, CreatedBy, Status) 
    VALUES (NEWID(), 'Application Name', 'ArthaPay', GETDATE(), 'System', 1)
END
GO