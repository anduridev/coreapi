SELECT  SupportedActions,*
FROM Master.Products
WHERE SupportedActions LIKE '%BUY%'
   OR SupportedActions LIKE '%SELL%';

select * from Master.ProductPairs where ProductId in (SELECT  id 
FROM Master.Products
WHERE SupportedActions LIKE '%BUY%'
   OR SupportedActions LIKE '%SELL%') and PairName IN ('USDT/USD','USDC/USD') AND Action IN ('BUY','SELL')


   UPDATE Master.ProductPairs SET Provider='Avenia'   where ProductId in (SELECT  id 
FROM Master.Products
WHERE SupportedActions LIKE '%BUY%'
   OR SupportedActions LIKE '%SELL%') and PairName IN ('USDT/USD','USDC/USD') AND Action IN ('BUY','SELL')
 
 SELECT *  FROM master.Products WHERE   Code='BRL' and Type='PAYINFIAT' and Provider='Avenia'
 

 IF NOT EXISTS ( SELECT *  FROM master.Products WHERE   Code='BRL' and Type='PAYINFIAT' and Provider='Avenia' )
BEGIN
    INSERT INTO master.Products ( Id,  Provider, Name,lable, Code,  CurrencyType,type,Logo,   CreatedDate, 
    UserCreated, State, Status, RecOrder,SupportedActions, AppName)
    VALUES (NEWID(),'Avenia','BRL','BRL', 'BRL','Fiat','PAYINFIAT', 
    'https://arthaonestorageprd.blob.core.windows.net/images/BRL.svg', GETDATE(), 'system', NULL, 1, 1,
    'DEPOSITFIAT','Wallets');
END;


     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] =  'BRL/USDT'
     AND Action='BUY'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYINFIAT' AND Code = 'BRL'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'PAYINFIAT' AND Code = 'BRL'),
    'Avenia', 'USDT','BRL/USDT',NULL, 1, NULL, NULL,'BUY');	 
	END

    
     



    
     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDC' AND [PairName] =  'BRL/USDC' AND Action='BUY'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYINFIAT' AND Code = 'BRL'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'PAYINFIAT' AND Code = 'BRL'),
    'Avenia', 'USDC','BRL/USDC',NULL, 1, NULL, NULL,'BUY');	 
	END

   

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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%DEPOSITFIAT%'  and  Code='BRL') 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='PAYINFIAT'  AND currency= @currency)
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Wallets', 'PAYINFIAT', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor


SELECT * FROM master.ProductPairs  WHERE [Pair] = 'BRL'  AND Action='BUY' AND Provider='Avenia'



 


	 IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'BRL'  AND Action='SELL' AND Provider='Avenia'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'),
    'Avenia', 'BRL','USDT/BRL
    ',NULL, 1, NULL, NULL,'SELL');	 
	END


    

     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'BRL' AND Provider='Avenia' AND Action='SELL'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'),
    'Avenia', 'BRL','USDC/BRL
    ',NULL, 1, NULL, NULL,'SELL');	 
	END



    IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'BRL'  AND Action='BUY' AND Provider='Avenia' 
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'),
    'Avenia', 'BRL','USDT/BRL
    ',NULL, 1, NULL, NULL,'BUY');	 
	END


    

     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'BRL' AND Provider='Avenia' AND Action='BUY'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'),
    'Avenia', 'BRL','USDC/BRL
    ',NULL, 1, NULL, NULL,'BUY');	 
	END



IF EXISTS (SELECT 1 FROM Master.Products WHERE Code = 'brl')
BEGIN
    UPDATE Master.Products
    SET KycRequirements = '[{"AccountType":"Personal","requirements":"FullName,Basic,Address,PPHS,TaxIdNumber","Documents":[]},{"AccountType":"Business","requirements":"FullName,Basic,Address,UBO,Documents","UBODetails":[]}]'
    WHERE Code = 'brl';
END





 IF EXISTS (SELECT 1 FROM Master.Products WHERE Code = 'BRL')
BEGIN
    UPDATE Master.Products
    SET KycRequirements = '[{"AccountType":"Personal","requirements":"FullName,Basic,Address,Documents,selfie,taxIdNumber","Documents":[]},{"AccountType":"Business","requirements":"","UBODetails":[]}]'
    WHERE Code = 'brl';
END

IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'AveniaWalletAddress')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'AveniaWalletAddress','[{"id":"dadb1398-ea19-4fc9-856b-4fd1aa3320a5","walletAddress":"TAKfc1v3SF8ookyfVT6YykNREdQdEpK1vc","chain":"TRON"},{"id":"9e510e7f-e084-4f16-be18-530e41d0a843","walletAddress":"0x03dE86ac3C0F4aDA79e492aDb67192a34114b70E","chain":"EVM"}]',GETDATE(),'System',1)
END
GO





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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  
				where SupportedActions  like '%buy%' and pp.Action='buy'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid 
						and ProductId = @ProduceId and Action='buy' and Currency=@currency )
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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  
				where SupportedActions  like '%sell%' and pp.Action='sell'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid 
						and ProductId = @ProduceId and Action='sell' and Currency=@currency )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Exchange', 'SELL', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor











