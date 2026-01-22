-----------------------------------------------------23-05-2025(Mlm)-------------------------------------------------------

IF EXISTS (SELECT 1 FROM common.JsonList WHERE name = 'FirstParty-WalletSource')
BEGIN
    UPDATE common.JsonList
    SET JsonData = '{
        "FirstParty-WalletSources":[
            {"name":"Binance","code":"Binance","recorder":1,"stateLookUp":null},
            {"name":"Gemini","code":"Gemini","recorder":2,"stateLookUp":null},
            {"name":"Kraken","code":"Kraken","recorder":4,"stateLookUp":null},
            {"name":"Kucoin","code":"Kucoin","recorder":5,"stateLookUp":null},
            {"name":"Bitcoin Suisse","code":"Bitcoin Suisse","recorder":6,"stateLookUp":null},
            {"name":"Bity","code":"Bity","recorder":7,"stateLookUp":null},
            {"name":"Six Digital","code":"Six Digital","recorder":8,"stateLookUp":null},
            {"name":"Bitstamp","code":"Bitstamp","recorder":9,"stateLookUp":null},
            {"name":"Non Custodial - Self Sign","code":"Self Sign","recorder":10,"stateLookUp":null},
            {"name":"Non Custodial - Satoshi Test","code":"Satoshi Test","recorder":11,"stateLookUp":null},
            {"name":"Others","code":"Others","recorder":12,"stateLookUp":null}
        ]
    }'
    WHERE name = 'FirstParty-WalletSource';
END
GO

IF EXISTS (SELECT 1 FROM common.JsonList WHERE name = 'KybDocumentTypes')
BEGIN
    UPDATE common.JsonList
    SET JsonData = '{
        "KybDocumentTypes":[
            {"Name":"ShareHolder Registry","Code":"ShareHolder Registry","Recorder":1},
            {"Name":"Certification Of Incorporation","code":"Certification Of Incorporation","Recorder":2}
        ]
    }'
    WHERE name = 'KybDocumentTypes';
END

IF EXISTS (SELECT 1 FROM common.JsonList WHERE name = 'KycDocumentTypes')
BEGIN
    UPDATE common.JsonList
    SET JsonData = '{
        "KycDocumentTypes":[
            {"Name":"Passport","Code":"PASSPORT","recorder":1},
            {"Name":"Driver License","Code":"DRIVER_LICENSE","Recorder":2},
            {"Name":"ID Card","Code":"ID_Card","Recorder":3},
            {"Name":"National Id","Code":"NATIONAL_ID","Recorder":4},
            {"Name":"Resident Card","Code":"RESIDENT_CARD","Recorder":5}
        ]
    }'
    WHERE name = 'KycDocumentTypes';
END
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CartProducts' AND COLUMN_NAME = 'UserCreated')
BEGIN
    ALTER TABLE [Member].[CartProducts] ALTER COLUMN [UserCreated] NVARCHAR(250) NOT NULL;
END
GO

--------------------------------------------------------------------Bonus Script------------------------------------

