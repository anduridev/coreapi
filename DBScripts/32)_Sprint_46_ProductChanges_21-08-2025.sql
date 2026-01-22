IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'ProductPairs' AND COLUMN_NAME = 'Action')
BEGIN
    ALTER TABLE Master.ProductPairs ADD Action NVARCHAR(256) NULL;
END




--------------------comissions-----------------------


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Commissions' AND COLUMN_NAME = 'Commissions')
BEGIN
    ALTER TABLE Common.commissions ALTER COLUMN ProductId uniqueidentifier NULL;
END
------------------------------------------------------ComissionMaster-----------------------------------------------

IF NOT EXISTS (SELECT 1 FROM Common.CommissionsMaster where  Name='Free'  AND  Type='Personal')
BEGIN
    INSERT INTO Common.CommissionsMaster 
    (Id, Name, Type, Amount, AffiliateReferralCode, ReferralBonus, IsDefault, Description, Status, CreatedDate, CreatedBy, IsVaultSetUp, IsCardsSetUp, IsPaymentsSetUp, AffiliateCustomerId, RecOrder, IsExchangeSetUp, IsBankSetUp, DividendAmount, ShareHolderAmount, SupportedCountries)
    VALUES (NEWID(), 'Free', 'Personal', 0.0000000000000000000000000000, NULL, 0.0000000000000000000000000000, 1, NULL, 1, GETUTCDATE(), 'System',  1, 1, 1, NULL, NULL, 1, 1, NULL, NULL, NULL);
END;

IF NOT EXISTS (SELECT 1 FROM Common.CommissionsMaster where  Name='Free'  AND  Type='Business')
BEGIN
    INSERT INTO Common.CommissionsMaster 
    (Id, Name, Type, Amount, AffiliateReferralCode, ReferralBonus, IsDefault, Description, Status, CreatedDate, CreatedBy, IsVaultSetUp, IsCardsSetUp, IsPaymentsSetUp, AffiliateCustomerId, RecOrder, IsExchangeSetUp, IsBankSetUp, DividendAmount, ShareHolderAmount, SupportedCountries)
    VALUES (NEWID(), 'Free', 'Business', 0.0000000000000000000000000000, NULL, 0.0000000000000000000000000000, 1, NULL, 1, GETUTCDATE(), 'System', 1, 1, 1, NULL, NULL, 1, 1, NULL, NULL, NULL);
END;





----------------------------------------------- banks product insert queries --------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM Master.Products WHERE Code = 'USD' AND Type = 'BANKFIAT')
BEGIN
    INSERT INTO Master.Products (Id, Type, Provider, Name, Code, Network, CoinNetworkId, CurrencyType, Logo,CardType, ProviderId, Bin, Platforms, ColorCode, Assoc, ConsumptionMethod,ReviewTime, ApplicableOperations, Note, SourceDeduction, IsAllowMultipleCards,KycRequirements, KycNote,KycRequiredWhileApplyCard, EnvelopeNoRequired, IsDummyAddress,NeedSignforFreezeCard, CardSetPinAmountFee, CardSetPinNote, AdditionalDocforActiveCard,SetPinRequiredDocs, IsAutoSend, IsEnvelopeVerfiy, FreightFee, AccountNumber,RoutingNumber, ReferenceNo, SwiftRouteBICNumber, BeneficiaryName, Country, Address,hexId, chainId, decimals, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,ModifiedBy, State, Status, RecOrder, ApplicableFor, PrimaryCurrency, StableCurrency,Lable, DfnsCoinNetwork, MembershipApplicableFor, DfnsCoinCode, IsAutoSettlemet,BankFiatAccountId, Explorer, PayeeAccountTypes, RecipientAdditionalRequirements,TransactionAdditionalFields, SharedFeatures, SupportedActions) 
    VALUES (NEWID(), 'BANKFIAT', 'FiatRepublic', 'USD', 'USD',NULL, NULL, 'Fiat', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg', 
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,NULL,'[{"AccountType":"Personal","requirements":"FullName,Basic,PFC,PB,PPHS,Address"},{"AccountType":"Business","requirements":"FullName,Basic,Address,UBO,Director"}]',NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 
        NULL, NULL, NULL, NULL, NULL,NULL,NULL, NULL, NULL, NULL, 'Banks',NULL, GETUTCDATE(), NULL, 'System', NULL,NULL, 1, 1, NULL, NULL, NULL,'USD', NULL, NULL, NULL, NULL,NULL, NULL, '1st Party',NULL, NULL, NULL, 'BANKACCOUNTCREATION,BANKDEPOSITFIAT,BANKWITHDRAWFIAT'
    );