-----------------------------------EXCHANGE IDR currency-----------------------------

     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'IDR'  AND Action='SELL' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'),
    'Local', 'IDR','USDT/IDR
    ',NULL, 1, NULL, NULL,'SELL');	 
	END



     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'IDR'  AND Action='SELL' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'),
    'Local', 'IDR','USDC/IDR
    ',NULL, 1, NULL, NULL,'SELL');	 
	END



     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'IDR'  AND Action='BUY' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'),
    'Local', 'IDR','USDT/IDR
    ',NULL, 1, NULL, NULL,'BUY');	 
	END


    
     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'IDR'  AND Action='BUY' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'),
    'Local', 'IDR','USDC/IDR
    ',NULL, 1, NULL, NULL,'BUY');	 
	END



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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  
				where SupportedActions  like '%buy%' and pp.Action='buy'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN

						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid 
						and ProductId = @ProduceId and Action='buy' and Currency=@currency )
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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  
				where SupportedActions  like '%sell%' and pp.Action='sell'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid 
						and ProductId = @ProduceId and Action='sell' and Currency=@currency )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Exchange', 'SELL', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor




-------------------------




IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'customer' AND FeatureName = 'exchange' AND ScreenName = 'exchange')
BEGIN
    UPDATE Security.RolePermission SET IsEnabled = 1
    WHERE AppName = 'customer' AND FeatureName = 'exchange' AND ScreenName = 'exchange';
END
 

IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'customer' AND FeatureName = 'payments' AND ScreenName = 'payments')
BEGIN
    UPDATE Security.RolePermission SET IsEnabled = 0
    WHERE AppName = 'customer' AND FeatureName = 'payments' AND ScreenName = 'payments';
END

 
IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'customer' AND FeatureName = 'banks' AND ScreenName = 'banks')
BEGIN
    UPDATE Security.RolePermission SET IsEnabled = 0
    WHERE AppName = 'customer' AND FeatureName = 'banks' AND ScreenName = 'banks';
END


IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'admin' AND FeatureName = 'payments' AND ScreenName = 'payments')
BEGIN
    UPDATE Security.RolePermission SET IsEnabled = 0
    WHERE AppName = 'admin' AND FeatureName = 'payments' AND ScreenName = 'payments';
END

IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'admin' AND FeatureName = 'exchange' AND ScreenName = 'exchange')
BEGIN
    UPDATE Security.RolePermission SET IsEnabled = 1
    WHERE AppName = 'admin' AND FeatureName = 'exchange' AND ScreenName = 'exchange';
END


IF EXISTS (SELECT 1 FROM Security.RolePermission where AppName='admin' and FeatureName='settings' and ScreenName='products')
BEGIN
    UPDATE Security.RolePermission SET IsEnabled = 0
    where AppName='admin' and FeatureName='settings' and ScreenName='products';
END


IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'customer' AND FeatureName = 'payees' AND ScreenName = 'Payees')
BEGIN
    UPDATE Security.RolePermission
    SET FeatureName = 'AddressBook', ScreenName = 'Address Book', PermissionKey = 'Customer_Address_Book', Path = '/addressbook', ClassName = 'icon addressbook-menu'
    WHERE AppName = 'customer' AND FeatureName = 'payees' AND ScreenName = 'Payees';
END



IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'admin' AND FeatureName = 'payees' AND ScreenName = 'Payees')
BEGIN
    UPDATE Security.RolePermission
    SET FeatureName = 'AddressBook', ScreenName = 'Address Book', PermissionKey = 'Admin_Address_Book', Path = '/addressbook', ClassName = 'icon addressbook'
    WHERE AppName = 'admin' AND FeatureName = 'payees' AND ScreenName = 'Payees';
END



IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'admin' AND FeatureName = 'customers' and ScreenName='customers')
BEGIN
    UPDATE Security.RolePermission SET Permissions = '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Address Book","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'
    WHERE AppName = 'admin' AND FeatureName = 'customers' and ScreenName='customers';
END


IF EXISTS (SELECT 1 FROM master.productpairs WHERE Provider = 'avenia' AND Action = 'sell' AND PairName = 'USDC/USD')
BEGIN
    UPDATE master.productpairs
    SET Status = 2
    WHERE Provider = 'avenia' AND Action = 'sell' AND PairName = 'USDC/USD';
END;