IF EXISTS (SELECT *  FROM Configuration.ProductBonusDetail where ProductId=(select Id from Common.CommissionsMaster where Name='NX Hero') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB')))
Begin
update Configuration.ProductBonusDetail set Bonus=8 where ProductId=(select Id from Common.CommissionsMaster where Name='NX Hero') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB'))
End
GO
 
IF EXISTS (SELECT *  FROM Configuration.ProductBonusDetail where ProductId=(select Id from Common.CommissionsMaster where Name='NX Mighty') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB')))
Begin
update Configuration.ProductBonusDetail set Bonus=8 where ProductId=(select Id from Common.CommissionsMaster where Name='NX Mighty') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB'))
End
GO
 
IF EXISTS (SELECT *  FROM Configuration.ProductBonusDetail WHERE ProductId=(select Id from Common.CommissionsMaster where Name='NX Supreme') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB')))
Begin
update Configuration.ProductBonusDetail set Bonus=9 where ProductId=(select Id from Common.CommissionsMaster where Name='NX Supreme') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB'))
End
GO
 
IF EXISTS (SELECT *  FROM Configuration.ProductBonusDetail WHERE ProductId=(select Id from Common.CommissionsMaster where Name='NX Ultimate') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB')))
Begin
update Configuration.ProductBonusDetail set Bonus=10 where ProductId=(select Id from Common.CommissionsMaster where Name='NX Ultimate') and BonusConfigDetailId=(select Id from Configuration.Detail where BonusConfigId=(select Id from Configuration.BonusConfig where Name='GDB'))
End
GO 
 
IF(NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='Member' AND TABLE_NAME = 'BonusDistribute'))
BEGIN
    CREATE TABLE [Member].[BonusDistribute]
    (
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [CustomerId] UNIQUEIDENTIFIER NOT NULL,
        [FromDate] DATETIME2(7) NOT NULL,
        [ToDate] DATETIME2(7) NOT NULL,
        [IsEligible] BIT NOT NULL,
        [IsConsumerBonusDistribute] BIT NOT NULL,
        CONSTRAINT [PK_BonusDistribute_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_BonusDistribute_Customer] FOREIGN KEY ([CustomerId]) REFERENCES [Member].[Customer]([Id])
    );
END
GO



IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Bonus Types') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Transactions','Transactions','Bonus Types','Bonus Types',
'{"Bonus Types":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Level Bonus","Code":"Level Bonus","Recorder":2},{"Name":"Group Bonus","Code":"GDB","Recorder":3},{"Name":"Consumer Bonus","Code":"Consumer Bonus","Recorder":4}, {"Name":"Dividend bonus","Code":"Dividend bonus","Recorder":5}',GETUTCDATE(),'System',1)
end
GO



IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'PaymentAccountType' AND Object_ID = OBJECT_ID(N'Common.PayeeAccounts'))
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD PaymentAccountType NVARCHAR(50) NULL;
END

IF NOT EXISTS (SELECT * FROM Common.JsonList WHERE Name = 'PayeeAccountTypes')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code,Name,JsonData,CreatedDate, Createdby,ModifiedDate,ModifiedBy, Status)
    VALUES (NEWID(),'PayeeAccountTypes','PayeeAccountTypes','PayeeAccountTypes','PayeeAccountTypes','{"AccountTypes":[{"name":"savings","code":"savings","recorder":1},{"name":"checking","code":"checking","recorder":2}]}',GETDATE(),'System',GETDATE(),'System',1)
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'ProductOrders' AND COLUMN_NAME = 'IsBonusDistributed')
BEGIN
    ALTER TABLE [Member].[ProductOrders] ADD IsBonusDistributed bit NULL;
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Activity')
BEGIN
    CREATE TABLE [Common].[Activity]
    (
        Id UNIQUEIDENTIFIER NOT NULL,
        CustomerId UNIQUEIDENTIFIER NULL,
        TypeId UNIQUEIDENTIFIER NULL,
        Action NVARCHAR(100) NOT NULL,        -- E.g., "Login", "PasswordReset"
        ActionState NVARCHAR(100) NULL,       -- E.g., "Started", "Failed", "Succeeded"
        Info NVARCHAR(MAX) NULL,              -- Any detailed description or serialized metadata
        RetryCount INT NULL,                  -- Times retried (if applicable)
        Status NVARCHAR(50) NULL,             -- E.g., "Success", "Failure", "Blocked"
        CreatedAt DATETIME2(7) NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT [PK_Activity_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
Go

-----------06-05-25----------

  IF NOT EXISTS (SELECT * FROM Common.JsonList WHERE Name = 'TransactionTypesLookUp')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code,Name,JsonData,CreatedDate, Createdby,ModifiedDate,ModifiedBy, Status)
    VALUES (NEWID(),'Transactions','Transactions','TL','TransactionTypesLookUp','{"TransactionTypes":[{"Name":"All","Code":"all","Recorder":1},{"Name":"Deposit Crypto","Code":"depositcrypto","Recorder":2},{"Name":"Deposit Fiat","Code":"depositfiat","Recorder":3},{"Name":"Withdraw Crypto","Code":"withdrawcrypto","Recorder":4},{"Name":"Withdraw Fiat","Code":"withdrawfiat","Recorder":5},{"Name":"Account Creation","Code":"bankaccountcreation","Recorder":6},{"Name":"Bank Deposit Fiat","Code":"bankdepositfiat","Recorder":7},{"Name":"Bank Withdraw Fiat","Code":"bankwithdrawfiat","Recorder":8},{"Name":"Cards","Code":"cards","Recorder":9},{"Name":"Pay In","Code":"payin","Recorder":10},{"Name":"Payout Crypto","Code":"payoutcrypto","Recorder":11},{"Name":"Payout Fiat","Code":"payoutfiat","Recorder":12},{"Name":"Batch Payout","Code":"batchpayout","Recorder":13},{"Name":"Consume","Code":"consume","Recorder":14}]}',GETDATE(),'System',GETDATE(),'System',1)
END



 IF NOT EXISTS (SELECT * FROM Common.JsonList WHERE Name = 'TransactionScreen')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code,Name,JsonData,CreatedDate, Createdby,ModifiedDate,ModifiedBy, Status)
    VALUES (NEWID(),'TransactionScreen','TransactionScreen','TransactionScreen','TransactionScreen','{"TransactionScreens":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Vaults","Code":"Vaults","Recorder":2},{"Name":"Exchange","Code":"Exchange","Recorder":3},{"Name":"Banks","Code":"Banks","Recorder":4},{"Name":"Cards","Code":"Cards","Recorder":5},{"Name":"Payments","Code":"Payments","Recorder":6}]}',GETDATE(),'System',GETDATE(),'System',1)
