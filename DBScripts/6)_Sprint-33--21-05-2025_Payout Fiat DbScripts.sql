---------------------------22-05-2025-----------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'common'
      AND TABLE_NAME = 'Countries'
      AND COLUMN_NAME = 'MestaCurrencySupport'
)
BEGIN
    ALTER TABLE common.Countries
    ADD MestaCurrencySupport NVARCHAR(1000) NULL;
END


IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'common'
      AND TABLE_NAME = 'Countries'
      AND COLUMN_NAME = 'RequiredDocumentType'
)
BEGIN
    ALTER TABLE common.Countries
    ADD RequiredDocumentType NVARCHAR(100) NULL;
END







--------------------------------23-05-2025-----------------------------------

IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'KybDocumentTypes')
BEGIN
    UPDATE Common.JsonList SET JsonData = '{"KybDocumentTypes":[{"Name":"ShareHolder Registry","Code":"ShareHolder Registry","Recorder":1},{"Name":"Certification Of Incorporation","code":"Certification Of Incorporation","Recorder":2},{"Name":"Address Proof","code":"address_proof","Recorder":3}]}'
    WHERE Name = 'KybDocumentTypes';
END
GO


--------------------------------27-05-2025-----------------------------------

IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'BusinessTypes')
BEGIN
    UPDATE Common.JsonList SET JsonData = '{"businessTypes":[{"name":"Sole Proprietorship","code":"sole_proprietorship","recorder":1},{"name":"Corporation","code":"Corporation","recorder":2},{"name":"Limited Liability Company","code":"Limited_Liability_Company","recorder":3},{"name":"Partnership","code":"partnership","recorder":4},{"name":"Other","code":"Other","recorder":5}]}'
    WHERE Name = 'BusinessTypes';
END
GO

--------------------------------commissionsMaster---------------------

 Declare @Membershipid uniqueidentifier;
declare @MembershipType nvarchar(100);
DECLARE db_cursor CURSOR FOR
(select id,Name from common.commissionsMaster )
OPEN db_cursor  
        FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
        WHILE @@FETCH_STATUS = 0  
        BEGIN
				Declare @ProduceId uniqueidentifier;
				Declare @Appname nvarchar(50);
				declare @action nvarchar(50);
				declare @currency nvarchar(50);
				declare @currencytype nvarchar(50);
				DECLARE db_cursor1 CURSOR FOR
				(select Id,Appname,Type,code,currencytype from Master.Products  where Type='payoutfiat' and Lable not in ('USD-Coin - GBP','USD-Coin - USD','USD-Coin - EUR'))
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@Appname,@action,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId)
						begin
							INSERT INTO common.commissions (
    Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,
    IsMinMax, MinFee, MaxFee, IsFlat, FlatFee,
    Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee,
    CommonCardIssuingFee, PRCommonCardIssuingFee, FreightFee,
    MaintenanceFee, PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee,
    RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee,
    ATMBalanceInquiryFee, PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee,
    CardCancellationFee, PRCardCancellationFee, TransactionFee, PRTransactionFee,
    AccountBalanceLimit, PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit,
    DailyRechargeLimit, PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit,
    ATMDailyWithdrawalLimit, PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit,
    RechargeMinLimit, PRRechargeMinLimit, RechargeMaxLimit, PRRechargeMaxLimit,
    CreatedDate, UserCreated, ModifiedDate, Modifiedby, Remarks,
    Status, RecOrder, PRMinFee, PRMaxFee, CommissionsMasterId,
    MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee
)
							VALUES (
   newid(), @ProduceId,@MembershipType,@Appname,@action,@currency,@currencytype,    1, 
    5.000000000000000000, -- MinFee
    1.000000000000000000, -- MaxFee
    1, -- IsFlat
    2.000000000000000000, -- FlatFee
    NULL, -- Issuingfee
    NULL, -- FirstRechargeAmount
    NULL, -- PRFirstRechargeAmount
    1.500000000000000000, -- PRIssuingfee
    0.000000000000000000, -- CommonCardIssuingFee
    0.000000000000000000, -- PRCommonCardIssuingFee
    0.000000000000000000, -- FreightFee
    0.000000000000000000, -- MaintenanceFee
    NULL, -- PRMaintenanceFee
    5.000000000000000000, -- NonEEAConsumptionFee
    0.000000000000000000, -- PRNonEEAConsumptionFee
    0.000000000000000000, -- RechargeMinFee
    0.000000000000000000, -- PRRechargeMinFee
    0.000000000000000000, -- RechargeMaxFee
    0.000000000000000000, -- PRRechargeMaxFee
    0.000000000000000000, -- ATMBalanceInquiryFee
    0.000000000000000000, -- PRATMBalanceInquiryFee
    0.000000000000000000, -- AtmWithdrawlFee
    0.000000000000000000, -- PRAtmWithdrawlFee
    0.000000000000000000, -- CardCancellationFee
    0.000000000000000000, -- PRCardCancellationFee
    0.000000000000000000, -- TransactionFee
    NULL, -- PRTransactionFee
    NULL, -- AccountBalanceLimit
    5.000000000000000000, -- PRAccountBalanceLimit
    0.000000000000000000, -- MonthlyRechargeLimit
    0.000000000000000000, -- PRMonthlyRechargeLimit
    0.000000000000000000, -- DailyRechargeLimit
    0.000000000000000000, -- PRDailyRechargeLimit
    0.000000000000000000, -- DailyPaymentLimit
    0.000000000000000000, -- PRDailyPaymentLimit
    0.000000000000000000, -- ATMDailyWithdrawalLimit
    0.000000000000000000, -- PRATMDailyWithdrawalLimit
    0.000000000000000000, -- SpendingLimit
    0.000000000000000000, -- PRSpendingLimit
    0.000000000000000000, -- RechargeMinLimit
    0.000000000000000000, -- PRRechargeMinLimit
    0.000000000000000000, -- RechargeMaxLimit
    0.000000000000000000, -- PRRechargeMaxLimit
    GETDATE(), -- CreatedDate
    'system', -- UserCreated
    NULL, -- ModifiedDate
    NULL, -- ModifiedBy
    NULL, -- Remarks
    0, -- Status
    NULL, -- RecOrder
    5.000000000000000000, -- PRMinFee
    1.000000000000000000, -- PRMaxFee
    @Membershipid,
    0.000000000000000000, -- MinLimit
    0.000000000000000000, -- PRMinLimit
    10000.000000000000000000, -- MaxLimit
    0.000000000000000000, -- PRMaxLimit
    2.000000000000000000 -- PRFlatFee
	)
							end
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@Appname,@action,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor
