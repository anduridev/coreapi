

IF  EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'CoinNetworkId' AND Object_ID = OBJECT_ID('[Master].[WalletConfigurations]'))
BEGIN
	ALTER TABLE [Master].[WalletConfigurations]
	ALTER COLUMN [CoinNetworkId] NVARCHAR(200);
end

IF  not EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'UtilaNetwork' AND Object_ID = OBJECT_ID('[Master].[WalletConfigurations]'))
BEGIN
	ALTER TABLE [Master].[WalletConfigurations]
	ADD UtilaNetwork NVARCHAR(50);
end

IF  EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'CoinNetworkId' AND Object_ID = OBJECT_ID('finance.CryptoSweeping'))
BEGIN
	ALTER TABLE finance.CryptoSweeping
	ALTER COLUMN [CoinNetworkId] NVARCHAR(200);
end


update master.WalletConfigurations set status = 2 where currencytype='Crypto' and provider ='FireBlocks'



IF NOT EXISTS (SELECT * FROM [Master].[WalletConfigurations] WHERE WalletCode = 'USDT' AND Provider = 'Utila' and Network='TRC-20')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] (Id, Provider, WalletCode, Network, WalletName, CoinNetworkId, CurrencyType, Logo, Status, IsDefault, DfnsCoinNetwork, DfnsCoinCode, ContractAddress, SelfSignedMaxValue, SelfSignedToAddress, SelfSignedMinValue,Type, UtilaNetwork)
    VALUES (NEWID(), 'Utila', 'USDT', 'TRC-20', 'Tether', 'assets/trc20.tron-testnet-shasta.TG3XXyExBkPp9nzdajDZsozEu4BkaSJozs', 'Crypto', 'https://devtstarthaone.blob.core.windows.net/arthaimages/usdtclr.svg', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL,'Crypto','networks/tron-testnet-shasta');
END

IF NOT EXISTS (SELECT * FROM [Master].[WalletConfigurations] WHERE WalletCode = 'USDT' AND Provider = 'Utila' and Network='ERC-20')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] (Id, Provider, WalletCode, Network, WalletName, CoinNetworkId, CurrencyType, Logo, Status, IsDefault, DfnsCoinNetwork, DfnsCoinCode, ContractAddress, SelfSignedMaxValue, SelfSignedToAddress, SelfSignedMinValue,Type, UtilaNetwork)
    VALUES (NEWID(), 'Utila', 'USDT', 'ERC-20', 'Tether', 'assets/erc20.ethereum-testnet-sepolia.0x1c7D4B196Cb0C7B01d743Fbc6116a902379C7238', 'Crypto', 'https://devtstarthaone.blob.core.windows.net/arthaimages/usdtclr.svg', 1, 0, NULL, NULL, NULL, NULL, NULL, NULL,'Crypto','networks/ethereum-testnet-sepolia');
END

IF NOT EXISTS (SELECT * FROM [Master].[WalletConfigurations] WHERE WalletCode = 'USDC' AND Provider = 'Utila' and Network='ERC-20')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] (Id, Provider, WalletCode, Network, WalletName, CoinNetworkId, CurrencyType, Logo, Status, IsDefault, DfnsCoinNetwork, DfnsCoinCode, ContractAddress, SelfSignedMaxValue, SelfSignedToAddress, SelfSignedMinValue,Type, UtilaNetwork)
    VALUES (NEWID(), 'Utila', 'USDC', 'ERC-20', 'Tether', 'assets/erc20.ethereum-testnet-sepolia.0x1c7D4B196Cb0C7B01d743Fbc6116a902379C7238', 'Crypto', 'https://devtstarthaone.blob.core.windows.net/arthaimages/usdc-coin.svg', 1, 0, NULL, NULL, NULL, NULL, NULL, NULL,'Crypto','networks/ethereum-testnet-sepolia');
END




IF NOT EXISTS (SELECT * FROM [Master].[WalletConfigurations] WHERE WalletCode = 'BTC' AND Provider = 'Utila' and Network='BTC')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] (Id, Provider, WalletCode, Network, WalletName, CoinNetworkId, CurrencyType, Logo, Status, IsDefault, DfnsCoinNetwork, DfnsCoinCode, ContractAddress, SelfSignedMaxValue, SelfSignedToAddress, SelfSignedMinValue,Type, UtilaNetwork)
    VALUES (NEWID(), 'Utila', 'BTC', 'BTC', 'Bitcoin', 'assets/trc20.tron-testnet-shasta.TG3XXyExBkPp9nzdajDZsozEu4BkaSJozs', 'Crypto', 'https://devtstarthaone.blob.core.windows.net/arthaimages/BTC.svg', 1, 0, NULL, NULL, NULL, NULL, NULL, NULL,'Crypto','networks/bitcoin-testnet');
