IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'AS')
      AND [AppName] = N'Admin'AND [FeatureName] = N'Loyality'  AND [ScreenName] = N'Loyality'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'AS'), N'Admin', N'Loyality', N'Loyality', 1,
        'null', N'Admin_Loyality', 1, 15, GETUTCDATE(), N'System', NULL, NULL, N'/loyality', N'icon loyality', NULL )
END
GO



IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Employee')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Loyality'  AND [ScreenName] = N'Loyality'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Employee'), N'Customer', N'Loyality', N'Loyality', 1,
        'null', N'Customer_Loyality', 1, 15, GETUTCDATE(), N'System', NULL, NULL, N'/loyality', N'icon loyality', NULL )
END
GO

IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Business')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Loyality'  AND [ScreenName] = N'Loyality'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Business'), N'Customer', N'Loyality', N'Loyality', 1,
        'null', N'Customer_Loyality', 1, 15, GETUTCDATE(), N'System', NULL, NULL, N'/loyality', N'icon loyality', NULL )
END
GO


IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Affilaite')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Loyality'  AND [ScreenName] = N'Loyality'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Affilaite'), N'Customer', N'Loyality', N'Loyality', 1,
        'null', N'Customer_Loyality', 1, 15, GETUTCDATE(), N'System', NULL, NULL, N'/loyality', N'icon loyality', NULL )
END
GO



IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Personal')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Loyality'  AND [ScreenName] = N'Loyality'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Personal'), N'Customer', N'Loyality', N'Loyality', 1,
        'null', N'Customer_Loyality', 1, 15, GETUTCDATE(), N'System', NULL, NULL, N'/loyality', N'icon loyality', NULL )
END
GO
IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Employee')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Rewards'  AND [ScreenName] = N'Rewards'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Employee'), N'Customer', N'Rewards', N'Rewards', 1,
        'null', N'Customer_Rewards', 1, 35, GETUTCDATE(), N'System', NULL, NULL, N'/rewards', N'icon Rewards', NULL )
END
GO

IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Business')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Rewards'  AND [ScreenName] = N'Rewards'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Business'), N'Customer', N'Rewards', N'Rewards', 1,
        'null', N'Customer_Rewards', 1, 35, GETUTCDATE(), N'System', NULL, NULL, N'/rewards', N'icon rewards', NULL )
END
GO


IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission]  WHERE [RoleId] = (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Affilaite')
      AND [AppName] = N'Customer'AND [FeatureName] = N'Loyality'  AND [ScreenName] = N'Loyality'
)
BEGIN
    INSERT INTO [Security].[RolePermission] (
        [Id], [RoleId], [AppName], [FeatureName], [ScreenName], [IsEnabled],
        [Permissions], [Permissionkey], [Status], [RecOrder],
        [CreatedDate], [CreatedBy], [ModifiedDate], [ModifiedBy],
        [Path], [ClassName], [IsAnalytics])
    VALUES (  NEWID(), (SELECT [Id] FROM [Security].[Role] WHERE [Role] = 'Affilaite'), N'Customer', N'Loyality', N'Loyality', 1,
        'null', N'Customer_Loyality', 1, 35, GETUTCDATE(), N'System', NULL, NULL, N'/loyality', N'icon loyality', NULL )
END
GO

IF NOT EXISTS (
SELECT 1
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'Finance'
AND TABLE_NAME = 'CryptoSweeping'
AND COLUMN_NAME = 'IsGasFilled'
)
BEGIN
ALTER TABLE Finance.CryptoSweeping
ADD IsGasFilled BIT NOT NULL DEFAULT 0;
END
 
update common.TenantConfigurations set ValueorJson='{"IsSweepCrypto":"false"},{"IsDepositSweep":"false"}' where name ='AutoSweep'