IF EXISTS (SELECT 1 FROM master.productpairs WHERE Provider = 'avenia' AND Action = 'sell' AND PairName = 'USDT/USD')
BEGIN
    UPDATE master.productpairs
    SET Status = 2
    WHERE Provider = 'avenia' AND Action = 'sell' AND PairName = 'USDT/USD';
END;


IF EXISTS (SELECT 1 FROM master.ProductPairs WHERE ProductId IN (SELECT Id FROM master.Products WHERE SupportedActions LIKE '%buy%') AND Status = 1 AND Pair = 'GBP')
BEGIN
    UPDATE master.ProductPairs
    SET Status = 2
    WHERE ProductId IN (SELECT Id FROM master.Products WHERE SupportedActions LIKE '%buy%') AND Status = 1 AND Pair = 'GBP';
END;



IF EXISTS (SELECT 1 FROM master.ProductPairs WHERE ProductId IN (SELECT Id FROM master.Products WHERE SupportedActions LIKE '%buy%')AND Status = 1 AND Pair = 'EUR')
BEGIN
    UPDATE master.ProductPairs
    SET Status = 2
    WHERE ProductId IN (SELECT Id FROM master.Products WHERE SupportedActions LIKE '%buy%') AND Status = 1 AND Pair = 'EUR';
END;


IF EXISTS (SELECT 1 FROM master.WalletConfigurations WHERE CurrencyType = 'fiat'  AND WalletCode IN ('GBP', 'USD'))
BEGIN
    UPDATE master.WalletConfigurations 
    SET Status = 2 
    WHERE CurrencyType = 'fiat' AND WalletCode IN ('GBP', 'USD');
END






UPDATE  Common.Commissions SET SharedApps='Wallets' where action='payinfiat' and Currency='IDR'
update  common.Commissions set AppName='Wallets' where AppName='banks' and Action='BANKACCOUNTCREATION'
update Common.Commissions set SharedApps='Wallets' where action='payoutfiat' and Currency='idr'





------------------------------for rapidz deposits----------------
update Common.Commissions set IsFixedFee = 1 where Appname = 'wallets' and action = 'DEPOSITFIAT'

 update Common.Commissions set MinFee = 0.5,MaxFee = 0.20,FlatFee = 0,PRMinFee = 0.5,PRMaxFee = 0.2 where Appname = 'wallets' and action = 'DEPOSITFIAT' and Currency = 'EUR'
 
update Common.Commissions set IsFixedFee =1,MinFee=0.5 ,MaxFee=0.3,PRMinFee= 0.5, PRMaxFee = 0.2 where Appname = 'wallets' and action = 'WITHDRAWFIAT' and Currency = 'EUR'
 

 --------------------------------------------------------------[GetWeeklyTransactionSummary]--------------------------------------

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER   PROCEDURE [dbo].[GetWeeklyTransactionSummary]  
    @TxSource NVARCHAR(50),  
    @CustomerId UNIQUEIDENTIFIER,  
    @Days INT  
AS  
BEGIN  
    IF @TxSource = 'Payees'  
    BEGIN  
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        CurrencyTypes AS (  
            SELECT 'Fiat' AS CurrencyType  
            UNION ALL  
            SELECT 'Crypto'  
        ),  
        DateCurrencyGrid AS (  
            SELECT D.TxDate, C.CurrencyType  
            FROM DateRange D  
            CROSS JOIN CurrencyTypes C  
        ),  
        PayeeData AS (  
            SELECT   
                CAST(CreatedDate AS DATE) AS CreatedDate,  
                CurrencyType,  
                COUNT(*) AS Count  
            FROM common.PayeeAccounts  
            WHERE   
                CustomerId = @CustomerId  
                AND CreatedDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
                AND CreatedDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
                AND CurrencyType IN ('Fiat', 'Crypto')  
            GROUP BY CAST(CreatedDate AS DATE), CurrencyType  
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.CurrencyType,  
            ISNULL(P.Count, 0) AS TransactionCount  
        FROM DateCurrencyGrid G  
        LEFT JOIN PayeeData P  
            ON G.TxDate = P.CreatedDate AND G.CurrencyType = P.CurrencyType  
        ORDER BY G.TxDate, G.CurrencyType  
        OPTION (MAXRECURSION 100);  
    END  
ELSE IF @TxSource = 'Cards'
    BEGIN
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        TxTypes AS (  
            SELECT 'Card Recharge' AS TxType  
            UNION ALL  
            SELECT 'Card Consume'  
        ),  
        DateTxTypeGrid AS (  
            SELECT D.TxDate, T.TxType  
            FROM DateRange D  
            CROSS JOIN TxTypes T  
        ),  
        AggregatedCards AS (  
            SELECT
                CAST(TxDate AS DATE) AS TxDate,  
                CASE 
                    WHEN TxType = 'Deposit' THEN 'Card Recharge'  
                    WHEN TxType = 'Withdraw' THEN 'Card Consume'  
                END AS TxType,
                SUM(
                    CASE 
                        WHEN TxType = 'Deposit' AND Action IN ('Top up Card','First Recharge') 
                            THEN Amount 
                        WHEN TxType = 'Withdraw' AND Action = 'Consume' 
                            THEN Amount 
                        ELSE 0 
                    END
                ) AS TotalAmountinUSD
            FROM Finance.[Transaction]
            WHERE 
                CustomerId = @CustomerId
                AND Action IN ('Top up Card','First Recharge','Consume')
                AND TxSource = 'Cards'
                AND TxSubType = 'Fiat'
                AND State = 'Approved'
                AND TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
                AND TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
            GROUP BY CAST(TxDate AS DATE), TxType
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.TxType,  
            ISNULL(A.TotalAmountinUSD, 0) AS TotalAmountInUSD  
        FROM DateTxTypeGrid G  
        LEFT JOIN AggregatedCards A   
            ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
        ORDER BY G.TxDate, G.TxType  
        OPTION (MAXRECURSION 100);  
    END
    ELSE  IF @TxSource = 'Payments' 
    BEGIN  
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        TxTypes AS (  
            SELECT 'PayIn' AS TxType  
            UNION ALL  
            SELECT 'PayOut'  
        ),  
        DateTxTypeGrid AS (  
            SELECT D.TxDate, T.TxType  
            FROM DateRange D  
            CROSS JOIN TxTypes T  
        ),  
        LatestCurrencyRates AS (  
            SELECT   
                CER.FromCoin,  
                CER.Rate,  
                ROW_NUMBER() OVER (PARTITION BY CER.FromCoin ORDER BY CER.Date DESC) AS RowNum  
            FROM MarketData.ExchangeApiRates CER   
            WHERE CER.ToCoin = 'USD'  
            UNION ALL  
            SELECT 'USD' AS FromCoin, 1.0 AS Rate, 1 AS RowNum  
        ),  
        DistinctCurrencyRates AS (  
            SELECT FromCoin, Rate  
            FROM LatestCurrencyRates  
            WHERE RowNum = 1  
        ),  
        AggregatedTransactions AS (  
            SELECT   
                CAST(T.TxDate AS DATE) AS TxDate,  
                T.TxType,  
                SUM(T.Volume * ISNULL(DCR.Rate, 1)) AS TotalAmountInUSD  
            FROM [Finance].[Transaction] T  
            INNER JOIN DistinctCurrencyRates DCR ON T.TxWallet = DCR.FromCoin  
            WHERE   
                T.TxSource = @TxSource   
                AND T.CustomerId = @CustomerId  
                AND T.TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))   
                AND T.TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
                AND T.TxType IN ('PayIn','PayOut')
                AND State='Approved'
            GROUP BY CAST(T.TxDate AS DATE), T.TxType  
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.TxType,  
            ISNULL(A.TotalAmountInUSD, 0) AS TotalAmountInUSD  
        FROM DateTxTypeGrid G  
        LEFT JOIN AggregatedTransactions A   
            ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
        ORDER BY G.TxDate, G.TxType  
        OPTION (MAXRECURSION 100);  
    END
	ELSE  IF @TxSource = 'Exchange' 
    BEGIN  
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        TxTypes AS (  
            SELECT 'Buy' AS TxType  
            UNION ALL  
            SELECT 'Sell'  
        ),  
        DateTxTypeGrid AS (  
            SELECT D.TxDate, T.TxType  
            FROM DateRange D  
            CROSS JOIN TxTypes T  
        ),  
        LatestCurrencyRates AS (  
            SELECT   
                CER.FromCoin,  
                CER.Rate,  
                ROW_NUMBER() OVER (PARTITION BY CER.FromCoin ORDER BY CER.Date DESC) AS RowNum  
            FROM MarketData.ExchangeApiRates CER   
            WHERE CER.ToCoin = 'USD'  
            UNION ALL  
            SELECT 'USD' AS FromCoin, 1.0 AS Rate, 1 AS RowNum  
        ),  
        DistinctCurrencyRates AS (  
            SELECT FromCoin, Rate  
            FROM LatestCurrencyRates  
            WHERE RowNum = 1  
        ),  
        AggregatedTransactions AS (  
            SELECT   
                CAST(T.TxDate AS DATE) AS TxDate,  
                T.TxType,  
                SUM(T.Volume * ISNULL(DCR.Rate, 1)) AS TotalAmountInUSD  
            FROM [Finance].[Transaction] T  
            INNER JOIN DistinctCurrencyRates DCR ON T.TxWallet = DCR.FromCoin  
            WHERE   
                T.TxSource = @TxSource   
                AND T.CustomerId = @CustomerId  
                AND T.TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))   
                AND T.TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
                AND T.TxType IN ('Buy','Sell')
                AND State='Approved'
            GROUP BY CAST(T.TxDate AS DATE), T.TxType  
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.TxType,  
            ISNULL(A.TotalAmountInUSD, 0) AS TotalAmountInUSD  
        FROM DateTxTypeGrid G  
        LEFT JOIN AggregatedTransactions A   
            ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
        ORDER BY G.TxDate, G.TxType  
        OPTION (MAXRECURSION 100);  
    END
	ELSE   