END

IF NOT EXISTS (SELECT * FROM [Master].[WalletConfigurations] WHERE WalletCode = 'ETH' AND Provider = 'Utila' and Network='ERC-20')
BEGIN
    INSERT INTO [Master].[WalletConfigurations] (Id, Provider, WalletCode, Network, WalletName, CoinNetworkId, CurrencyType, Logo, Status, IsDefault, DfnsCoinNetwork, DfnsCoinCode, ContractAddress, SelfSignedMaxValue, SelfSignedToAddress, SelfSignedMinValue,Type, UtilaNetwork)
    VALUES (NEWID(), 'Utila', 'ETH', 'ERC-20', 'Ethereum',  'assets/trc20.tron-testnet-shasta.TG3XXyExBkPp9nzdajDZsozEu4BkaSJozs', 'Crypto', 'https://rapidzstoragespacetst.blob.core.windows.net/images/ETH.svg', 1, 0, NULL, NULL, NULL, NULL, NULL, NULL,'Crypto','networks/ethereum-testnet-sepolia');
END




IF  EXISTS ( SELECT * from common.TenantConfigurations where name ='CompanyConfiguration')
BEGIN
update common.TenantConfigurations set ValueorJson='[{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"TRC-20","NetworkId":"assets/trc20.tron-testnet-shasta.TG3XXyExBkPp9nzdajDZsozEu4BkaSJozs","Address":"TDBkmzNvLy3RvJhY8deupLSG5p2W1niDjo","NativeGasAmount":"0"},{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0x0Fd9e8d3aF1aaee056EB9e802c3A762a667b1904"},{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"POLYGON","NetworkId":"LINK_AMOY_POLYGON_TEST_37NI","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"30","Coin":"TRX","NetWork":"TRC-20","NetworkId":"assets/native.tron-testnet-shasta","Address":"TX5BnGg6E8ufYXaSC71H8xSs5wKVamNd4r"},{"AddressType":"ProfitWallet","VaultId":"7291","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TL6sJvv5U9DxHViVS18Vs3P1eDiDqNk86B"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"2","Coin":"POL","NetWork":"POLYGON","NetworkId":"AMOY_POLYGON_TEST","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1qmny9550p8ljg957nw3tx2ttrjs0pzg33jvd2l8","NativeGasAmount":"0.001"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426","NativeGasAmount":"0.001"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TDBkmzNvLy3RvJhY8deupLSG5p2W1niDjo"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST5_X1XS","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1q5kceqv92zmlw4cp8acvnq3a4q9ylqaxhkeg6e5"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ETH-AETH_RIN","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ARBITRUM_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ARBITRUM_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ETH-AETH_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"30","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ETH-AETH_RIN","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"30","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ETH-AETH_SEPOLIA","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"FiatRepublicMasterAccount","VaultId":"","Amount":"","Coin":"USD","NetWork":"","NetworkId":"","Address":"fac_xpn6le15j4pe0v9jo4"},{"AddressType":"WithdrawVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TDBkmzNvLy3RvJhY8deupLSG5p2W1niDjo"},{"AddressType":"WithdrawVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0xA00c8Be27c9B075a5aD6Dc28cDcAAB61D34149ad"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Amount":"30","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"WithdrawVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0xA00c8Be27c9B075a5aD6Dc28cDcAAB61D34149ad"}]' where name ='CompanyConfiguration'
end

update master.Products set  supportedactions  ='WITHDRAWFIAT,DEPOSITFIAT' where type ='POOLEDFIAT' and name='usd'

update master.Products set  status  =2 where type ='crypto' and name in ('MYRC','XSGD')


IF  EXISTS ( SELECT * from master.WalletConfigurations where currencytype='Crypto' and provider='utila' and network='TRC-20')
BEGIN
update master.WalletConfigurations set ProviderGasCoinId = 'assets/native.tron-testnet-shasta' where currencytype='Crypto' and provider='utila' and network='TRC-20'
end


IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE   Code='BTC' AND Network='BTC')
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo, CreatedDate, UserCreated, State, Status, RecOrder,SupportedActions,AppName,Type,Remarks)
    VALUES (NEWID(),'FireBlocks','BTC','BTC', 'BTC','BTC','BTC_TEST','Crypto', 'https://devtstarthaone.blob.core.windows.net/arthaimages/BTC.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,BUY,SELL','Wallets,Exchange','Crypto','<p>       Crypto QR code payments are fast and secure, processed directly between users without intermediaries. All transactions are encrypted and recorded on an immutable blockchain for transparency. Users should monitor cryptocurrency conversion rates due to price fluctuations. </p>');
END;

IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE  Code='ETH' AND Network='ERC-20' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName, type,Remarks)
    VALUES (NEWID(),'FireBlocks','ETH', 'ETH','ETH','ERC-20','BASECHAIN_ETH_TEST5','Crypto', 'https://rapidzstoragespacetst.blob.core.windows.net/images/ETH.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,BUY,SELL','Wallets,Exchange','Crypto','<p>       Crypto QR code payments are fast and secure, processed directly between users without intermediaries. All transactions are encrypted and recorded on an immutable blockchain for transparency. Users should monitor cryptocurrency conversion rates due to price fluctuations. </p>');
END;



Declare @Membershipid uniqueidentifier;
declare @MembershipType nvarchar(100);
DECLARE db_cursor CURSOR FOR
(select id,Name from common.commissionsMaster )
OPEN db_cursor  
        FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
        WHILE @@FETCH_STATUS = 0  
        BEGIN
				Declare @ProduceId uniqueidentifier;
				declare @currency nvarchar(50);
				declare @currencytype nvarchar(50);
				DECLARE db_cursor1 CURSOR FOR
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%DEPOSITCRYPTO%' and status=1 ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='DEPOSITCRYPTO' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Wallets', 'DEPOSITCRYPTO', @Currency, @CurrencyType,0, null, null, 0,null,GETDATE(), 'System', 1, 1,@MembershipId,0,0,10,10,350000,350000,0);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor

-----------------------------WITHDRAWCRYPTO-------------------------------

Declare @Membershipid1 uniqueidentifier;
declare @MembershipType1 nvarchar(100);
DECLARE db_cursor CURSOR FOR
(select id,Name from common.commissionsMaster )
OPEN db_cursor  
        FETCH NEXT FROM db_cursor INTO @Membershipid1,@MembershipType1
        WHILE @@FETCH_STATUS = 0  
        BEGIN
				Declare @ProduceId1 uniqueidentifier;
				declare @currency1 nvarchar(50);
				declare @currencytype1 nvarchar(50);
				DECLARE db_cursor1 CURSOR FOR
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%WITHDRAWCRYPTO%' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId1,@currency1,@currencytype1
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid1 and ProductId = @ProduceId1 and Action='WITHDRAWCRYPTO' and status=1)
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId1, @MembershipType1, 'Wallets', 'WITHDRAWCRYPTO', @Currency1, @CurrencyType1,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId1,10,1,0.1,0.1,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId1,@currency1,@currencytype1
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid1,@MembershipType1
END CLOSE db_cursor  
DEALLOCATE db_cursor



IF  not EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'IsNativeCoin' AND Object_ID = OBJECT_ID('[Master].[WalletConfigurations]'))
BEGIN
ALTER TABLE master.WalletConfigurations
ADD IsNativeCoin BIT NULL 
end

IF  not EXISTS ( SELECT * fROM master.WalletConfigurations  where WalletCode in ('BTC','ETH'))
BEGIN
	update master.WalletConfigurations set IsNativeCoin = 1 where WalletCode in ('BTC','ETH')
end


IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='Member' AND TABLE_NAME = 'ProviderCustomers')
BEGIN
CREATE TABLE Member.ProviderCustomers
(
       [Id]             uniqueidentifier NOT NULL, 
       [CustomerId]     uniqueidentifier     NULL, 
       [Provider]       nvarchar(50)         NULL, 
	   [ReferenceId]    nvarchar(100)        NULL,
	   [CreatedBy]      nvarchar(100)        NULL,
       [CreatedDate]    datetime2(7)         NULL, 
	   [ModifiedBy]     nvarchar(100)        NULL,
       [ModifiedDate]   datetime2(7)         NULL, 
       CONSTRAINT [PK_ProviderCustomers_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
)
END
GO