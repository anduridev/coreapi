
--------------------------products-----------------------

update  master.products  set payeeaccounttypes='Business' where type='crypto' and supportedactions like '%payoutcrypto%'

update   master.products set payeeaccounttypes='Business'  where supportedactions like '%payoutfiat%'

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'ProductPairs' AND COLUMN_NAME = 'PayeeAccountTypes')
BEGIN
    ALTER TABLE Master.ProductPairs
    ADD PayeeAccountTypes NVARCHAR(200) NULL;
END
 
update Master.ProductPairs set PayeeAccountTypes='Personal' where ProductId  in(select id from Master.Products where SupportedActions like '%payoutfiat%') and pair='cny'

update Master.ProductPairs set PayeeAccountTypes='Personal' where ProductId  in(select id from Master.Products where SupportedActions like '%payoutfiat%'
) and pair='usd'


-----------------------------------productpairs----------------------------------


 ----------------------Ecvchnage commision deleted

 delete from Common.Commissions where  AppName='Exchange'

 ---------------------Insert exchange commision 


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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%buy%' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='buy' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Exchange', 'BUY', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,300,300,2);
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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%sell%' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='sell' )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Exchange', 'SELL', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,0.1,0.1,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor

delete from Common.Commissions where  Action='PAYOUTFIAT'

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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  where SupportedActions  like '%PAYOUTFIAT%'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN

						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYOUTFIAT' and Currency = @currency )
						begin
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES (NEWID(), @ProduceId, @MembershipType, 'PAYMENTS', 'PAYOUTFIAT', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,350000,350000,2);
						end

				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype

				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1

   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor


----------------------------------------------------
delete from  master.Productpairs where ProductId in ( select id from master.Products where SupportedActions  like '%PAYOUTCRYPTO%') and action='PAYOUTCRYPTO'  and pair in ('CNY','HKD','JPY')



------------------------------PAYOUTCRYPTO---USDC ERC-20------------------------

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'VND' AND [PairName] = 'USDC/VND'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'VND', 'USDC/VND', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'KRW' AND [PairName] = 'USDC/KRW'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'KRW', 'USDC/KRW', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'PHP' AND [PairName] = 'USDC/PHP'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'PHP', 'USDC/PHP', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'AUD' AND [PairName] = 'USDC/AUD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'AUD', 'USDC/AUD', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'THB' AND [PairName] = 'USDC/THB'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'THB', 'USDC/THB', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'MYR' AND [PairName] = 'USDC/MYR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'MYR', 'USDC/MYR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'IDR' AND [PairName] = 'USDC/IDR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'IDR', 'USDC/IDR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'PKR' AND [PairName] = 'USDC/PKR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'PKR', 'USDC/PKR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'BDT' AND [PairName] = 'USDC/BDT'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'BDT', 'USDC/BDT', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'LKR' AND [PairName] = 'USDC/LKR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDC' AND Network = 'ERC-20'), 'Mesta', 'LKR', 'USDC/LKR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


------------------------------USDT ERC-20------------------------

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'VND' AND [PairName] = 'USDT/VND'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'VND', 'USDT/VND', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'KRW' AND [PairName] = 'USDT/KRW'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'KRW', 'USDT/KRW', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'PHP' AND [PairName] = 'USDT/PHP'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'PHP', 'USDT/PHP', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'AUD' AND [PairName] = 'USDT/AUD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'AUD', 'USDT/AUD', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'THB' AND [PairName] = 'USDT/THB'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'THB', 'USDT/THB', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'MYR' AND [PairName] = 'USDT/MYR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'MYR', 'USDT/MYR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'IDR' AND [PairName] = 'USDT/IDR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'IDR', 'USDT/IDR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'PKR' AND [PairName] = 'USDT/PKR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'PKR', 'USDT/PKR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'BDT' AND [PairName] = 'USDT/BDT'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'BDT', 'USDT/BDT', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'LKR' AND [PairName] = 'USDT/LKR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'ERC-20'), 'Mesta', 'LKR', 'USDT/LKR', 'ERC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