BEGIN  
    WITH DateRange AS (  
        SELECT CAST(GETDATE() AS DATE) AS TxDate  
        UNION ALL  
        SELECT DATEADD(DAY, -1, TxDate)  
        FROM DateRange  
        WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
    ),  
    TxTypes AS (  
        SELECT 'Deposit' AS TxType  
        UNION ALL  
        SELECT 'Withdraw' 
        UNION ALL 
        SELECT 'PayIn'
        UNION ALL 
        SELECT 'PayOut'  
    ),  
    DateTxTypeGrid AS (  
        SELECT D.TxDate, T.TxType  
        FROM DateRange D  
        CROSS JOIN TxTypes T  
    ),  
    LatestCurrencyRates AS (  
        SELECT   
            CER.FromCoin,  
            CER.Rate,  
            ROW_NUMBER() OVER (PARTITION BY CER.FromCoin ORDER BY CER.Date DESC) AS RowNum  
        FROM MarketData.ExchangeApiRates CER   
        WHERE CER.ToCoin = 'USD'  
        UNION ALL  
        SELECT 'USD' AS FromCoin, 1.0 AS Rate, 1 AS RowNum  
    ),  
    DistinctCurrencyRates AS (  
        SELECT FromCoin, Rate  
        FROM LatestCurrencyRates  
        WHERE RowNum = 1  
    ),  
    AggregatedTransactions AS (  
        SELECT   
            CAST(T.TxDate AS DATE) AS TxDate,  
            T.TxType,  
            SUM(T.Volume * ISNULL(DCR.Rate, 1)) AS TotalAmountInUSD  
        FROM [Finance].[Transaction] T 
        INNER JOIN [Master].[Products] PRO ON T.ProductId = PRO.Id OR (T.ProductId IS NULL AND TxSource IN ('Banks','Wallets', 'Payments'))
        INNER JOIN DistinctCurrencyRates DCR ON T.TxWallet = DCR.FromCoin  
        WHERE   
            T.CustomerId = @CustomerId  
            AND T.TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))   
            AND T.TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
            AND T.State = 'Approved'
            AND (
                (((T.TxSource = @TxSource AND T.TxType IN ('Deposit','Withdraw')) OR (T.TxSource = 'Banks' AND T.TxType IN ('Deposit','Withdraw') ) OR  (T.TxSource = 'Payments' AND T.TxType IN ('PayIn','PayOut')))
                AND (PRO.SharedFeatures Like '%DEPOSITFIAT%'))              
            )
        GROUP BY CAST(T.TxDate AS DATE), T.TxType  
    )  
    SELECT   
        G.TxDate AS TransactionDate,  
        G.TxType,  
        ISNULL(A.TotalAmountInUSD, 0) AS TotalAmountInUSD  
    FROM DateTxTypeGrid G  
    LEFT JOIN AggregatedTransactions A   
        ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
    ORDER BY G.TxDate, G.TxType  
    OPTION (MAXRECURSION 100);  
END    
END  

GO



-----------------
IF EXISTS (SELECT 1 FROM common.commissions WHERE appname = 'payments' AND Action = 'PAYOUTCRYPTO' 
      AND Currency IN ('INR','GBP','PKR','SGD','KRW','VND','PHP','BDT','THB','LKR','EUR','AUD','MYR'))
BEGIN
    UPDATE common.commissions
    SET Status = 2
    WHERE appname = 'payments' AND Action = 'PAYOUTCRYPTO' 
      AND Currency IN ('INR','GBP','PKR','SGD','KRW','VND','PHP','BDT','THB','LKR','EUR','AUD','MYR');
END


IF EXISTS (SELECT 1 FROM common.commissions WHERE appname = 'payments' AND Action = 'PAYINCRYPTO' 
      AND Currency IN ('MYRC','XSGD'))
BEGIN
    UPDATE common.commissions
    SET Status = 2
    WHERE appname = 'payments' AND Action = 'PAYINCRYPTO' 
      AND Currency IN ('MYRC','XSGD');
END