END;
GO
------------------------------------------------- Banks product pairs insert queries -----------------------------------------
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='Fiat Republic' AND ProductId=(SELECT Id FROM Master.Products WHERE AppName='Banks' AND Type = 'BANKFIAT' AND Name='USD')) 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo) 
VALUES (NEWID(), (SELECT Id FROM Master.Products WHERE AppName='Banks' AND Type = 'BANKFIAT' AND Name='USD'), 'Fiat Republic', NULL, NULL, 'USD','Fiat Republic', NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg');
END
GO
-------------------------------------------------  Banks commissions --------------------------------------------------------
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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%BANKACCOUNTCREATION%') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='BANKACCOUNTCREATION')
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee,Issuingfee,CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Banks', 'BANKACCOUNTCREATION', @Currency, @CurrencyType,1,10,0.10,1,2,50,GETDATE(), 'System', 1, 1,@MembershipId,0,0,10,null,350000,null,0);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor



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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%BANKDEPOSITFIAT%') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='BANKDEPOSITFIAT')
						begin			

							INSERT INTO Common.Commissions (Id, ProductId, CustomerId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee, CommonCardIssuingFee, PRCommonCardIssuingFee,FreightFee, MaintenanceFee,PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee,RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee, ATMBalanceInquiryFee,PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee, CardCancellationFee,PRCardCancellationFee, TransactionFee, PRTransactionFee, AccountBalanceLimit,PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit, DailyRechargeLimit,PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit, ATMDailyWithdrawalLimit,PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit, RechargeMinLimit,PRRechargeMinLimit,RechargeMaxLimit, PRRechargeMaxLimit, CreatedDate, UserCreated, ModifiedDate, Modifiedby,Remarks, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit,MaxLimit, PRMaxLimit, PRFlatFee, RewardMultiplier, XP)VALUES (NEWID(),@ProduceId, NULL,@MembershipType, 'Banks', 'BANKDEPOSITFIAT',@Currency, @CurrencyType,1, 5, 1, 1, 2, 1.5,10, 10, 1, 0.75,0.5, 0.25, 5, 3,0.10, 0.05, 10, 8,1000, 900, 2, 1.5,2.5, 2, 5, 4.5,1, 0.75, 100, 90,5000, 4500,200,180,4000,3500,100, 90, 1000,9500,50, 45,5000, 5000, GETUTCDATE(),'System',NULL, NULL, NULL, 1, 2,@MembershipId, NULL, NULL, 10,NULL, 350000, NULL, 2, 1.50, 10000);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor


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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%BANKWITHDRAWFIAT%') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='BANKWITHDRAWFIAT')
						begin
						
							INSERT INTO Common.Commissions (Id, ProductId, CustomerId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee, CommonCardIssuingFee, PRCommonCardIssuingFee,FreightFee, MaintenanceFee,PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee,RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee, ATMBalanceInquiryFee,PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee, CardCancellationFee,PRCardCancellationFee, TransactionFee, PRTransactionFee, AccountBalanceLimit,PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit, DailyRechargeLimit,PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit, ATMDailyWithdrawalLimit,PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit, RechargeMinLimit,PRRechargeMinLimit,RechargeMaxLimit, PRRechargeMaxLimit, CreatedDate, UserCreated, ModifiedDate, Modifiedby,Remarks, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit,MaxLimit, PRMaxLimit, PRFlatFee, RewardMultiplier, XP)VALUES (NEWID(),@ProduceId, NULL,@MembershipType, 'Banks', 'BANKWITHDRAWFIAT',@Currency, @CurrencyType,1, 5, 1, 1, 2, 1.5,10, 10, 1, 0.75,0.5, 0.25, 5, 3,0.10, 0.05, 10, 8,1000, 900, 2, 1.5,2.5, 2, 5, 4.5,1, 0.75, 100, 90,5000, 4500,200,180,4000,3500,100, 90, 1000,9500,50, 45,5000, 5000, GETUTCDATE(),'System',NULL, NULL, NULL, 1, 2,@MembershipId, NULL, NULL, 10,NULL, 350000, NULL, 2, 1.50, 10000);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor

------------------------- CRYPTO ---------------------------

IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE   Code='USDC' AND Network='ERC-20')
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo, CreatedDate, UserCreated, State, Status, RecOrder,SupportedActions,AppName, Type )
    VALUES (NEWID(),'FireBlocks','USDC','USDC', 'USDC','ERC-20','USDC_AMOY_POLYGON_TEST_7WWV','Crypto', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usdc-coin.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,BUY,SELL,PAYOUTCRYPTO,PAYINCRYPTO','Wallets,Exchange,Payments','Crypto');
END;
 
IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE   Code='USDT' AND Network='ERC-20')
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo, CreatedDate, UserCreated, State, Status, RecOrder,SupportedActions,AppName,Type)
    VALUES (NEWID(),'FireBlocks','USDT','USDT', 'USDT','ERC-20','USDT_ETH_TEST5_X1XS','Crypto', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usdtclr.svg',  GETDATE(),  'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,PAYOUTCRYPTO,PAYINCRYPTO','Wallets,Payments','Crypto');
END;

IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE   Code='USDT' AND Network='TRC-20')
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo, CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions,AppName, type)
    VALUES (NEWID(),'FireBlocks','USDT','USDT', 'USDT','TRC-20','USDT_TRX_TEST4','Crypto', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usdtclr.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,PAYOUTCRYPTO,BUY,SELL,PAYINCRYPTO','Wallets,Exchange,Payments','Crypto');
END;


IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE   Code='BTC' AND Network='BTC')
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo, CreatedDate, UserCreated, State, Status, RecOrder,SupportedActions,AppName,Type)
    VALUES (NEWID(),'FireBlocks','BTC','BTC', 'BTC','BTC','BTC_TEST','Crypto', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/BTC.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,BUY,SELL','Wallets,Exchange','Crypto');
END;

IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE  Code='ETH' AND Network='ERC-20' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code, Network,CoinNetworkId, CurrencyType,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName, type)
    VALUES (NEWID(),'FireBlocks','ETH', 'ETH','ETH','ERC-20','BASECHAIN_ETH_TEST5','Crypto', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/ETH.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWCRYPTO,DEPOSITCRYPTO,BUY,SELL','Wallets,Exchange','Crypto');
END;

--------------------------- FIAT ----------------------


IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE   Code='GBP' and Type='POOLEDFIAT' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code,  CurrencyType,type,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName)
    VALUES (NEWID(),null,'GBP','GBP', 'GBP','Fiat','POOLEDFIAT', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWFIAT,DEPOSITFIAT','Wallets');
END;

IF NOT EXISTS ( SELECT *  FROM master.Products WHERE   Code='CHF' and Type='POOLEDFIAT' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code,  CurrencyType,type,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName)
    VALUES (NEWID(),null,'CHF','CHF', 'CHF','Fiat','POOLEDFIAT', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWFIAT,DEPOSITFIAT','Wallets');
END;

IF NOT EXISTS ( SELECT *  FROM master.Products WHERE   Code='EUR' and Type='POOLEDFIAT' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code,  CurrencyType,type,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName)
    VALUES (NEWID(),null,'EUR','EUR', 'EUR','Fiat','POOLEDFIAT', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWFIAT,DEPOSITFIAT','Wallets');
END;

IF NOT EXISTS ( SELECT *  FROM master.Products WHERE   Code='USD' and Type='POOLEDFIAT' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code,  CurrencyType,type,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName)
    VALUES (NEWID(),null,'USD','USD', 'USD','Fiat','POOLEDFIAT', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg', GETDATE(), 'system', NULL, 1, 1,'WITHDRAWFIAT,DEPOSITFIAT','Wallets');
END;

IF NOT EXISTS ( SELECT *  FROM master.Products WHERE   Code='IDR'  )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code,  CurrencyType,type,Logo,   CreatedDate,  UserCreated, State, Status, RecOrder,SupportedActions, AppName)
    VALUES (NEWID(),'EasyLink,AyoLinx','IDR','IDR', 'IDR','Fiat','PAYMENTFIAT', 'https://devdottstoragespace.blob.core.windows.net/arthaimages/indonesia - Icon.svg', GETDATE(), 'system', NULL, 1, 1,'PAYOUTFIAT,PAYINFIAT','Payments');
END;

---------------------------------------------- Exchange product pairs insert queries -----------------------------------------
-- USDT -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='USDT/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'USD', 'USDT/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','BUY'); 
END
GO

-- USDT -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='USDT/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'EUR', 'USDT/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','BUY'); 
END
GO

-- USDT -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE  Pair='GBP' AND PairName='USDT/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'GBP', 'USDT/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','BUY'); 
END
GO

-- USDT -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='USDT/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'CHF', 'USDT/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','BUY'); 
END
GO

-- USDC -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='USDC/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'USD', 'USDC/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','BUY'); 
END
GO

-- USDC -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='USDC/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'EUR', 'USDC/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','BUY'); 
END
GO

-- USDC -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='GBP' AND PairName='USDC/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'GBP', 'USDC/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','BUY'); 
END
GO

-- USDC -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='USDC/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'CHF', 'USDC/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','BUY'); 
END
GO

-- ETH -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='ETH/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'USD', 'ETH/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','BUY'); 
END
GO

-- ETH -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='ETH/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'EUR', 'ETH/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','BUY'); 
END
GO

-- ETH -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='GBP' AND PairName='ETH/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'GBP', 'ETH/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','BUY'); 
END
GO

-- ETH -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='ETH/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'CHF', 'ETH/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','BUY'); 
END
GO





-- BTC -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='BTC/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'USD', 'BTC/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','BUY'); 
END
GO

-- BTC -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='BTC/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'EUR', 'BTC/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','BUY'); 
END
GO

-- BTC -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='GBP' AND PairName='BTC/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'GBP', 'BTC/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','BUY'); 
END
GO

-- BTC -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='BTC/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='BUY' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'CHF', 'BTC/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','BUY'); 
END
GO

-- USDT -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='USDT/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'USD', 'USDT/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','SELL'); 
END
GO

-- USDT -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='USDT/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'EUR', 'USDT/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','SELL'); 
END
GO

-- USDT -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE  Pair='GBP' AND PairName='USDT/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'GBP', 'USDT/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','SELL'); 
END
GO

-- USDT -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='USDT/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDT' and Network='TRC-20'), 'Kraken', NULL, NULL, 'CHF', 'USDT/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','SELL'); 
END
GO

-- USDC -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='USDC/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'USD', 'USDC/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','SELL'); 
END
GO

-- USDC -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='USDC/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'EUR', 'USDC/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','SELL'); 
END
GO

-- USDC -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='GBP' AND PairName='USDC/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'GBP', 'USDC/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','SELL'); 
END
GO

-- USDC -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='USDC/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='USDC' and Network='ERC-20'), 'Kraken', NULL, NULL, 'CHF', 'USDC/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','SELL'); 
END
GO

-- ETH -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='ETH/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'USD', 'ETH/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','SELL'); 
END
GO

-- ETH -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='ETH/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'EUR', 'ETH/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','SELL'); 
END
GO

-- ETH -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='GBP' AND PairName='ETH/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'GBP', 'ETH/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','SELL'); 
END
GO

-- ETH -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='ETH/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='ETH' and Network='ERC-20'), 'Kraken', NULL, NULL, 'CHF', 'ETH/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','SELL'); 
END
GO





-- BTC -- USD 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='USD' AND PairName='BTC/USD' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'USD', 'BTC/USD',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/usa.svg','SELL'); 
END
GO

-- BTC -- EUR 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='EUR' AND PairName='BTC/EUR' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'EUR', 'BTC/EUR',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/euro.svg','SELL'); 
END
GO

-- BTC -- GBP 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='GBP' AND PairName='BTC/GBP' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'GBP', 'BTC/GBP',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/briton.svg','SELL'); 
END
GO

-- BTC -- CHF 
IF NOT EXISTS (SELECT 1 FROM Master.ProductPairs WHERE Pair='CHF' AND PairName='BTC/CHF' AND ProductId=(SELECT Id FROM Master.Products WHERE Name='BTC') and Action='SELL' and Provider='Kraken') 
BEGIN 
INSERT INTO Master.ProductPairs (Id, ProductId, Provider, ProviderId, ProviderAddress, Pair, PairName, Network, CoinNetworkId, IsGasStationEnabled, GasCoinNetworkId, Status, Explorer, Logo,Action) VALUES (NEWID(),(SELECT Id FROM Master.Products WHERE Name='BTC'), 'Kraken', NULL, NULL, 'CHF', 'BTC/CHF',NULL, NULL, NULL, NULL, 1,NULL, 'https://devdottstoragespace.blob.core.windows.net/arthaimages/switzerland.svg','SELL'); 
END
GO

-------------------------------------------- Exchange Commissions -------------------------------------------------------------
DECLARE @MembershipId UNIQUEIDENTIFIER;
DECLARE @MembershipType NVARCHAR(100); 
DECLARE cm_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT Id, Name FROM Common.CommissionsMaster;
OPEN cm_cursor; 
FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;
WHILE @@FETCH_STATUS = 0 
BEGIN 
IF NOT EXISTS 
(SELECT 1 FROM Common.Commissions WHERE CommissionsMasterId = @MembershipId AND AppName = 'Exchange' AND Action = 'BUY' AND ProductId IS NULL)
BEGIN 
INSERT INTO Common.Commissions (Id, ProductId, CustomerId, MembershipType, AppName, Action, Currency, CurrencyType, IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee, CommonCardIssuingFee, PRCommonCardIssuingFee, FreightFee, MaintenanceFee, PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee, RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee, ATMBalanceInquiryFee, PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee, CardCancellationFee, PRCardCancellationFee, TransactionFee, PRTransactionFee, AccountBalanceLimit, PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit, DailyRechargeLimit, PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit, ATMDailyWithdrawalLimit, PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit, RechargeMinLimit, PRRechargeMinLimit, RechargeMaxLimit, PRRechargeMaxLimit, CreatedDate, UserCreated, ModifiedDate, Modifiedby, Remarks, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee, RewardMultiplier, XP) VALUES (NEWID(), NULL, NULL, @MembershipType, 'Exchange', 'BUY', NULL, NULL, 1, 10, 1, 1, 2, 1.5, 10, 10, 1, 0.75, 0.5, 0.25, 5, 3, 0.1, 0.05, 10, 8, 1000, 900, 2, 1.5, 2.5, 2, 5, 4.5, 1, 0.75, 5000, 4800, 20000, 18000, 500, 450, 1000, 900, 2000, 1800, 5000, 4800, 100, 90, 1000, 900, GETUTCDATE(), 'System', NULL, NULL, NULL, 1, 1, @MembershipId, 10, 1, 10, 10, 350000, 350000, 2, NULL, NULL); END; FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;
END;
CLOSE cm_cursor;
DEALLOCATE cm_cursor;


DECLARE @MembershipId UNIQUEIDENTIFIER;
DECLARE @MembershipType NVARCHAR(100); 
DECLARE cm_cursor CURSOR LOCAL FAST_FORWARD FOR SELECT Id, Name FROM Common.CommissionsMaster;
OPEN cm_cursor; 
FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;
WHILE @@FETCH_STATUS = 0 
BEGIN 
IF NOT EXISTS 
(SELECT 1 FROM Common.Commissions WHERE CommissionsMasterId = @MembershipId AND AppName = 'Exchange' AND Action = 'SELL' AND ProductId IS NULL)
BEGIN 
INSERT INTO Common.Commissions (Id, ProductId, CustomerId, MembershipType, AppName, Action, Currency, CurrencyType, IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee, CommonCardIssuingFee, PRCommonCardIssuingFee, FreightFee, MaintenanceFee, PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee, RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee, ATMBalanceInquiryFee, PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee, CardCancellationFee, PRCardCancellationFee, TransactionFee, PRTransactionFee, AccountBalanceLimit, PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit, DailyRechargeLimit, PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit, ATMDailyWithdrawalLimit, PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit, RechargeMinLimit, PRRechargeMinLimit, RechargeMaxLimit, PRRechargeMaxLimit, CreatedDate, UserCreated, ModifiedDate, Modifiedby, Remarks, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee, RewardMultiplier, XP) VALUES (NEWID(), NULL, NULL, @MembershipType, 'Exchange', 'SELL', NULL, NULL, 1, 10, 1, 1, 2, 1.5, 10, 10, 1, 0.75, 0.5, 0.25, 5, 3, 0.1, 0.05, 10, 8, 1000, 900, 2, 1.5, 2.5, 2, 5, 4.5, 1, 0.75, 5000, 4800, 20000, 18000, 500, 450, 1000, 900, 2000, 1800, 5000, 4800, 100, 90, 1000, 900, GETUTCDATE(), 'System', NULL, NULL, NULL, 1, 1, @MembershipId, 10, 1, 10, 10, 350000, 350000, 2, NULL, NULL); END; FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;
END;
CLOSE cm_cursor;
DEALLOCATE cm_cursor;



-----------------------------------------payoutfiat---------------------------------------



IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE [Type] = 'PAYMENTFIAT' AND  Code='IDR' AND SupportedActions='PAYOUTFIAT,PAYINFIAT')
BEGIN
    INSERT INTO master.Products (
        Id, type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet,SupportedActions)
    VALUES (NEWID(),'PAYMENTFIAT','Ayolinx,Easylink','IDR', 'IDR',null,'Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0,'PAYINFIAT,PAYOUTFIAT');
END;



------------------------------productpairs----------------------------------
 
---1
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD' AND [PairName] =  'IDR/USD' AND Action='PAYOUTFIAT'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'USD','IDR/USD',NULL, 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
 
	---2
 

IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'CNY'  AND [PairName] ='IDR/CNY' AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'CNY','IDR/CNY',                                
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
---3
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'HKD'  AND [PairName] = 'IDR/HKD'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'HKD', 'IDR/HKD',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
---4
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'MYR'  AND [PairName] = 'IDR/MYR' AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink','MYR',  'IDR/MYR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
---5
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'JPY'  AND [PairName] = 'IDR/JPY' AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink','JPY',  'IDR/JPY',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
---6
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'KRW'  AND [PairName] =  'IDR/KRW'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR' ))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'KRW', 'IDR/KRW',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
 
 
----7
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'INR'  AND [PairName] = 'IDR/INR' AND Action='PAYOUTFIAT'  AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'INR', 'IDR/INR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
---8
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'PHP'  AND [PairName] ='IDR/PHP'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT'  and code='IDR'),
    'Easylink','PHP',  'IDR/PHP',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
 
---9
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'THB'  AND [PairName] = 'IDR/THB' AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink','THB', 'IDR/THB',                                
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
---10
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'GBP'  AND [PairName] ='IDR/GBP' AND Action='PAYOUTFIAT'  AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'GBP', 'IDR/GBP',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
 
 
---11
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'EUR'  AND [PairName] = 'IDR/EUR' AND Action='PAYOUTFIAT'  AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink','EUR', 'IDR/EUR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
 
---12
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'NPR'  AND [PairName] = 'IDR/NPR' AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink', 'NPR', 'IDR/NPR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END
 
 



---13
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'SGD'  AND [PairName] = 'IDR/SGD'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'IDR'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,ActION)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='IDR'),
    'Easylink','SGD', 'IDR/SGD',                             
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL,'PAYOUTFIAT');	 
	END



    -------------------------------payoutcrypto---usdc--erc-20-----------------------------




  



 