------------------------------PAYOUTCRYPTO----USDT TRC-20------------------------


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'VND' AND [PairName] = 'USDT/VND'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'VND', 'USDT/VND', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'KRW' AND [PairName] = 'USDT/KRW'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'KRW', 'USDT/KRW', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'PHP' AND [PairName] = 'USDT/PHP'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'PHP', 'USDT/PHP', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'AUD' AND [PairName] = 'USDT/AUD'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'AUD', 'USDT/AUD', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'THB' AND [PairName] = 'USDT/THB'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'THB', 'USDT/THB', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'MYR' AND [PairName] = 'USDT/MYR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'MYR', 'USDT/MYR', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'IDR' AND [PairName] = 'USDT/IDR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'IDR', 'USDT/IDR', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'PKR' AND [PairName] = 'USDT/PKR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'PKR', 'USDT/PKR', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'BDT' AND [PairName] = 'USDT/BDT'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'BDT', 'USDT/BDT', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;

IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'LKR' AND [PairName] = 'USDT/LKR'  AND Action='PAYOUTCRYPTO' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products   WHERE [Type] = 'CRYPTO'  AND Code = 'USDT' AND Network = 'TRC-20'), 'Mesta', 'LKR', 'USDT/LKR', 'TRC-20', 'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL ,'PAYOUTCRYPTO');	 
END;
-------------------
delete from Common.Commissions where Action='PAYOUTCRYPTO'


------------------------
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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId and p.Network=pp.Network where SupportedActions  like '%PAYOUTCRYPTO%'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN

						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYOUTCRYPTO' and Currency = @currency )
						begin
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES (NEWID(), @ProduceId, @MembershipType, 'PAYMENTS', 'PAYOUTCRYPTO', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,350000,350000,2);
						end

				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype

				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1

   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor





delete from  master.Productpairs where ProductId in ( select id from master.Products where SupportedActions  like '%PAYOUTFIAT%') and action='PAYOUTFIAT'  and pair not in ('CNY','USD')

delete from common.Commissions where Action='PAYOUTFIAT' and Currency not in ('CNY','USD')

if exists (select * from common.Commissions  where Action='PAYOUTFIAT')
begin
	update common.Commissions  set minlimit ='200000', MaxLimit='10000000',PRMinLimit ='200000', PRMaxLimit='10000000' where Action='PAYOUTFIAT' 
end




----Applicablefor -------------------

IF EXISTS (SELECT 1 FROM Master.Products WHERE SupportedActions LIKE '%payoutfiat%')
BEGIN
    UPDATE Master.Products
    SET ApplicableOperations = '[{"AccountType":"Personal","isPayoutFiatAvailable":"false"},{"AccountType":"Business","isPayoutFiatAvailable":"true"}]'
    WHERE SupportedActions LIKE '%payoutfiat%';
END
 
 IF EXISTS ( SELECT 1 FROM Master.Products WHERE SupportedActions like '%payoutcrypto%')
BEGIN
    UPDATE Master.Products
    SET ApplicableOperations = '[{"AccountType":"Personal","isPayoutCryptoAvailable":"false"},{"AccountType":"Business","isPayoutCryptoAvailable":"true"}]' WHERE SupportedActions like '%payoutcrypto%';

END
 


 -----payoutfiat-----------

 IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'SGD' AND [PairName] = 'IDR/SGD'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action,PayeeAccountTypes)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'), 'Easylink', 'SGD', 'IDR/SGD', NULL ,NULL, 1, NULL, NULL ,'PAYOUTFIAT','Business,Personal');	 
END;


 IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'MYR' AND [PairName] = 'IDR/MYR'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action,PayeeAccountTypes)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'), 'Easylink', 'MYR', 'IDR/MYR', NULL ,NULL, 1, NULL, NULL ,'PAYOUTFIAT','Business,Personal');	 
END;


 IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'HKD' AND [PairName] = 'IDR/HKD'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action,PayeeAccountTypes)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'), 'Easylink', 'HKD', 'IDR/HKD', NULL ,NULL, 1, NULL, NULL ,'PAYOUTFIAT','Business,Personal');	 
END;


IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'EUR' AND [PairName] = 'IDR/EUR'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action,PayeeAccountTypes)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'), 'Easylink', 'EUR', 'IDR/EUR', NULL ,NULL, 1, NULL, NULL ,'PAYOUTFIAT','Business,Personal');	 
END;



