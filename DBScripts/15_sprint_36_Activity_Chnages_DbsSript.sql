
------------------ConcurrencyStamp------------------


IF NOT EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE Name = N'ConcurrencyStamp' 
      AND Object_ID = Object_ID(N'Member.CustomerWallet')
)
BEGIN
    ALTER TABLE Member.CustomerWallet 
    ADD [ConcurrencyStamp] NVARCHAR(36) NULL 
        CONSTRAINT DF_CustomerWallet_ConcurrencyStamp DEFAULT NEWID()
END



IF NOT EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE Name = N'ConcurrencyStamp' 
      AND Object_ID = Object_ID(N'Member.CustomerWalletMaster')
)
BEGIN
    ALTER TABLE Member.CustomerWalletMaster 
    ADD [ConcurrencyStamp] NVARCHAR(36) NULL 
        CONSTRAINT DF_CustomerWalletMaster_ConcurrencyStamp DEFAULT NEWID()
END




--------------------------------------RolePermission--------------------------------------

IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] RP JOIN [Security].[Role] R ON RP.RoleId = R.Id
    WHERE R.Role = 'AS' AND RP.FeatureName = 'Loyalty' AND RP.ScreenName = 'Loyalty')
BEGIN
    INSERT INTO [Security].[RolePermission] (Id, RoleId,AppName, FeatureName,ScreenName,IsEnabled,Permissions,
        Status,CreatedDate, CreatedBy,RecOrder,Permissionkey)
    VALUES (NEWID(),(SELECT Id FROM [Security].[Role] WHERE Role = 'AS'),'Admin',
        'Loyalty','Loyalty', 1,'{"tabs":[{"name":"Reward Rules","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Quests Builder","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Mystery Boxes","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Tier Config","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}',1,GETDATE(),'System',26,'Admin_Loyalty' );
END




------------------Loyalty(Rewards)----Permissions----
IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] rp JOIN [Security].[Role] r ON rp.RoleId = r.Id
    WHERE r.Role = 'Personal' AND rp.Permissionkey = 'Customer_Rewards')
BEGIN
 Insert into [Security].[RolePermission](Id,RoleId,AppName,FeatureName,ScreenName,IsEnabled,Permissions,Status,CreatedDate,CreatedBy,RecOrder,Permissionkey)
values(NEWID(),(select id from Security.Role where role='Personal'),'Customer','Rewards','Rewards',1,'{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Home","isEnabled":true,"icon":""},{"name":"Quests","isEnabled":true,"icon":""},{"name":"Rewards","isEnabled":true,"icon":""}]}',1,GETDATE(),'System',41,'Customer_Rewards')
END



IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] rp JOIN [Security].[Role] r ON rp.RoleId = r.Id
    WHERE r.Role = 'Business' AND rp.Permissionkey = 'Customer_Rewards')
BEGIN
Insert into [Security].[RolePermission](Id,RoleId,AppName,FeatureName,ScreenName,IsEnabled,Permissions,Status,CreatedDate,CreatedBy,RecOrder,Permissionkey)
values(NEWID(),(select id from Security.Role where role='Business'),'Customer','Rewards','Rewards',1,'{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Home","isEnabled":true,"icon":""},{"name":"Quests","isEnabled":true,"icon":""},{"name":"Rewards","isEnabled":true,"icon":""}]}',1,GETDATE(),'System',311,'Customer_Rewards')
END



IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] rp JOIN [Security].[Role] r ON rp.RoleId = r.Id
    WHERE r.Role = 'Affiliate' AND rp.Permissionkey = 'Customer_Rewards')
BEGIN
Insert into [Security].[RolePermission](Id,RoleId,AppName,FeatureName,ScreenName,IsEnabled,Permissions,Status,CreatedDate,CreatedBy,RecOrder,Permissionkey)
values(NEWID(),(select id from Security.Role where role='Affiliate'),'Customer','Rewards','Rewards',1,'{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Home","isEnabled":true,"icon":""},{"name":"Quests","isEnabled":true,"icon":""},{"name":"Rewards","isEnabled":true,"icon":""}]}',1,GETDATE(),'System',51,'Customer_Rewards')
END