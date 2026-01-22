IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Member'  AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'Web3AccountId')
BEGIN
    ALTER TABLE Member.Customer ADD Web3AccountId NVARCHAR(50);
END

-------------------------------------Role Permissions,[CommissionsMaster] ----------------------------------------------

IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Coupons' AND ScreenName='Coupons')
BEGIN
update Security.RolePermission set IsEnabled=0 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Coupons' AND ScreenName='Coupons';
END
GO


IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='My Accounts' AND ScreenName='My Accounts')
BEGIN
update Security.RolePermission set IsEnabled=0 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='My Accounts' AND ScreenName='My Accounts';
END
GO



IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Register' AND ScreenName='Register')
BEGIN
update Security.RolePermission set IsEnabled=0 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Register' AND ScreenName='Register';
END
GO


IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Network' AND ScreenName='Network')
BEGIN
update Security.RolePermission set IsEnabled=0 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Network' AND ScreenName='Network';
END
GO


IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Dashboard' AND ScreenName='Dashboard')
BEGIN
update Security.RolePermission set IsEnabled=0 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Dashboard' AND ScreenName='Dashboard';
END
GO


IF EXISTS(SELECT 1 FROM Security.RolePermission WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Shop' AND ScreenName='Shop')
BEGIN
update Security.RolePermission set IsEnabled=0 WHERE RoleId=(select Id from Security.Role where Role='Personal') AND  AppName='Customer' AND FeatureName='Shop' AND ScreenName='Shop';
END
GO

------------------------------------------------------30-05-2025------------------------------------------------------------

IF EXISTS (SELECT 1 FROM [Common].[CommissionsMaster] WHERE Name = 'NX Hero')
BEGIN
    UPDATE [Common].[CommissionsMaster] SET Name = 'Free', Type = 'Personal' WHERE Name = 'NX Hero';
END
GO

IF EXISTS (SELECT 1 FROM [Common].[Commissions] WHERE MembershipType = 'NX Hero')
BEGIN
    UPDATE [Common].[Commissions] SET MembershipType = 'Free' WHERE MembershipType = 'NX Hero';
END
GO

IF NOT EXISTS (SELECT 1 FROM [Master].[WalletConfigurations] WHERE Provider = 'FireBlocks' AND WalletCode='USDT' AND Network='BEP-20')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] 
        ([Id], [Provider], [WalletCode], [Network], [WalletName], [CoinNetworkId], [CurrencyType], [Logo], [Status], [IsDefault], [IbBlockChainId])
    VALUES 
        (NEWID(), 'FireBlocks', 'USDT', 'BEP-20', 'Tether', 'USDT_BSC_TEST', 'Crypto', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usdtclr.svg', 1, 0, NULL);
END
GO

IF EXISTS (SELECT 1 FROM [Master].[ProviderAccounts] WHERE WalletType = 'CardFee')
BEGIN
	update [Master].[ProviderAccounts] set CoinNetworkId='USDT_BSC_TEST',Network='BEP-20' where WalletType='CardFee'
	update [Master].[ProviderAccounts] set CoinNetworkId='USDT_BSC_TEST',Network='BEP-20',ProviderAddress='0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D',OutProviderAddress='0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D' where WalletType='CardFee'
END
GO

IF EXISTS (SELECT 1 FROM [Master].[Products] WHERE Name = 'GrabPay debit card')
BEGIN
    UPDATE [Master].[Products] SET CoinNetworkId = 'USDT_BSC_TEST' WHERE Name = 'GrabPay debit card';
END
GO

IF EXISTS (SELECT * FROM [Master].[ProductPairs] WHERE Id='8B5D9EB6-B1CF-48E9-AFA3-B562DF6D77AD')
BEGIN
    UPDATE [Master].[ProductPairs] SET CoinNetworkId = 'USDT_BSC_TEST',Network='BEP-20',PairName='USDT-BEP-20',ProviderAddress='0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D' WHERE Id='8B5D9EB6-B1CF-48E9-AFA3-B562DF6D77AD';
END
GO