-------payoutfiat comissions csript-------------------
SET NOCOUNT ON;

DECLARE @MembershipId   UNIQUEIDENTIFIER;
DECLARE @MembershipType NVARCHAR(100);

DECLARE cm_cursor CURSOR FOR
SELECT Id, Name
FROM common.commissionsMaster;

OPEN cm_cursor;
FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @ProductId    UNIQUEIDENTIFIER;
    DECLARE @Currency     NVARCHAR(50);
    DECLARE @CurrencyType NVARCHAR(50);

    DECLARE pr_cursor CURSOR FOR
    SELECT
        p.Id,
        pp.Pair        AS Currency,
        p.CurrencyType AS CurrencyType
    FROM master.Products AS p
    JOIN master.ProductPairs AS pp
        ON pp.ProductId = p.Id
       -- If you must match network, use NULL-safe equality:
       -- AND ISNULL(p.Network, '') = ISNULL(pp.Network, '')
    WHERE pp.Action = 'PAYOUTFIAT';

    OPEN pr_cursor;
    FETCH NEXT FROM pr_cursor INTO @ProductId, @Currency, @CurrencyType;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM Common.Commissions c
            WHERE c.CommissionsMasterId = @MembershipId
              AND c.ProductId          = @ProductId
              AND c.Action             = 'PAYOUTFIAT'
              AND c.Currency           = @Currency
        )
        BEGIN
            INSERT INTO common.commissions
            (
                Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,
                IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, CreatedDate, UserCreated,
                Status, RecOrder, CommissionsMasterId,
                PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee
            )
            VALUES
            (
                NEWID(), @ProductId, @MembershipType, 'PAYMENTS', 'PAYOUTFIAT', @Currency, @CurrencyType,
                1, 10, 1, 1, 2, GETDATE(), 'System',
                1, 1, @MembershipId,
                10, 1, 10, 10, 350000, 350000, 2
            );
        END

        FETCH NEXT FROM pr_cursor INTO @ProductId, @Currency, @CurrencyType;
    END

    CLOSE pr_cursor;
    DEALLOCATE pr_cursor;

    FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;
END

CLOSE cm_cursor;
DEALLOCATE cm_cursor;

SET NOCOUNT OFF;



if exists (select * from common.Commissions  where Action='PAYOUTFIAT')
begin
	update common.Commissions  set minlimit ='200000', MaxLimit='10000000',PRMinLimit ='200000', PRMaxLimit='10000000' where Action='PAYOUTFIAT' 
end






------payout crypto------------
ALTER TABLE [Master].[Products]
ALTER COLUMN [Remarks] NVARCHAR(2000) NULL;
 
 
IF EXISTS (
    SELECT 1
    FROM Master.Products
    WHERE type = 'Crypto'
      AND SupportedActions like '%payoutcrypto%'
)
BEGIN
    UPDATE Master.Products
    SET Remarks = '<p>Crypto QR code payments are fast and secure, processed directly between users without intermediaries. All transactions are encrypted and recorded on an immutable blockchain for transparency. Users should monitor cryptocurrency conversion rates due to price fluctuations. </p>'
    WHERE type = 'Crypto'
      AND SupportedActions like '%payoutcrypto%';
END
 
 
IF EXISTS (
    SELECT 1
    FROM Master.Products
    WHERE type = 'Crypto'
      AND SupportedActions like '%payoutcrypto%'
)
BEGIN
    UPDATE Master.Products
    SET Note = '<h4>Terms of Use &amp; Submission Requirements:</h4>  <p>  By proceeding, you confirm that all submitted information and documents (including business registration details, ownership information, and address proof) are accurate and belong to your company. Please ensure uploaded files meet the required format and size limits. Providing false or misleading data may result in application rejection or account deactivation.<br /> <br /> All documents must be clear, valid, and legible. Accepted file types are PNG, JPG, JPEG, and PDF, with a maximum size of 2MB per file.<br /><br /> You authorize our compliance team to verify the provided data for regulatory KYC/KYB checks. Your information will be processed securely for onboarding and regulatory purposes in accordance with our privacy policy.<br /><br /> For additional details, consult your compliance advisor or refer to our support resources.  </p>'
    WHERE type = 'Crypto'
      AND SupportedActions like '%payoutcrypto%';
END



 