IF EXISTS (SELECT 1 FROM Master.Products WHERE code = 'brl')
BEGIN
    UPDATE Master.Products 
    SET note = '<h4>Terms of Use &amp; Submission Requirements:</h4>  
<p>  
By proceeding, you confirm that all submitted information and documents (including business registration details, ownership information, and address proof) are accurate and belong to your company. Please ensure uploaded files meet the required format and size limits. Providing false or misleading data may result in application rejection or account deactivation.<br /> <br /> 
All documents must be clear, valid, and legible. Accepted file types are PNG, JPG, JPEG, and PDF, with a maximum size of 2MB per file.<br /><br /> 
You authorize our compliance team to verify the provided data for regulatory KYC/KYB checks. Your information will be processed securely for onboarding and regulatory purposes in accordance with our privacy policy.<br /><br /> 
For additional details, consult your compliance advisor or refer to our support resources.  
</p>'
    WHERE code = 'brl';
END;



IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname = 'exchange' AND currency = 'gbp')
BEGIN
    UPDATE Common.Commissions
    SET Status = 2
    WHERE appname = 'exchange' AND currency = 'gbp';
END

IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname = 'exchange' AND currency = 'usdt')
BEGIN
    UPDATE Common.Commissions
    SET Status = 2
    WHERE appname = 'exchange' AND currency = 'usdt';
END

IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname = 'exchange' AND currency = 'usd')
BEGIN
    UPDATE Common.Commissions
    SET Status = 2
    WHERE appname = 'exchange' AND currency = 'usd';
END


IF EXISTS (SELECT 1 FROM Master.Products WHERE code = 'brl')
BEGIN
    UPDATE Master.Products
    SET KycRequirements = '[{"AccountType":"Personal","requirements":"FullName,Basic,Address,PPHS,TaxIdNumber","Documents":[]},{"AccountType":"Business","requirements":"FullName,Basic,Address,UBO,Documents","UBODetails":[]}]'
    WHERE code = 'brl';
END


IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname='payments' AND Action='payoutfiat' AND Status=1) 
BEGIN
    UPDATE Common.Commissions 
    SET prminfee=0, PRMaxFee=0, PRFlatFee=4500 WHERE appname='payments' AND Action='payoutfiat' AND Status=1;
END



IF NOT EXISTS (SELECT 1 FROM Security.RolePermission  WHERE AppName='Admin' and FeatureName = 'Providers' AND ScreenName = 'Providers')
BEGIN
    INSERT INTO Security.RolePermission 
    (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, [Permissions], [Permissionkey], Status, RecOrder, CreatedDate, CreatedBy,Path,ClassName,IsAnalytics,IsEnableHelpLink,HelpLinkURL)
    VALUES (NEWID(), (select id from Security.Role where Role='Admin'), 
        'Admin', 
        'Providers', 
        'Providers', 
        1, 
        '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Exchange","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":false,"Icon":""}]},{"Name":"Banks","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":false,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":false,"Icon":""}]}]}', 
        'Admin_Providers', 
        1, 
        23, 
        GETUTCDATE(), 
        'System',
		'/Providers',
		'icon providers-icon',
        0,
        0,
        NULL
    );
END;