END
GO

---------------------------------------------------Bonus script(07-05-2025)----------------------------------------------

IF NOT EXISTS (SELECT 1 FROM Configuration.BonusConfig WHERE Name='Dividend Bonus' and Code = 'DividendBonus')
BEGIN
    INSERT INTO Configuration.BonusConfig (Id, NetworkId, Name, Code, Method, IsCommonForAllCycle, RecOrder, IsMonthly)
    VALUES (NEWID(), (SELECT Id FROM Configuration.NetworkConfiguration WHERE Name = 'UniLevel'), 'Dividend Bonus','DividendBonus', 'ProductPurchase',0,1,1);
END
GO
 
IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (select Id from Configuration.BonusConfig where Name='Dividend Bonus' and Code='DividendBonus') AND Cycle = 1 AND Level = 1)
BEGIN
        INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, Level,[From],[To], Bonus, BonusType, Divident)
        VALUES (NEWID(),(select Id from Configuration.BonusConfig where Name='Dividend Bonus' and Code='DividendBonus'), 1,1,0,0,50,'%',1);
END
GO 

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'CommissionsMaster' AND COLUMN_NAME = 'DividendAmount')
BEGIN
    ALTER TABLE [Common].[CommissionsMaster] ADD DividendAmount decimal(18,2) NULL;
END
Go 

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'CommissionsMaster' AND COLUMN_NAME = 'ShareHolderAmount')
BEGIN
    ALTER TABLE [Common].[CommissionsMaster] ADD ShareHolderAmount int NULL;
END
Go
 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Finance' AND TABLE_NAME = 'Transaction'  AND COLUMN_NAME = 'DividendAmount')
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD DividendAmount decimal(18,2) NULL;
END
GO

---------------------------------------------------------------Order StateChange Script------------------------------------

IF EXISTS (SELECT 1 FROM [Common].[StateChange] WHERE Type = 'Order' AND FromState = 'Approved')
BEGIN
    UPDATE [Common].[StateChange] SET ToStates = 'Shipping,Cancelled' WHERE Type = 'Order' AND FromState = 'Approved';
END
GO

IF EXISTS (SELECT 1 FROM [Common].[StateChange] WHERE Type = 'Order' AND FromState = 'Ordered')
BEGIN
    UPDATE [Common].[StateChange] SET ToStates = 'Approved,Cancelled' WHERE Type = 'Order' AND FromState = 'Ordered';
END
GO

IF EXISTS (SELECT 1 FROM [Common].[StateChange] WHERE Type = 'Order' AND FromState = 'Shipping')
BEGIN
    UPDATE [Common].[StateChange] SET ToStates = 'Delivered,Cancelled' WHERE Type = 'Order' AND FromState = 'Shipping';
END
GO

--------------------------------------------------Permissions and CommissionsMaster Script---------------------------------

