IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'member' AND TABLE_NAME = 'customer' AND COLUMN_NAME = 'VaultAccountId')
BEGIN
    ALTER TABLE member.customer ALTER COLUMN VaultAccountId NVARCHAR(800)
END
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'master' AND TABLE_NAME = 'Merchants' AND COLUMN_NAME = 'VaultAccountId')
BEGIN
    ALTER TABLE master.Merchants ALTER COLUMN VaultAccountId NVARCHAR(800)
END
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Finance' AND TABLE_NAME = 'CryptoSweeping'
      AND COLUMN_NAME = 'SourceVaultAccountId')
BEGIN
    ALTER TABLE Finance.CryptoSweeping ALTER COLUMN SourceVaultAccountId NVARCHAR(100)
END
GO

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'TransactionStatus') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
	ALTER TABLE [Finance].[Transaction] ADD TransactionStatus nvarchar(50) null
END
GO

-----05-06-2025--------------

IF EXISTS ( SELECT 1FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'WalletConfigurations'AND COLUMN_NAME = 'IbBlockChainId')
BEGIN
    EXEC sp_rename 'Master.WalletConfigurations.IbBlockChainId', 'DfnsCoinCode', 'COLUMN';
END

IF EXISTS ( SELECT 1FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerWallet'AND COLUMN_NAME = 'IbBlockChainId')
BEGIN
    EXEC sp_rename 'Member.CustomerWallet.IbBlockChainId', 'DfnsCoinCode', 'COLUMN';
END


IF EXISTS ( SELECT 1FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products'AND COLUMN_NAME = 'IbBlockChainId')
BEGIN
    EXEC sp_rename 'Master.Products.IbBlockChainId', 'DfnsCoinCode', 'COLUMN';
END



----------------------WalletConfigurations insertion-------------------------

 
if not exists (select * from Master.WalletConfigurations where provider='Dfns' and walletcode='USDT')
begin
	insert into Master.WalletConfigurations
	values(NEWID(),'Dfns','USDT','TRC-20','Tether','TronNile','Crypto','https://devdottstoragespace.blob.core.windows.net/arthaimages/usdtclr.svg',1,1,'USDT')
end
GO

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE CurrencyType = 'crypto' AND Provider = 'FireBlocks')
BEGIN
    UPDATE Master.WalletConfigurations SET Status = 0 WHERE CurrencyType = 'crypto' AND Provider = 'FireBlocks'
END
GO

IF EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'CompanyConfiguration')
BEGIN
    UPDATE [Common].[TenantConfigurations]
    SET ValueorJson = '[{"AddressType":"CardCollectionVault","VaultId":"wa-167oa-60ejt-9e4qorjnufvi9brf","Coin":"USDT","NetWork":"TRC-20","NetworkId":"Trc20","Address":"TAM9XFmGTLWgGNgZw3eXwaXmLqEExLtzFd"},{"AddressType":"CardCollectionVault","VaultId":"7163","Coin":"USDT","NetWork":"POLYGON","NetworkId":"LINK_AMOY_POLYGON_TEST_37NI","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"GasStation","VaultId":"wa-5rn39-phjo1-8f4ruuookfjvvovn","Amount":"30","Coin":"TRX","NetWork":"TRC-20","NetworkId":"NileTRX","Address":"TSLczy1P9NSrQJ642oikjXmS1m2BGGfuqi"},{"AddressType":"ProfitWallet","VaultId":"7291","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TL6sJvv5U9DxHViVS18Vs3P1eDiDqNk86B"},{"AddressType":"GasStation","VaultId":"6802","Amount":"2","Coin":"POL","NetWork":"POLYGON","NetworkId":"AMOY_POLYGON_TEST","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"}]'
    WHERE Name = 'CompanyConfiguration'
END
GO

IF EXISTS (SELECT 1 FROM master.Products WHERE type = 'depositcrypto' AND network = 'TRC-20')
BEGIN
    UPDATE master.Products SET coinnetworkid = 'TronNile', IbBlockChainId = 'USDT' WHERE type = 'depositcrypto' AND network = 'TRC-20'
END
GO

IF EXISTS (SELECT 1 FROM master.Products WHERE type = 'withdrawcrypto' AND network = 'TRC-20')
BEGIN
    UPDATE master.Products SET coinnetworkid = 'Trc20', IbBlockChainId = 'USDT' WHERE type = 'withdrawcrypto' AND network = 'TRC-20'
END
GO

IF EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE name = 'ApprovalProcess')
BEGIN
    UPDATE [Common].[TenantConfigurations] 
    SET ValueorJson = '{"IsCryptoWithdrawAdminApprovalRequired":false,"IsFiatWithdrawAdminApprovalRequired":true,"IsCryptoDepositAdminApprovalRequired":true,"IsFiatDepositAdminApprovalRequired":false}'
    WHERE name = 'ApprovalProcess'
END
GO