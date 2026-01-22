----paybase for Transaction lookup----

IF EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'TransactionScreen' and ScreenName='TransactionScreen')
BEGIN
update Common.JsonList set JsonData='{"TransactionScreens":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Wallets","Code":"Wallets","Recorder":2},{"Name":"Banks","Code":"Banks","Recorder":3},{"Name":"Exchange","Code":"Exchange","Recorder":4}]}' 
where ModuleName = 'TransactionScreen' and ScreenName='TransactionScreen'
END
GO


----paybase for Cases edit Documents----

IF EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Documents' and ScreenName='Documents')
BEGIN
update Common.JsonList set JsonData='{"Documents":[{"Name":"Trade/Import/Export Documentation","Code":"Trade/Import/Export Documentation","Recorder":1},{"Name":"Tax Identification Document","Code":"Tax Identification Document","Recorder":2},{"Name":"Source of Wealth (SOW)","Code":"Source of Wealth (SOW)","Recorder":3},{"Name":"Source of Funds (SOF)","Code":"Source of Funds (SOF)","Recorder":4},{"Name":"Relationship Proof with Payee","Code":"Relationship Proof with Payee","Recorder":5},{"Name":"Regulatory Permit or License","Code":"Regulatory Permit or License","Recorder":6},{"Name":"Proof of Transaction Purpose","Code":"Proof of Transaction Purpose","Recorder":7},{"Name":"Proof of Identity","Code":"Proof of Identity","Recorder":8},{"Name":"Proof of Address","Code":"Proof of Address","Recorder":9},{"Name":"Payment Receipt","Code":"Payment Receipt","Recorder":10},{"Name":"KYC Questionnaire / Form","Code":"KYC Questionnaire / Form","Recorder":11},{"Name":"Employment Verification","Code":"Employment Verification","Recorder":12},{"Name":"Business Registration Document","Code":"Business Registration Document","Recorder":13},{"Name":"Beneficial Ownership Declaration","Code":"Beneficial Ownership Declaration","Recorder":14},{"Name":"Bank Account Verification","Code":"Bank Account Verification","Recorder":15}]}' 
where ModuleName = 'Documents' and ScreenName='Documents'
END
GO


----paybase for Sathosi test adding amount----


IF EXISTS (SELECT 1 FROM Master.WalletConfigurations where WalletCode='USDT' and Provider='Utila')
BEGIN
update Master.WalletConfigurations set SelfSignedMinValue=2.56 where WalletCode='USDT' and Provider='Utila'
update Master.WalletConfigurations set SelfSignedMaxValue=5.00 where WalletCode='USDT' and Provider='Utila'
END
GO

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations where WalletCode='USDC' and Provider='Utila')
BEGIN
update Master.WalletConfigurations set SelfSignedMinValue=3.2835 where WalletCode='USDC' and Provider='Utila'
update Master.WalletConfigurations set SelfSignedMaxValue=6.4131 where WalletCode='USDC' and Provider='Utila'
END
GO

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations where WalletCode='ETH' and Provider='Utila')
BEGIN
update Master.WalletConfigurations set SelfSignedMinValue=0.90 where WalletCode='ETH' and Provider='Utila'
update Master.WalletConfigurations set SelfSignedMaxValue=1.10 where WalletCode='ETH' and Provider='Utila'
END
GO

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations where WalletCode='BTC' and Provider='Utila')
BEGIN
update Master.WalletConfigurations set SelfSignedMinValue=0.90 where WalletCode='BTC' and Provider='Utila'
update Master.WalletConfigurations set SelfSignedMaxValue=1.10 where WalletCode='BTC' and Provider='Utila'
END
GO

----paybase for Sathosi test adding Addresses----


IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name='CompanyConfiguration')
BEGIN
UPDATE Common.TenantConfigurations SET ValueorJson='[{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"TRC-20","NetworkId":"assets/trc20.tron-testnet-shasta.TG3XXyExBkPp9nzdajDZsozEu4BkaSJozs","Address":"TDBkmzNvLy3RvJhY8deupLSG5p2W1niDjo"},{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0x0Fd9e8d3aF1aaee056EB9e802c3A762a667b1904"},{"AddressType":"CardCollectionVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"POLYGON","NetworkId":"LINK_AMOY_POLYGON_TEST_37NI","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"30","Coin":"TRX","NetWork":"TRC-20","NetworkId":"assets/native.tron-testnet-shasta","Address":"TX5BnGg6E8ufYXaSC71H8xSs5wKVamNd4r"},{"AddressType":"ProfitWallet","VaultId":"7291","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TL6sJvv5U9DxHViVS18Vs3P1eDiDqNk86B"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"2","Coin":"POL","NetWork":"POLYGON","NetworkId":"AMOY_POLYGON_TEST","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1qmny9550p8ljg957nw3tx2ttrjs0pzg33jvd2l8"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0x8E3B0Ee998790F60512AFF3416D3973bC4790426"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TDBkmzNvLy3RvJhY8deupLSG5p2W1niDjo"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST5_X1XS","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"BTC","NetWork":"BTC","NetworkId":"BTC_TEST","Address":"tb1q5kceqv92zmlw4cp8acvnq3a4q9ylqaxhkeg6e5"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"ETH","NetWork":"ERC-20","NetworkId":"BASECHAIN_ETH_TEST5","Address":"0x2347E49f3F1EeB1bfca583879C29775183fDA365"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ETH-AETH_RIN","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ARBITRUM_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"Sathoshi Test","VaultId":"12249","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ARBITRUM_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"CardCollectionVault","VaultId":"8853","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ETH-AETH_SEPOLIA","Address":"0x777a02354B4112eAf16B43c92E2E5f55AC33Ee5D"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"30","Coin":"MYRC","NetWork":"Arbitrum","NetworkId":"ETH-AETH_RIN","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/631ac39e3a4e","Amount":"30","Coin":"XSGD","NetWork":"Arbitrum","NetworkId":"ETH-AETH_SEPOLIA","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"FiatRepublicMasterAccount","VaultId":"","Amount":"","Coin":"USD","NetWork":"","NetworkId":"","Address":"fac_xpn6le15j4pe0v9jo4"},{"AddressType":"WithdrawVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"TRC-20","NetworkId":"USDT_TRX_TEST4","Address":"TQZU9VXp8dbaUJjHk8iWgVGRddk2ci6VeC"},{"AddressType":"WithdrawVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDT","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0xA00c8Be27c9B075a5aD6Dc28cDcAAB61D34149ad"},{"AddressType":"GasStation","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Amount":"30","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDT_ETH_TEST3_MF5D","Address":"0x8f35776c47EB246db8421382C23C1C0DF120E60a"},{"AddressType":"WithdrawVault","VaultId":"vaults/51de0a437ed3/wallets/36b792d59cc5","Coin":"USDC","NetWork":"ERC-20","NetworkId":"USDC_AMOY_POLYGON_TEST_7WWV","Address":"0xA00c8Be27c9B075a5aD6Dc28cDcAAB61D34149ad"}]' WHERE Name='CompanyConfiguration'
END
GO