IF NOT EXISTS ( SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'ProviderBalances'
)
BEGIN
    CREATE TABLE [Master].[ProviderBalances]
    (
        Id UNIQUEIDENTIFIER NOT NULL,
 
        -- Provider info
        ModuleName   VARCHAR(100) NOT NULL,   -- Wallets, Exchange, Banks, Cards, Payments
        ProviderName VARCHAR(100) NOT NULL,   -- Fireblocks, Kraken, OpenPayd, Raincards, Easylink
 
        -- Main balance
        ProviderBalance DECIMAL(18, 6) NOT NULL,      -- In USD
 
        -- DB Main balance
        DBBalance DECIMAL(18, 6) NOT NULL,      -- In USD
 
        -- Raw JSON from provider
        ProviderBalanceDetails NVARCHAR(4000) NULL,
 
        -- Raw JSON from databse
        DBBalanceDetails NVARCHAR(4000) NULL,
 
        -- Timestamps
        LastFetchedAt DATETIME NOT NULL,
 
        CONSTRAINT [PK_ProviderBalances_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO




IF EXISTS (SELECT 1 FROM common.commissions WHERE appname = 'payments' AND Action = 'PAYOUTCRYPTO' 
      AND Currency IN ('INR','GBP','PKR','SGD','KRW','VND','PHP','BDT','THB','LKR','EUR','AUD','MYR'))
BEGIN
    UPDATE common.commissions
    SET Status = 2
    WHERE appname = 'payments' AND Action = 'PAYOUTCRYPTO' 
      AND Currency IN ('INR','GBP','PKR','SGD','KRW','VND','PHP','BDT','THB','LKR','EUR','AUD','MYR');
END



IF EXISTS (SELECT 1 FROM common.commissions WHERE appname = 'payments' AND Action = 'PAYINCRYPTO' 
      AND Currency IN ('MYRC','XSGD'))
BEGIN
    UPDATE common.commissions
    SET Status = 2
    WHERE appname = 'payments' AND Action = 'PAYINCRYPTO' 
      AND Currency IN ('MYRC','XSGD');
END


IF EXISTS (SELECT 1 FROM Master.Products WHERE code = 'brl')
BEGIN
    UPDATE Master.Products 
    SET note = '<h4>Terms of Use &amp; Submission Requirements:</h4>  
<p>  
By proceeding, you confirm that all submitted information and documents (including business registration details, ownership information, and address proof) are accurate and belong to your company. Please ensure uploaded files meet the required format and size limits. Providing false or misleading data may result in application rejection or account deactivation.<br /> <br /> 
All documents must be clear, valid, and legible. Accepted file types are PNG, JPG, JPEG, and PDF, with a maximum size of 2MB per file.<br /><br /> 
You authorize our compliance team to verify the provided data for regulatory KYC/KYB checks. Your information will be processed securely for onboarding and regulatory purposes in accordance with our privacy policy.<br /><br /> 
For additional details, consult your compliance advisor or refer to our support resources.  
</p>'
    WHERE code = 'brl';
END;


IF EXISTS (SELECT 1 FROM common.commissions WHERE appname = 'Exchange' AND Currency IN ('GBP','USDT','USD'))
BEGIN
    UPDATE common.commissions
    SET Status = 2
    WHERE appname = 'Exchange' AND Currency IN ('GBP','USDT','USD');
END


IF EXISTS (SELECT 1 FROM Master.Products WHERE code = 'brl')
BEGIN
    UPDATE Master.Products 
    SET KycRequirements = '[{"AccountType":"Personal","requirements":"FullName,Basic,Address,PPHS,TaxIdNumber","Documents":[]},{"AccountType":"Business","requirements":"FullName,Basic,Address,UBO,Documents","UBODetails":[]}]'
    WHERE code = 'brl';
END;


IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname = 'payments' AND Action = 'payoutfiat' AND Status = 1)
BEGIN
    UPDATE Common.Commissions
    SET PRMinFee = 0, PRMaxFee = 0, PRFlatFee = 4500
    WHERE appname = 'payments' AND Action = 'payoutfiat' AND Status = 1;
END;


IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname = 'payments' AND Action = 'payincrypto' AND Status = 1)
BEGIN
    UPDATE Common.Commissions
    SET Status = 2 WHERE appname = 'payments' AND Action = 'payincrypto' AND Status = 1;
END;


IF EXISTS (SELECT 1 FROM Common.Commissions WHERE appname = 'payments' AND Action = 'payoutcrypto' AND Status = 1)
BEGIN
    UPDATE Common.Commissions
    SET Status = 2 WHERE appname = 'payments' AND Action = 'payoutcrypto' AND Status = 1;
END;





----------------------------------Exchnage(USD) script--------------------------------------------


IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD'  AND Action='SELL' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'),
    'Local', 'USD','USDT/USD
    ',NULL, 1, NULL, NULL,'SELL');	 
	END



     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD'  AND Action='SELL' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'),
    'Local', 'USD','USDC/USD
    ',NULL, 1, NULL, NULL,'SELL');	 
	END



     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD'  AND Action='BUY' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDT' AND Network='TRC-20'),
    'Local', 'USD','USDT/USD
    ',NULL, 1, NULL, NULL,'BUY');	 
	END


    
     IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD'  AND Action='BUY' AND Provider='Local'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(SELECT Id FROM master.Products WHERE Type = 'CRYPTO' AND Code = 'USDC' AND Network='ERC-20'),
    'Local', 'USD','USDC/USD
    ',NULL, 1, NULL, NULL,'BUY');	 
	END

--update Common.Commissions set Status=1 WHERE Action='SELL' and Currency='usd' 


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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  
				where SupportedActions  like '%buy%' and pp.Action='buy'  ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN

						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid 
						and ProductId = @ProduceId and Action='buy' and Currency=@currency )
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
				(select p.Id,pp.Pair,currencytype from master.Products as p join master.Productpairs as pp on p.Id=pp.ProductId  
				where SupportedActions  like '%sell%' and pp.Action='sell' ) 
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid 
						and ProductId = @ProduceId and Action='sell' and Currency=@currency )
						begin
						
							INSERT INTO common.commissions
							(Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,IsMinMax, MinFee, MaxFee, IsFlat,FlatFee, CreatedDate, UserCreated, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee)
							VALUES
							(NEWID(), @ProduceId, @MembershipType, 'Exchange', 'SELL', @Currency, @CurrencyType,1, 10, 1, 1,2,GETDATE(), 'System', 1, 1,@MembershipId,10,1,10,10,300,300,2);
						end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor



--------Email Templates for BRL---------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'BRL Account' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'BRL Account', --Code
         'BRL Account Has Been Approved', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><meta name="viewport" content="width=device-width, initial-scale=1.0"/><title>BRL Account Approved</title></head><body style="font-family: Arial, sans-serif; background-color: #f5f7fa; padding: 20px; margin: 0;"><div style="max-width: 600px; margin: auto; background: #ffffff; padding: 25px; border-radius: 8px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);"><p style="font-size: 15px; color: #333;">Dear <strong>{{ClientName}}</strong>,</p><p style="font-size: 15px; color: #333; line-height: 1.6;">We are pleased to inform you that your BRL account request has been successfully <strong> approved</strong>.</p><p style="font-size: 15px; color: #333; line-height: 1.6;">You may now start using your BRL account for deposits, transactions, or other related services.</p><p style="font-size: 15px; color: #333; line-height: 1.6;">If you have any questions, please feel free to contact our support team at <a href="mailto:{{supportEmail}}" style="color:#007bff; text-decoration:none;">{{SupportEmail}}</a>.</p><p style="font-size: 15px; color: #333; margin-top: 25px;">Warm regards,<br/><strong>{{CompanyName}}</strong></p></div></body></html>',
        1, --Status
        'PayOutCrypto', --Type
        'Payments', --AppName
        'PayOutCrypto',--ScreenName
         NULL, --AdminTemplateContent
        'PayOutCrypto', --Action
        'Approved' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'BRL Account' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'BRL Account', --Code
         'BRL Account Request Has Been Rejected', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"/><meta name="viewport" content="width=device-width, initial-scale=1.0"/><title>BRL Account Request Rejected</title></head><body style="font-family: Arial, sans-serif; background-color: #f5f7fa; padding: 20px; margin: 0;"><div style="max-width: 600px; margin: auto; background: #ffffff; padding: 25px; border-radius: 8px; box-shadow: 0 2px 6px rgba(0,0,0,0.1);"><p style="font-size: 15px; color: #333;">Dear <strong>{{ClientName}}</strong>,</p><p style="font-size: 15px; color: #333; line-height: 1.6;">We regret to inform you that your BRL account request has been <strong>rejected</strong> after our review process. Based on the assessment, we are unable to proceed with the account creation at this time.</p><p style="font-size: 15px; color: #333; line-height: 1.6;">If you wish to continue with the process, you may reapply after addressing the reason mentioned above. For further clarification or assistance, please feel free to reach out to our support team at <a href="mailto:{{supportEmail}}" style="color:#007bff; text-decoration:none;">{{SupportEmail}}</a>.</p><p style="font-size: 15px; color: #333;">Thank you for your understanding.</p><p style="font-size: 15px; color: #333; margin-top: 25px;">Warm regards,<br/><strong>{{CompanyName}}</strong></p></div></body></html>',
        1, --Status
        'PayOutCrypto', --Type
        'Payments', --AppName
        'PayOutCrypto',--ScreenName
         NULL, --AdminTemplateContent
        'PayOutCrypto', --Action
        'Rejected' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'BRL Account' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'BRL Account', --Code
         'BRL Account Request Has Been Submitted', --Subject
        '<!DOCTYPE html><html><head><meta charset="UTF-8"/><title>BRL Account Request Received</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src="{{Logo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>Thank you for submitting your BRL account request. We have received your application, and it is now under initial review.</p><p>You will be notified as soon as the next update is available.</p><p>If you have any questions, please feel free to reach out to our support team at <strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1, --Status
        'PayOutCrypto', --Type
        'Payments', --AppName
        'PayOutCrypto',--ScreenName
         NULL, --AdminTemplateContent
        'PayOutCrypto', --Action
        'Submitted' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'BRL Account' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'BRL Account', --Code
         'BRL Account Request Has Been Pending', --Subject
        '<!DOCTYPE html><html><head><meta charset="UTF-8"/><title>BRL Account Review in Progress</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src="{{Logo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>Your BRL account request is currently under review by our team. This step is required to verify your information and complete the onboarding assessment.</p><p>No action is required from your side at this moment. We will notify you once the review is completed.</p><p>If you have any questions, please feel free to reach out to our support team at <strong>{{SupportEmail}}</strong>.</p><p>Thank you for your patience.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1, --Status
        'PayOutCrypto', --Type
        'Payments', --AppName
        'PayOutCrypto',--ScreenName
         NULL, --AdminTemplateContent
        'PayOutCrypto', --Action
        'Pending' --State
        );
END;