-----------------------------  PAYOUTCRYPTO---USDC--ERC-20-------ProductPairs -----------------------------

IF NOT EXISTS ( SELECT *  FROM master.Products    WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, 
        CreatedDate,  UserCreated, State, Status, RecOrder, 
        IsAutoSettlemet, supportedactions
    )
    VALUES (
        NEWID(),'CRYPTO','ArthaPay','USD-Coin', 'USDC','ERC-20','Crypto',       
        'PAYMENTS,EXCHNAGE,WALLETS', NULL, GETDATE(),
        'system', NULL, 1, 1,0,'PAYOUTCRYPTO,BUY,SELL,DEPOSITCRYPTO,WITHDRAWCRYPTO'
    );
END;





-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD' AND [PairName] = 'USDC/USD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'USD', 
        'USDC/USD',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,
		'PAYOUTCRYPTO'
    );	 
END;







-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'SGD' AND [PairName] = 'USDC/SGD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'SGD', 
        'USDC/SGD',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL,
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'JPY' AND [PairName] = 'USDC/JPY' AND Action='PAYOUTCRYPTO'  AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'JPY', 
        'USDC/JPY',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'INR' AND [PairName] = 'USDC/INR' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT TOP 1 Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'INR', 
        'USDC/INR',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'HKD' AND [PairName] = 'USDC/HKD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'HKD', 
        'USDC/HKD',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'GBP' AND [PairName] = 'USDC/GBP' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT TOP 1 Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'GBP', 
        'USDC/GBP',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'EUR' AND [PairName] = 'USDC/EUR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'EUR', 
        'USDC/EUR',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;