---paybase and Rapidz Payees fiat json update----

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'GBP')
BEGIN
UPDATE Common.Countries SET PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number/IBAN","isMandatory":"true","validation":"^[A-Z]{2}\\d{2}[A-Z0-9]{10,46}$","fieldType":"string","maxLength":"50"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"sortCode","label":"Sort Code","isMandatory":"true","validation":"^\\d{6}$","fieldType":"string","maxLength":"6"},{"field":"swiftBIC","label":"Swift/BIC","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"^[A-Za-z0-9\\s.,''&\\-()]+(?:Branch)?$","fieldType":"string","maxLength":"100"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,9}$","fieldType":"string","maxLength":"9"},{"field":"bankAddress","label":"Bank Address","isMandatory":"true","validation":"^(?:[A-Z]{2}\\s)?[A-Za-z0-9][A-Za-z0-9\\s,./\\-#()'']{1,99}(?:\\s*,?\\s*Sort Code:\\s*\\d{6})?$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation": "^[A-Z]{1,2}\\d[A-Z\\d]?\\s*\\d[A-Z]{2}$","fieldType":"string","maxLength":"8"}]}]' WHERE MestaCurrencySupport='GBP'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'USD')
BEGIN
    UPDATE Common.Countries
    SET PaymentInfo = 
    '[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation": "^(GB\\d{2}[A-Z0-9]{4}\\d{14}|\\d{8,12})$","fieldType":"string","maxLength":"22"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"routeNumber","label":"Route Number","isMandatory":"true","validation": "^\\d{9}$","fieldType":"string","maxLength":"9"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"^[A-Za-z0-9\\s.,''&\\-()]+(?:Branch)?$","fieldType":"string","maxLength":"100"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,9}$","fieldType":"string","maxLength":"9"},{"field":"bankAddress","label":"Bank Address","isMandatory":"true","validation":"^(?:[A-Z]{2}\\s)?[A-Za-z0-9][A-Za-z0-9\\s,./\\-#()'']{1,99}(?:\\s*,?\\s*Sort Code:\\s*\\d{6})?$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^\\d{5}(-\\d{4})?$","fieldType":"string","maxLength":"9"}]}]'
    WHERE MestaCurrencySupport = 'USD';
END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'EUR')
BEGIN
UPDATE Common.Countries SET PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"IBAN","isMandatory":"true","validation":"^[A-Z]{2}\\d{2}[A-Z0-9]{10,46}$","fieldType":"string","maxLength":"50"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"BIC","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"^[A-Za-z0-9\\s.,''&\\-()]+(?:Branch)?$","fieldType":"string","maxLength":"100"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,9}$","fieldType":"string","maxLength":"9"},{"field":"bankAddress","label":"Address","isMandatory":"true","validation":"^(?:[A-Z]{2}\\s)?[A-Za-z0-9][A-Za-z0-9\\s,./\\-#()'']{1,99}(?:\\s*,?\\s*Sort Code:\\s*\\d{6})?$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^[A-Za-z0-9\\s-]{4,10}$","fieldType":"string","maxLength":"10"}]}]' WHERE MestaCurrencySupport='EUR'
END
GO


--- Rapidz,Paybase,fast-xe,arthadev set the statecode update---

