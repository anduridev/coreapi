
---only for rapidz-----------

-------Member.ProviderCustomers-------------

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
----------------------Avenia products-------------------------


IF NOT EXISTS (
    SELECT *  FROM master.Products WHERE [Type] = 'PAYMENTFIAT' AND  Code='BRL' AND SupportedActions='PAYOUTFIAT,PAYINFIAT')
BEGIN
    INSERT INTO master.Products (
        Id, type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet,SupportedActions)
    VALUES (NEWID(),'PAYMENTFIAT','Avenia','BRL', 'BRL',null,'Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0,'PAYINFIAT,PAYOUTFIAT');
END;
 
 
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USD' AND [PairName] =  'BRL/USD' AND Action='PAYOUTFIAT'
      AND ProductId = (SELECT Id FROM master.Products WHERE Type = 'PAYMENTFIAT' AND Code = 'BRL'))
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo,Action)
VALUES (
    NEWID(),(select id from master.Products where type='PAYMENTFIAT' and code='BRL'),
    'Avenia', 'USD','BRL/USD',NULL, 1, NULL, NULL,'PAYOUTFIAT');	 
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
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%PAYOUTFIAT%' and type='PAYMENTFIAT' and provider='Avenia') 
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






ALTER TABLE Master.ProductPairs ALTER COLUMN Provider NVARCHAR(200) NOT NULL;

update  Master.Products set Note='<h4>Terms of Use &amp; Submission Requirements:</h4>  <p>  By proceeding, you confirm that all submitted information and documents (including business registration details, ownership information, and address proof) are accurate and belong to your company. Please ensure uploaded files meet the required format and size limits. Providing false or misleading data may result in application rejection or account deactivation.<br /> <br /> All documents must be clear, valid, and legible. Accepted file types are PNG, JPG, JPEG, and PDF, with a maximum size of 2MB per file.<br /><br /> You authorize our compliance team to verify the provided data for regulatory KYC/KYB checks. Your information will be processed securely for onboarding and regulatory purposes in accordance with our privacy policy.<br /><br /> For additional details, consult your compliance advisor or refer to our support resources.  </p>' where code='brl'