-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'CNY' AND [PairName] = 'USDC/CNY'  AND Action='PAYOUTCRYPTO'   AND ProductId = (SELECT TOP 1 Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'),
        'Mesta', 
        'CNY', 
        'USDC/CNY',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



----------------------------PAYOUT CRYPTO---USDT---ERC-20-----------PRODUCTPAIRS-----------------------------------------------



IF NOT EXISTS ( SELECT *  FROM master.Products    WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, 
        CreatedDate,  UserCreated, State, Status, RecOrder, 
        IsAutoSettlemet, supportedactions
    )
    VALUES (
        NEWID(),'CRYPTO','Mesta','USDT', 'USDT','ERC-20','Crypto',       
        'PAYMENTS,EXCHNAGE,WALLETS', NULL, GETDATE(),
        'system', NULL, 1, 1,0,'PAYOUTCRYPTO,BUY,SELL,DEPOSITCRYPTO,WITHDRAWCRYPTO'
    );
END;


-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD' AND [PairName] = 'USDT/USD' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'USD', 
        'USDT/USD',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;












-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'SGD' AND [PairName] = 'USDT/SGD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'SGD', 
        'USDT/SGD',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'JPY' AND [PairName] = 'USDT/JPY' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'JPY', 
        'USDT/JPY',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'INR' AND [PairName] = 'USDT/INR' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'INR', 
        'USDT/INR',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'HKD' AND [PairName] = 'USDT/HKD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'HKD', 
        'USDT/HKD',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'GBP' AND [PairName] = 'USDT/GBP' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'GBP', 
        'USDT/GBP',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'EUR' AND [PairName] = 'USDT/EUR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'EUR', 
        'USDT/EUR',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;




-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'CNY' AND [PairName] = 'USDT/CNY' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'),
        'Mesta', 
        'CNY', 
        'USDT/CNY',
		'ERC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;





--------------------payout crypto---usdt (trc-20)------------------productpairs----------------------




IF NOT EXISTS ( SELECT *  FROM master.Products    WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20')
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, 
        CreatedDate,  UserCreated, State, Status, RecOrder, 
        IsAutoSettlemet, supportedactions
    )
    VALUES (
        NEWID(),'CRYPTO','Mesta','USDT', 'USDT','TRC-20','Crypto',       
        'PAYMENTS,EXCHNAGE,WALLETS', NULL, GETDATE(),
        'system', NULL, 1, 1,0,'PAYOUTCRYPTO,BUY,SELL,DEPOSITCRYPTO,WITHDRAWCRYPTO'
    );
END;


--delete from Master.ProductPairs where id in ('5C18011D-DCD5-450B-A650-13F2F11E297E','F4870501-39C8-4BBC-A623-B6E3F957ECA4')

-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD' AND [PairName] = 'USDT/USD' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'),
        'Mesta', 
        'USD', 
        'USDT/USD',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;












