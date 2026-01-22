IF EXISTS ( SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'WalletConfigurations'AND COLUMN_NAME = 'DfnsCoinCode')
BEGIN
    EXEC sp_rename 'Master.WalletConfigurations.DfnsCoinCode', 'DfnsCoinNetwork', 'COLUMN';
END

IF EXISTS ( SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerWallet'AND COLUMN_NAME = 'DfnsCoinCode')
BEGIN
    EXEC sp_rename 'Member.CustomerWallet.DfnsCoinCode', 'DfnsCoinNetwork', 'COLUMN';
END
GO

IF EXISTS ( SELECT 1FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products'AND COLUMN_NAME = 'DfnsCoinCode')
BEGIN
    EXEC sp_rename 'Master.Products.DfnsCoinCode', 'DfnsCoinNetwork', 'COLUMN';
END
GO
-- 1. Master.WalletConfigurations.ContractAddress
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'ContractAddress' AND Object_ID = Object_ID(N'Master.WalletConfigurations'))
BEGIN
    ALTER TABLE Master.WalletConfigurations ADD ContractAddress NVARCHAR(100) NULL;
END
GO

-- 2. Member.CustomerWallet.ContractAddress
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'ContractAddress' AND Object_ID = Object_ID(N'Member.CustomerWallet')
)
BEGIN
    ALTER TABLE Member.CustomerWallet ADD ContractAddress NVARCHAR(100) NULL;
END
GO

-- 3. Finance.CryptoSweeping.ContractAddress
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'ContractAddress' AND Object_ID = Object_ID(N'Finance.CryptoSweeping')
)
BEGIN
    ALTER TABLE Finance.CryptoSweeping ADD ContractAddress NVARCHAR(100) NULL;
END
GO
---------------------------------------Wallet Configurations-----------------------------------

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE Provider = 'Dfns' AND Network = 'TRC-20')
BEGIN
    UPDATE Master.WalletConfigurations SET ContractAddress = 'TXYZopYRdj2D9XRtbG411XZZ3kM5VkAeBf', DfnsCoinNetwork = 'Trc20'
    WHERE Provider = 'Dfns' AND Network = 'TRC-20';
END
GO

-- 2. Update for BEP-20 network
IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE Provider = 'Dfns' AND Network = 'BEP-20')
BEGIN
    UPDATE Master.WalletConfigurations SET ContractAddress = '0x337610d27c682e347c9cd60bd4b3b107c9d34ddd',DfnsCoinNetwork = 'Erc20' WHERE Provider = 'Dfns' AND Network = 'BEP-20';
END
GO

IF EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'CompanyConfiguration')
BEGIN
    UPDATE [Common].[TenantConfigurations]
    SET ValueorJson = '[{"AddressType":"CardCollectionVault","VaultId":"wa-167oa-60ejt-9e4qorjnufvi9brf","Coin":"USDT","NetWork":"TRC-20","NetworkId":"Trc20","Address":"TAM9XFmGTLWgGNgZw3eXwaXmLqEExLtzFd"},{"AddressType":"CardCollectionVault","VaultId":"7163","Coin":"USDT","NetWork":"POLYGON","NetworkId":"LINK_AMOY_POLYGON_TEST_37NI","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"CardCollectionVault","VaultId":"wa-22sbh-uho3o-8egpdnu49cduvg4g","Coin":"USDT","NetWork":"BEP-20","NetworkId":"TestBNB","Address":"0xa57f26da27857e6f3b2df44f3731b91885c4b35e"},{"AddressType":"GasStation","VaultId":"wa-5rn39-phjo1-8f4ruuookfjvvovn","Amount":"30","Coin":"TRX","NetWork":"TRC-20","NetworkId":"NileTRX","Address":"TSLczy1P9NSrQJ642oikjXmS1m2BGGfuqi"},{"AddressType":"ProfitWallet","VaultId":"7291","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TL6sJvv5U9DxHViVS18Vs3P1eDiDqNk86B"},{"AddressType":"GasStation","VaultId":"6802","Amount":"2","Coin":"POL","NetWork":"POLYGON","NetworkId":"AMOY_POLYGON_TEST","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"GasStation","VaultId":"wa-113m1-2hb9m-8fbq5gtv38tlvuqj","Amount":"0.05","Coin":"USDT","NetWork":"BEP-20","NetworkId":"TestBNB","Address":"0xb38ec7d53574d6c8a786d252852d1dc2b72833e5"}]'
    WHERE Name = 'CompanyConfiguration';
END
GO

IF EXISTS (SELECT 1 FROM master.Products WHERE type = 'withdrawcrypto' AND Network = 'BEP-20')
BEGIN
    UPDATE master.Products SET CoinNetworkId = 'BscTestnet' WHERE type = 'withdrawcrypto' AND Network = 'BEP-20';
END
GO