---------------------------Hide Menu Permissions from Mlm Admin(05-05-2025)-----------------------------------------

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Register' and ScreenName='Register' and Permissionkey='Admin_Register')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Register' and ScreenName='Register' and Permissionkey='Admin_Register';
end
GO
 
 if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Withdraw' and ScreenName='Withdraw' and Permissionkey='Admin_Withdraw')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Withdraw' and ScreenName='Withdraw' and Permissionkey='Admin_Withdraw';
end
GO

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Products' and Permissionkey='Admin_Settings_Products')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Products' and Permissionkey='Admin_Settings_Products';
end
GO

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Commissions' and Permissionkey='Admin_Settings_Commissions')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Commissions' and Permissionkey='Admin_Settings_Commissions';
end
GO

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Banks' and Permissionkey='Admin_Settings_Banks')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Banks' and Permissionkey='Admin_Settings_Banks';
end
GO

------------------------------(06-05-2025)naramax logo changes in templates-----------------------------------------------

IF EXISTS (SELECT 1 FROM [Common].[Template] WHERE [Code] = 'Forgot Password')
BEGIN
  UPDATE [Common].[Template]
  SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com" /><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin /><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet" /><style type="text/css">body,td,p{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto;}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px;" cellpadding="0" cellspacing="0"><tbody><tr><td style="border-bottom:1px solid #cdd7df;padding:12px 12px 28px"><img src="https://blazestoragespace.blob.core.windows.net/images/Naramax-logo-Light-theme.svg" alt="logo" style="width:200px;" /></td></tr><tr><td><table style="padding-top:28px;width:100%"><tbody><tr><td><p style="font-size:18px;font-weight:600">Hi {{userName}},</p></td></tr><tr><td style="color:#555e67;font-size:18px;font-weight:600;padding-bottom:7px;">We received a request to reset the password for your <strong>Naramax</strong> account.</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">If you made this request, please confirm the password change by clicking the button below:<p style="color:#555e67;font-size:16px;font-weight:400"></p></td></tr><tr><td style="text-align:center;padding-top:26px"><a href="{{callbackUrl}}" style="padding:10px 30px;background-color:#00c9ff;color:#000000;font-size:16px;font-weight:600;border-radius:5px;text-decoration:none;">Confirm Password Reset</a></td></tr><tr><td style="padding-top:26px"><p style="margin:0;color:#555e67;font-size:14px;font-weight:400;line-height:21px;text-align:start;">Or you can copy and paste the following link into your browser:<br /><a href="{{link}}" style="color:#0077cc">{{link}}</a></p><p style="margin:0;color:#555e67;font-size:14px;font-weight:400;line-height:21px;text-align:start;padding-top:10px;">This link will expire in 24 hours. If it does, you''ll need to request a new one.</p><p style="margin:0;color:#555e67;font-size:14px;font-weight:400;line-height:21px;text-align:start;padding-top:10px;">If you didn''t request this change, you can safely ignore this email. For any issues or questions, just reply to this message — we''re happy to help.</p><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px;text-align:start;padding-top:10px;">Thanks!<br /><strong>{{Tenant}}</strong></p></td></tr></tbody></table></td></tr></tbody></table></body></html>
'  WHERE [Code] = 'Forgot Password';
END
GO


if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin'))
begin
update Security.RolePermission set IsAnalytics=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin')
end
GO

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Dashboard' and ScreenName='Dashboard' and Permissionkey='Admin_Dashboard')
begin
update Security.RolePermission set IsEnabled=1,Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}' where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin')and FeatureName='Dashboard' and ScreenName='Dashboard' and Permissionkey='Admin_Dashboard';
end
GO

if exists(select * from Common.TenantConfigurations where Name='Bonus Types')
begin
update Common.TenantConfigurations set ValueorJson='[{"Name":"All","Code":"All","Recorder":1},{"Name":"Level Bonus","Code":"Level Bonus","Recorder":2},{"Name":"Group Bonus","Code":"GDB","Recorder":3},{"Name":"Consumer Bonus","Code":"Consumer Bonus","Recorder":4},{"Name":"Dividend Bonus","Code":"Dividend Bonus","Recorder":5}]' where Name='Bonus Types'
end
go