-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'SGD' AND [PairName] = 'USDT/SGD' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' )
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' ),
        'Mesta', 
        'SGD', 
        'USDT/SGD',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'JPY' AND [PairName] = 'USDT/JPY' AND Action='PAYOUTCRYPTO'  AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' )
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' ),
        'Mesta', 
        'JPY', 
        'USDT/JPY',
		'TRC-20',
		1,
		NULL,
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'INR' AND [PairName] = 'USDT/INR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' )
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'),
        'Mesta', 
        'INR', 
        'USDT/INR',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'HKD' AND [PairName] = 'USDT/HKD' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' ),
        'Mesta', 
        'HKD', 
        'USDT/HKD',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'GBP' AND [PairName] = 'USDT/GBP' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' )
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'),
        'Mesta', 
        'GBP', 
        'USDT/GBP',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;



-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'EUR' AND [PairName] = 'USDT/EUR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20' )
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'),
        'Mesta', 
        'EUR', 
        'USDT/EUR',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;




-- Insert ProductPairs if not exists
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'CNY' AND [PairName] = 'USDT/CNY' AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network,Explorer,
        Status, GasCoinNetworkId, Logo,Action
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'),
        'Mesta', 
        'CNY', 
        'USDT/CNY',
		'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL,'PAYOUTCRYPTO'
    );	 