update Common.Countries set StateCode='DE-BE' where State='Berlin'
update Common.Countries set StateCode='AR-X' where State='Córdoba'
update Common.Countries set StateCode='AR-B' where State='Buenos Aires'
update Common.Countries set StateCode='AR-B' where State='Buenos Aires'
update Common.Countries set StateCode='AU-WA' where State='Western Australia'
update Common.Countries set StateCode='AU-VIC' where State='Victoria'
update Common.Countries set StateCode='AU-QLD' where State='Queensland'
update Common.Countries set StateCode='AU-SA' where State='South Australia'
update Common.Countries set StateCode='AU-NSW' where State='New South Wales'
update Common.Countries set StateCode='BR-RJ' where State='Rio de Janeiro'
update Common.Countries set StateCode='BR-SP' where State='São Paulo'
update Common.Countries set StateCode='CA-BC' where State='British Columbia'
update Common.Countries set StateCode='CA-QC' where State='Quebec'
update Common.Countries set StateCode='CA-ON' where State='Ontario'
update Common.Countries set StateCode='CA-AB' where State='Alberta'
update Common.Countries set StateCode='CO-DC' where State='Bogotá D.C.'     
update Common.Countries set StateCode='CO-DC' where State='Bogotá'
update Common.Countries set StateCode='CO-ANT' where State='Antioquia'
update Common.Countries set StateCode='IN-TR' where State='Tripura'
update Common.Countries set StateCode='IN-UP' where State='Uttar Pradesh'
update Common.Countries set StateCode='IN-MP' where State='Madhya Pradesh'
update Common.Countries set StateCode='IN-GA' where State='Goa'
update Common.Countries set StateCode='IN-KL' where State='Kerala'
update Common.Countries set StateCode='IN-MN' where State='Manipur'
update Common.Countries set StateCode='IN-SK' where State='Sikkim'
update Common.Countries set StateCode='IN-UK' where State='Uttarakhand'
update Common.Countries set StateCode='IN-ML' where State='Meghalaya'
update Common.Countries set StateCode='IN-TS' where State='Telangana'
update Common.Countries set StateCode='IN-KA' where State='Karnataka'
update Common.Countries set StateCode='IN-MZ' where State='Mizoram'
update Common.Countries set StateCode='IN-BR' where State='Bihar'
update Common.Countries set StateCode='IN-AS' where State='Assam'
update Common.Countries set StateCode='IN-AP' where State='Andhra Pradesh'
update Common.Countries set StateCode='IN-OD' where State='Odisha'
update Common.Countries set StateCode='IN-RJ' where State='Rajasthan'     
update Common.Countries set StateCode='IN-HR' where State='Haryana'
update Common.Countries set StateCode='IN-CG' where State='Chhattisgarh'
update Common.Countries set StateCode='IN-JH' where State='Jharkhand'     
update Common.Countries set StateCode='IN-PB' where State='Punjab'
update Common.Countries set StateCode='IN-NL' where State='Nagaland'
update Common.Countries set StateCode='IN-HP' where State='Himachal Pradesh'
update Common.Countries set StateCode='IN-GJ' where State='Gujarat'     
update Common.Countries set StateCode='IN-AR' where State='Arunachal Pradesh'
update Common.Countries set StateCode='IN-TN' where State='Tamil Nadu'
update Common.Countries set StateCode='IN-WB' where State='West Bengal'     
update Common.Countries set StateCode='IN-MH' where State='Maharashtra'
update Common.Countries set StateCode='MX-MEX' where State='Mexico City'
update Common.Countries set StateCode='PH-00' where State='Manila'
update Common.Countries set StateCode='US-WA' where State='Washington, D.C.'
-----for Austra(Vienna) there is no state in document
--for belgium(Bruges,Ghent) there is no state in document 
update Common.Countries set StateCode='BE-WLG' where State='Liège'
update Common.Countries set StateCode='BE-VAN' where State='Antwerp'
update Common.Countries set StateCode='BE-BRU' where State='Brussels'
update Common.Countries set StateCode='HR-21' where State='Zagreb'
update Common.Countries set StateCode='CY-01' where State='Nicosia'
update Common.Countries set StateCode='EE-37' where State='Tallinn'
update Common.Countries set StateCode='EE-50' where State='Jõgeva County'
update Common.Countries set StateCode='EE-81' where State='Valga County'
update Common.Countries set StateCode='EE-79' where State='Tartu County'
update Common.Countries set StateCode='EE-64' where State='Põlva County'
update Common.Countries set StateCode='EE-39' where State='Hiiu County'
update Common.Countries set StateCode='EE-84' where State='Viljandi County'
update Common.Countries set StateCode='EE-37' where State='Harju County'
update Common.Countries set StateCode='EE-71' where State='Rapla County'
update Common.Countries set StateCode='EE-60' where State='Lääne-Viru County'
update Common.Countries set StateCode='EE-52' where State='Järva County'
update Common.Countries set StateCode='EE-74' where State='Saare County'
update Common.Countries set StateCode='EE-45' where State='Ida-Viru County'
update Common.Countries set StateCode='EE-56' where State='Lääne County'
update Common.Countries set StateCode='EE-68' where State='Pärnu County'
----for Finland(Helsinki) there is no state in document 
update Common.Countries set StateCode='FR-IDF' where State='Paris'
update Common.Countries set StateCode='GR-I' where State='Athens'
----for Hong Kong(Hong Kong) there is no state in document 
update Common.Countries set StateCode='HK-EAS' where State='Eastern'
update Common.Countries set StateCode='HK-WC' where State='Wan Chai'
update Common.Countries set StateCode='HK-SOU' where State='Southern'
update Common.Countries set StateCode='HK-KC' where State='Kowloon'
update Common.Countries set StateCode='ID-JK' where State='Jakarta'
update Common.Countries set StateCode='IE-D' where State='Dublin'
update Common.Countries set StateCode='IT-62' where State='Rome'
update Common.Countries set StateCode='LV-RIX' where State='Riga'
update Common.Countries set StateCode='LT-VL' where State='Vilnius'
update Common.Countries set StateCode='LU-LU' where State='Luxembourg City'
update Common.Countries set StateCode='MT-60' where State='Valletta'
update Common.Countries set StateCode='NL-NH' where State='Amsterdam'
update Common.Countries set StateCode='NG-LA' where State='Lagos'
update Common.Countries set StateCode='NG-KN' where State='Kano'
update Common.Countries set StateCode='PT-11' where State='Lisbon'
update Common.Countries set StateCode='SK-KI' where State='Košice'
update Common.Countries set StateCode='SK-BL' where State='Bratislava'
update Common.Countries set StateCode='SI-061' where State='Ljubljana'
update Common.Countries set StateCode='KR-11' where State='Seoul'
update Common.Countries set StateCode='ES-MD' where State='Madrid'
update Common.Countries set StateCode='TH-10' where State='Bangkok'
update Common.Countries set StateCode='GB-LND' where State='London'
update Common.Countries set StateCode='AE-DU' where State='Dubai'
update Common.Countries set StateCode='AE-AZ' where State='Abu Dhabi'
update Common.Countries set StateCode='VN-HN' where State='Hanoi'
update Common.Countries set StateCode='NO-03' where State='Oslo'
update Common.Countries set StateCode='CN-GD' where State='Guangdong'
update Common.Countries set StateCode='CN-BJ' where State='Beijing'
update Common.Countries set StateCode='CN-SD' where State='Shandong'
update Common.Countries set StateCode='MH-MAJ' where State='Majuro'
update Common.Countries set StateCode='LI-11' where State='Vaduz'
update Common.Countries set StateCode='IS-1' where State='Reykjavík'
update Common.Countries set StateCode='CH-BE' where State='Bern'
update Common.Countries set StateCode='JP-27' where State='Osaka'
update Common.Countries set StateCode='JP-13' where State='Tokyo'