IF EXISTS (SELECT 1 FROM [Common].[Template] WHERE [Code] = 'Verify Email')
BEGIN
  UPDATE [Common].[Template]
  SET TemplateContent = '<!DOCTYPE html><html><head><meta charset="UTF-8"/><title>Verify Your Email</title></head><body style="font-family:Arial,sans-serif;background-color:#f4f4f4;padding:20px;"><table width="100%" cellpadding="0" cellspacing="0" style="max-width:600px;margin:auto;background-color:#ffffff;border-radius:6px;box-shadow:0 0 10px rgba(0,0,0,0.1);"><tr><td style="padding:20px;"><h2 style="color:#333333;">Hi [User Name],</h2><p style="font-size:14px;color:#555555;">Thanks for signing up with <strong>Naramax</strong>!</p><p style="font-size:14px;color:#555555;">To complete your registration and activate your account, please verify your email address by clicking the button below:</p><p style="text-align:center;margin:30px 0;"><a href="[Verification Link]" style="background-color:#007bff;color:#ffffff;padding:12px 20px;text-decoration:none;border-radius:5px;font-size:16px;">Verify Email Address</a></p><p style="font-size:14px;color:#777777;">If the button above doesn''t work, please copy and paste the following link into your web browser:</p><p style="color:#777777;width:600px;display:inline-block;word-break:break-word;">[Verification Link]</p><p style="font-size:14px;color:#777777;">This link is valid for 24 hours. After that, you may need to request a new verification link.</p><p style="font-size:14px;color:#777777;">If you did not sign up for an account with Artha tech, please disregard this email. No further action is needed.</p><br/><p style="font-size:14px;color:#555555;">Thanks,<br/><strong>[Tenant]</strong></p></td></tr></table></body></html>' WHERE [Code] = 'Verify Email';
END
GO

-----------------------------------------------------------12-05-2025-------------------------------------------------------

if exists(SELECT * FROM Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'As' AND AppName = 'Admin') and FeatureName='Customers' and ScreenName='Customers' and Permissionkey='Admin_Customers')
begin
update Security.RolePermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Network","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Genealogy","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Bonus","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}' WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'As' AND AppName = 'Admin') and FeatureName='Customers' and ScreenName='Customers' and Permissionkey='Admin_Customers'
end 
go
 
if exists(SELECT * FROM Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'As' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Roles' and Permissionkey='Admin_Settings_Roles')
begin
update Security.RolePermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""}],"Tabs":[]}' WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'As' AND AppName = 'Admin') and FeatureName='Settings' and ScreenName='Roles' and Permissionkey='Admin_Settings_Roles'
end 
go

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Reports' and ScreenName='Reports' and Permissionkey='Admin_Reports')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Reports' and ScreenName='Reports' and Permissionkey='Admin_Reports';
end
GO

if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Cases' and ScreenName='Cases' and Permissionkey='Admin_Cases')
begin
update Security.RolePermission set IsEnabled=0 where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Cases' and ScreenName='Cases' and Permissionkey='Admin_Cases';
end
GO

------------------------------------------------Commissions Script--------------------------------------


IF EXISTS (SELECT 1 FROM [Common].[CommissionsMaster] WHERE Name = 'NX Hero')
BEGIN
update [Common].[CommissionsMaster] set DividendAmount=16,ShareHolderAmount=1 where name='NX Hero'
END
GO
 
IF EXISTS (SELECT 1 FROM [Common].[CommissionsMaster] WHERE Name = 'NX Mighty')
BEGIN
update [Common].[CommissionsMaster] set DividendAmount=16,ShareHolderAmount=1 where name='NX Mighty'
END
GO
 
IF EXISTS (SELECT 1 FROM [Common].[CommissionsMaster] WHERE Name = 'NX Supreme')
BEGIN
update [Common].[CommissionsMaster] set DividendAmount=35,ShareHolderAmount=2 where name='NX Supreme'
END
GO
 
IF EXISTS (SELECT 1 FROM [Common].[CommissionsMaster] WHERE Name = 'NX Ultimate')
BEGIN
update [Common].[CommissionsMaster] set DividendAmount=54,ShareHolderAmount=3 where name='NX Ultimate'
END
GO