END;





---------------------Commision insert queries-------------

---------------------------DEPOSITCRYPTO-------------------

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%DEPOSITCRYPTO%' ) 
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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%WITHDRAWCRYPTO%' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='WITHDRAWCRYPTO' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Wallets', 'WITHDRAWCRYPTO', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,0.1,0.1,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor


if exists (select * from Common.Commissions where action='WITHDRAWCRYPTO' and Currency='BTC')
begin
	update Common.Commissions set MinFee=0.0001,PRMinFee=0.0001, MinLimit=0.1,PRMinLimit=0.1,MaxLimit=5, PRMaxLimit=5 where action='WITHDRAWCRYPTO' and Currency='BTC'
end

if exists (select * from Common.Commissions where action='WITHDRAWCRYPTO' and Currency='ETH')
begin
	update Common.Commissions set MinFee=0.002,PRMinFee=0.002, MinLimit=0.1,PRMinLimit=0.1,MaxLimit=50, PRMaxLimit=50 where action='WITHDRAWCRYPTO' and Currency='ETH'
end

-----------------------------WITHDRAWFIAT-------------------------------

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%WITHDRAWFIAT%' and type='POOLEDFIAT' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='WITHDRAWFIAT' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Wallets', 'WITHDRAWFIAT', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,20,20,100000,100000,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor


-----------------------------DEPOSITFIAT-------------------------------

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%DEPOSITFIAT%' and type='POOLEDFIAT') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='DEPOSITFIAT' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Wallets', 'DEPOSITFIAT', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,0.1,0.1,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor





-------------------------------paincrypto---------------------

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%PAYINCRYPTO%' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYINCRYPTO' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Payments', 'PAYINCRYPTO', @Currency, @CurrencyType,0, null, null, 0,null,GETDATE(), 'System', 1, 1,@MembershipId,0,0,10,null,350000,null,0);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor












--------------------------------------payoutfiat---------------------------------------------------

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%PAYOUTFIAT%' and type='PAYMENTFIAT') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYOUTFIAT' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'PAYMENTS', 'PAYOUTFIAT', @Currency, @CurrencyType,1, 10000, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10000,1,200000,200000,10000000,10000000,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor


--------------------------------------payinfiat---------------------------------------------------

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%PAYINFIAT%' and type='PAYMENTFIAT') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYINFIAT' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'PAYMENTS', 'PAYINFIAT', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,0.1,0.1,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor




------------------------------payoutcrypto--------------------------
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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%PAYOUTCRYPTO%'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN

						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYOUTCRYPTO' )

						begin

							INSERT INTO common.commissions

							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)

							VALUES

							(NEWID(), @ProduceId, @MembershipType, 'PAYMENTS', 'PAYOUTCRYPTO', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,350000,350000,2);

						end

				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype

				END CLOSE db_cursor1  

				DEALLOCATE db_cursor1

   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType

END CLOSE db_cursor  

DEALLOCATE db_cursor
 










-------------------------cards-------------------------------------------

IF NOT EXISTS (
    SELECT 1 
    FROM [Master].[Products] 
    WHERE
       Name='GrabPay debit card' AND Type='CARDS'
)
BEGIN
    INSERT [Master].[Products] 
    (
        [Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId], 
        [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms], 
        [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations], 
        [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements], 
        [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress], 
        [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard], 
        [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber], 
        [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country], 
        [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate], 
        [UserCreated], [State], [Status], [RecOrder], 
        [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork], 
        [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId], 
        [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields], 
        [SharedFeatures],[SupportedActions]
    ) 
    VALUES 
    (
        NEWID(), N'CARDS', N'ArthaPay', N'GrabPay debit card', 
        N'USD', N'SWIFT', null , N'Fiat', 
        N'https://devdottstoragespace.blob.core.windows.net/arthaimages/grabpaydebit.png', 
        N'Virtual', N'096E5FB1-0F3B-18CE-18EA-3A1B8C2EDF6F', N'88990001', 
        N'Amazon, Alipay, Shopee', N'#000', N'VISA', N'Debit', N'Within 24 hours', 
        N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":true},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsFreezEnable","IsEnabled":true}]', 
        N'<p>Application Requirements:</p><p>It only supprts passport for application, and the id card is invalid. One passport can only be used to apply for one USD card and one EURO card, and cannot repeatedly apply for the same card.</p><p>Photo Requirements:</p><ul><li>The handheld photos and ID photos uploaded must be sure to keep the information of the passport clearly visible and intact. At the same time, in the handheld photos, the face of the applicants must be exposed completely, and the photos must be in color.</li><li>The passport must not expire or be about to expire, and the information filled in when applying should be consistent with the information on the passport.</li></ul>', 
        N'UserVault', 0, N'FullName,Basic,Address', N'FullName,Comms,FullAddress', 
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 
        0, NULL, CAST(0.000000000000000000 AS Decimal(36, 18)), NULL, NULL, NULL, 
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, 
        N'Cards', NULL, CAST(N'2024-06-22T11:50:20.6233333' AS DateTime2), NULL, 
        N'Suspended', 1, 1, N'personal,business', N'USDT', NULL, 
        N'GrabPay debit card', NULL, N'Free,Basic,Premium,VIP', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,'CARDS'
    )
