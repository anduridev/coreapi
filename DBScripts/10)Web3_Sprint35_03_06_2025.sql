IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Member'  AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'Web3AccountId')
BEGIN
    ALTER TABLE Member.Customer ADD Web3AccountId NVARCHAR(50);
END


IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_NAME = 'Web3CallBackLogs')
BEGIN
CREATE TABLE [dbo].[Web3CallBackLogs]
(
       [Id]  uniqueidentifier NOT NULL, --newid
       [AppName] nvarchar(20)     NULL, --web3
       [Type] nvarchar(20)        NULL, --moralis
	   [Amount]  decimal(36,18)   NULL, --amount
       [TxHash] nvarchar(100)     NULL, --hash
       [Payload] nvarchar(max)    NULL, --payload
       [Status] nvarchar(20)      NULL, --approve or pending
       [CreatedDate] datetime2(7) NULL, --date
       CONSTRAINT [PK_Web3CallBackLogs_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
)
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerCoupons' AND COLUMN_NAME = 'Remarks')
BEGIN
    ALTER TABLE Member.CustomerCoupons ADD Remarks NVARCHAR(255);
END

-----------------------------------------------Role Permissions----------------------------------------------

IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Shop' AND ScreenName='Shop')
BEGIN
update Security.RolePermission set IsEnabled=1 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Shop' AND ScreenName='Shop';
END
GO

IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Coupons' AND ScreenName='Coupons')
BEGIN
update Security.RolePermission set IsEnabled=1 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Coupons' AND ScreenName='Coupons';
END
GO

IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='My Accounts' AND ScreenName='My Accounts')
BEGIN
update Security.RolePermission set IsEnabled=1 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='My Accounts' AND ScreenName='My Accounts';
END
GO


IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Register' AND ScreenName='Register')
BEGIN
update Security.RolePermission set IsEnabled=1 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Register' AND ScreenName='Register';
END
GO