--------------------------------23-10-25------------------

update common.tenantconfigurations set ValueorJson='{
  "vault_withdraw_fiat_requires_admin_approval": true,
  "vault_withdraw_deposit_requires_admin_approval": true,
  "payee_fiat_requires_admin_approval": false,
  "payee_crypto_requires_admin_approval": false,
  "payment_payout_fiat_requires_admin_approval": true,
  "payment_payout_crypto_requires_admin_approval": true,
  "payment_payin_fiat_requires_admin_approval": true,
  "payment_payin_crypto_requires_admin_approval": true,
  "bank_account_creation_requires_admin_approval": false,
  "bank_withdraw_fiat_requires_admin_approval": true,
  "bank_deposit_fiat_requires_admin_approval": true,
  "vault_withdraw_crypto_requires_admin_approval": true,
}' where name ='transactionApproval'


IF NOT EXISTS (
    SELECT 1 
    FROM Common.TenantConfigurations 
    WHERE Name = 'KYTandTravelRule'
)
BEGIN
    INSERT INTO Common.TenantConfigurations
        (Id, Name, ValueorJson, CreatedDate, CreatedBy, Status)
    VALUES
        (
            NEWID(),
            'KYTandTravelRule',
            '{
                "KYT": {
                    "Provider": "Sumsub",
                    "IsEnable": 1
                },
                "TravelRule": {
                    "Provider": "Sumsub",
                    "IsEnable": 1
                }
            }',
            GETDATE(),
            'System',
            1
        );
END;

-----------------------------------------------------------------------Market Data Configs----------------------------

delete [Common].[TenantConfigurations] WHERE Name in ('CoinGekoFiatQuery','KrakenCryptoQuery','CoinGekoQuery')
 
IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'KrakenCryptoQuery')
BEGIN
   INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, Createdby, Status) VALUES (NEWID(), 'KrakenCryptoQuery', 'USDT,ETH,BTC,USDC', GETDATE(), 'System', 1) --change the currencies as per requirement
END
GO
 
IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'CoinGekoFiatQuery')
BEGIN
   INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, Createdby, Status) VALUES (NEWID(), 'CoinGekoFiatQuery', 'GBP,EUR,USD', GETDATE(), 'System', 1) --change the currencies as per requirement
END
GO