END
GO




IF NOT EXISTS (
    SELECT 1 
    FROM [Master].[Products] 
    WHERE [Name] = N'Air-Wallex Mesh Card'
    AND Type='CARDS'
)
BEGIN
    INSERT [Master].[Products] 
    (
        [Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId], 
        [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms], 
        [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations], 
        [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements], 
        [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress], 
        [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard], 
        [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber], 
        [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country], 
        [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate], 
        [UserCreated], [State], [Status], [RecOrder], 
        [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork], 
        [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId], 
        [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields], 
        [SharedFeatures],[SupportedActions]
    ) 
    VALUES 
    (
        NEWID(),
        N'CARDS', N'ArthaPay', N'Air-Wallex Mesh Card', 
        N'USD', N'SWIFT', null , N'Fiat', 
        N'https://devdottstoragespace.blob.core.windows.net/arthaimages/airwallexnew.png', 
        N'Virtual', N'096E5FB1-0F3B-18CE-18EA-3A1B8C2EDF6F', N'632', 
        N'Amazon, Alipay, Shopee', N'#000', N'VISA', N'Debit', N'Within 24 hours', 
        N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":true},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsFreezEnable","IsEnabled":true}]', 
        N'<p>Application Requirements: </p><p>It only supprts passport for application, and the id card is invalid. One passport can only be used to apply for one USD card and one EURO card.</p><p>Photo Requirements:</p><ul><li>The handheld photos and ID photos uploaded must be sure to keep the information of the passport clearly visible and intact. At the same time, in the handheld photos, the face of the applicants must be exposed completely, and the photos must be in color.</li><li>The passport must not expire or be about to expire, and the information filled in when applying should be consistent with the information on the passport.</li></ul>', 
        N'UserVault', 0, N'FullName,Basic,Address', N'FullName,Comms,FullAddress', 
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 
        0, NULL, CAST(0.000000000000000000 AS Decimal(36, 18)), NULL, NULL, NULL, 
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, 
        N'Cards', NULL, CAST(N'2024-07-22T08:40:41.3081192' AS DateTime2), NULL, 
        N'Active', 1, 5, N'personal,business', N'USDT', NULL, 
        N'Air-Wallex Mesh Card', NULL, N'Free,Basic,Premium,VIP', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,'CARDS'
    )
END
GO




IF NOT EXISTS (
    SELECT 1
    FROM [Master].[Products]
    WHERE [Name] = N'ABC physical Card'
      AND Type='CARDS'
)
BEGIN
    INSERT [Master].[Products] 
    (
        [Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId], 
        [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms], 
        [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations], 
        [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements], 
        [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress], 
        [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard], 
        [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber], 
        [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country], 
        [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate], 
        [UserCreated], [State], [Status], [RecOrder], 
        [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork], 
        [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId], 
        [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields], 
        [SharedFeatures],[SupportedActions]
    )
    VALUES
    (
        NEWID(),
        N'CARDS', N'ArthaPay', N'ABC physical Card',
        N'USD', N'SWIFT', null , N'Fiat',
        N'https://devdottstoragespace.blob.core.windows.net/arthaimages/metafvipcard.png',
        N'Physical', N'65002', N'632',
        N'Amazon, Alipay, Shopee', N'#000', N'VISA', N'Debit', N'Within 24 hours',
        N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":true},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsShowPin","IsEnabled":true}]',
        N'<p>Application Requirements:</p><p>It only supprts passport for application, and the id card is invalid. One passport can only be used to apply for one USD card and one EURO card, and cannot repeatedly apply for the same card.</p><p>Photo Requirements:</p><ul><li>The handheld photos and ID photos uploaded must be sure to keep the information of the passport clearly visible and intact. At the same time, in the handheld photos, the face of the applicants must be exposed completely, and the photos must be in color.</li><li>The passport must not expire or be about to expire, and the information filled in when applying should be consistent with the information on the passport.</li><li>Documents Required</li></ul>',
        N'UserVault', 0, N'FullName,Basic,PFC,PB,PPHS,Address',
        N'Passport,FullName,Comms,FullAddress,HandedPassport',
        1, 1, NULL, NULL, NULL, NULL,
        N'Provide a picture of holding the card and passport in hand',
        NULL, 0, NULL, CAST(10.000000000000000000 AS Decimal(36,18)),
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
        NULL, NULL, N'Cards', NULL,
        CAST(N'2024-07-22T08:40:41.3081192' AS DateTime2),
        NULL, N'Active', 1, 5,
        N'personal,business', N'USDT', NULL, N'ABC physical Card',
        NULL, N'Free,Basic,Premium,VIP', NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,'CARDS'
    )
END
GO


IF NOT EXISTS (
    SELECT 1
    FROM [Master].[Products]
    WHERE [Name] = N'XYZ VIP Cards'
     AND Type='CARDS'
)
BEGIN
    INSERT [Master].[Products] 
    (
        [Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId],
        [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms],
        [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations],
        [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements],
        [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress],
        [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard],
        [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber],
        [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country],
        [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate],
        [UserCreated], [State], [Status], [RecOrder],
        [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork],
        [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId],
        [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields],
        [SharedFeatures],[SupportedActions]
    )
    VALUES
    (
        NEWID(),
        N'CARDS', N'ArthaPay', N'XYZ VIP Cards',
        N'EUR', N'SEPA', null , N'Fiat',
        N'https://devdottstoragespace.blob.core.windows.net/arthaimages/payoucard.png',
        N'Virtual', N'096E5FB1-0F3B-18CE-18EA-3A1B8C2EDF6F', N'632',
        N'Amazon, Alipay, Shopee', N'#000', N'VISA', N'Debit', N'Within 24 hours',
        N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":true},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsFreezEnable","IsEnabled":true}]',
        N'<p>Application Requirements:</p><p><br></p><p>It only supprts passport for application, and the id card is invalid. One passport can only be used to apply for one USD card and one EURO card, and cannot repeatedly apply for the same card.</p><p><br></p><p>Photo Requirements:</p><p><br></p><ul><li>The handheld photos and ID photos uploaded must be sure to keep the information of the passport clearly visible and intact. At the same time, in the handheld photos, the face of the applicants must be exposed completely, and the photos must be in color.</li></ul><p><br></p><ul><li>The passport must not expire or be about to expire, and the information filled in when applying should be consistent with the information on the passport.</li></ul>',
        N'UserVault', 1, N'FullName,Basic,Address',
        N'FullName,Comms,FullAddress',
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
        0, NULL, CAST(0.000000000000000000 AS Decimal(36,18)),
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,
        NULL, NULL, N'Cards', NULL,
        CAST(N'2024-07-22T08:40:41.3081192' AS DateTime2),
        NULL, N'Active', 1, 5,
        N'business', N'USDT', NULL, N'XYZ VIP Cards',
        NULL, N'Free,Basic,Premium,VIP',
        NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL,'CARDS'
    )
END
GO
















-------------------------------cards product pairs---------------------------










IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'USD/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'GrabPay debit card')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'GrabPay debit card'),
        'Mesta', 
        'USDT', 
        'USD/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;






IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'USD/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'Air-Wallex Mesh Card')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'Air-Wallex Mesh Card'),
        'Mesta', 
        'USDT', 
        'USD/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;


IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'USD/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'ABC physical Card')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'ABC physical Card'),
        'Mesta', 
        'USDT', 
        'USD/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;



IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'EUR/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'XYZ VIP Cards')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'XYZ VIP Cards'),
        'Mesta', 
        'USDT', 
        'EUR/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;




---------------------------cards comissions----------------------------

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
 
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%CARDS%' )
 
				OPEN db_cursor1  
 
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
 
						WHILE @@FETCH_STATUS = 0  
 
						BEGIN
 
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='CARDS')

                        BEGIN
    INSERT INTO Common.Commissions 
    (Id, ProductId,  MembershipType, AppName, Action, Currency, CurrencyType, IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee, CommonCardIssuingFee, PRCommonCardIssuingFee, FreightFee, MaintenanceFee, PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee, RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee, ATMBalanceInquiryFee, PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee, CardCancellationFee, PRCardCancellationFee, TransactionFee, PRTransactionFee, AccountBalanceLimit, PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit, DailyRechargeLimit, PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit, ATMDailyWithdrawalLimit, PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit, RechargeMinLimit, PRRechargeMinLimit, RechargeMaxLimit, PRRechargeMaxLimit, CreatedDate, UserCreated, ModifiedDate, Modifiedby, Remarks, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee, RewardMultiplier, XP)
    VALUES
    (newid(),  @ProduceId, @MembershipType,'CARDS', 'CARDS', @Currency, @CurrencyType, 1, 10, 1, 1, 2, 15, 10, 10, 1, 0.75, 0.5, 0.25, 5, 3, 0.1, 0.05, 10, 8, 1000, 900, 2, 1.5, 2.5, 2, 5, 4.5, 1, 0.75, 5000, 4800, 20000, 18000, 500, 450, 1000, 900, 2000, 1800, 5000, 4800, 10, 90, 10000, 900, GETUTCDATE(), 'System', NULL, NULL, NULL, 1, 1, @Membershipid, NULL, NULL, 0.01, 0.01, 300, 300, 2, 1.5, 10000);
END
 
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
 
				END CLOSE db_cursor1  
 
				DEALLOCATE db_cursor1
 
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
 
END CLOSE db_cursor  
 
DEALLOCATE db_cursor

 


 -----------------------update queries---------------------






IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'WalletConfigurations' AND COLUMN_NAME = 'Type')
BEGIN
    ALTER TABLE Master.WalletConfigurations ADD Type NVARCHAR(256) NULL;
END
 
update Master.WalletConfigurations set type ='Crypto' where CurrencyType='Crypto'
update Master.WalletConfigurations set type ='POOLEDFIAT' where CurrencyType='Fiat' and WalletCode != 'IDR'
update Master.WalletConfigurations set type ='PAYMENTFIAT' where CurrencyType='Fiat' and WalletCode = 'IDR'



IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'SenderStatus')
BEGIN
    ALTER TABLE Member.Customer ADD SenderStatus NVARCHAR(50) NULL;
END

IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'TimerConfigurations')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'TimerConfigurations','{"withdarwcrypto":"5","withdarwfiat":"5","bankwithdrawfiat":"5","payoutfiat":"5","payoutcrypto":"5","payincrypto":"5"}',GETDATE(),'System',1)
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'ExchangeFiatAccounts' AND COLUMN_NAME = 'AccountName')
BEGIN
    ALTER TABLE Master.ExchangeFiatAccounts ADD AccountName NVARCHAR(256) NULL;
END