
IF EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE Roleid IN (SELECT id FROM [Security].[Role] where Role in ('Personal','Business','Affiliate','Employee'))  AND screenname = 'Dashboard'
    AND AppName = 'customer')
BEGIN
    UPDATE [Security].[RolePermission] SET HelpLinkURL = 'https://tsthelppages.azurewebsites.net/dashboard',IsEnableHelpLink = 1 WHERE RoleId IN (SELECT Id FROM [Security].[Role] Where Role in ('Personal','Business','Affiliate','Employee')) AND screenname = 'Dashboard' AND AppName = 'customer'
END
GO

IF EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE Roleid IN (SELECT id FROM [Security].[Role] where Role in ('Personal','Business','Affiliate','Employee'))  AND screenname = 'Wallets'
    AND AppName = 'customer')
BEGIN
    UPDATE [Security].[RolePermission] SET HelpLinkURL = 'https://tsthelppages.azurewebsites.net/wallets/intro',IsEnableHelpLink = 1 WHERE RoleId IN (SELECT Id FROM [Security].[Role] Where Role in ('Personal','Business','Affiliate','Employee')) AND screenname = 'Dashboard' AND AppName = 'customer'
END
GO

IF EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE Roleid IN (SELECT id FROM [Security].[Role] where Role in ('Personal','Business','Affiliate','Employee'))  AND screenname = 'Cards'
    AND AppName = 'customer')
BEGIN
    UPDATE [Security].[RolePermission] SET HelpLinkURL = 'https://tsthelppages.azurewebsites.net/cards/intro',IsEnableHelpLink = 1 WHERE RoleId IN (SELECT Id FROM [Security].[Role] Where Role in ('Personal','Business','Affiliate','Employee')) AND screenname = 'Cards' AND AppName = 'customer'
END
GO


IF EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE Roleid IN (SELECT id FROM [Security].[Role] where Role in ('Personal','Business','Affiliate','Employee'))  AND screenname = 'Banks'
    AND AppName = 'customer')
BEGIN
    UPDATE [Security].[RolePermission] SET HelpLinkURL = 'https://tsthelppages.azurewebsites.net/banks/bank-creation',IsEnableHelpLink = 1 WHERE RoleId IN (SELECT Id FROM [Security].[Role] Where Role in ('Personal','Business','Affiliate','Employee')) AND screenname = 'Banks' AND AppName = 'customer'
END
GO


-----Rapidz add  accountype in kyc/kyb-----


 
IF EXISTS (SELECT 1 FROM  Common.TenantConfigurations WHERE Name = 'Registration Process')
BEGIN
update  Common.TenantConfigurations set ValueorJson='{"IsKycRequired":true,"IsEmailApprovalRequired":true,"IsPhNoApprovalRequired":false,"IsCustAdminApproval":true,"AccountType":"Personal","IsReferralRequiredOrNot":false,"IsReferralMandatory":false,"IsApprovalRequireWhileSignup":true,"isAddressRequiredWhileSignup":false,"IsInitialKycRequired":true,"IsInitialVaultRequired":true,"ReferralValueType":"netprofit","kycType":"SumSub","chooseAccount":"Both"}' where Name='Registration Process'
END
GO
 
-----Paybase add accountype in kyc/kyb-----
 
IF EXISTS (SELECT 1 FROM  Common.TenantConfigurations WHERE Name = 'Registration Process')
BEGIN
update  Common.TenantConfigurations set ValueorJson='{"IsKycRequired":true,"IsEmailApprovalRequired":true,"IsPhNoApprovalRequired":false,"IsCustAdminApproval":true,"AccountType":"Personal","IsReferralRequiredOrNot":false,"IsReferralMandatory":false,"IsApprovalRequireWhileSignup":true,"isAddressRequiredWhileSignup":false,"IsInitialKycRequired":true,"IsInitialVaultRequired":true,"ReferralValueType":"netprofit","kycType":"SumSub","chooseAccount":"Personal"}' where Name='Registration Process'
END
GO

-------------------------------------payinfit--------------------

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Commissions' AND COLUMN_NAME = 'Channel')
BEGIN
    ALTER TABLE Common.Commissions ADD Channel NVARCHAR(20) NULL;
END
GO

-------

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Commissions' AND COLUMN_NAME = 'Currency')
BEGIN
    ALTER TABLE Common.Commissions ALTER COLUMN Currency NVARCHAR(20);
END
GO

delete  from Common.Commissions where appname='payments' and action='payinfiat'

-------------------------------------------------------------PayInFiat Commission Insert-------------------------------------------------------------

DECLARE @MembershipId UNIQUEIDENTIFIER;
DECLARE @MembershipType NVARCHAR(100);

-- Cursor for Memberships
DECLARE db_cursor CURSOR FOR
    SELECT Id, Name FROM common.commissionsMaster;

OPEN db_cursor;
FETCH NEXT FROM db_cursor INTO @MembershipId, @MembershipType;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @ProductId UNIQUEIDENTIFIER;
    DECLARE @Currency NVARCHAR(50);
    DECLARE @CurrencyType NVARCHAR(50);

    -- Cursor for Products with PAYINFIAT action
    DECLARE db_cursor1 CURSOR FOR
    SELECT p.Id, p.code AS Pair, p.CurrencyType
    FROM master.Products AS p
    --LEFT JOIN master.ProductPairs AS pp 
       -- ON p.Id = pp.ProductId AND pp.Action = 'payinfiat'
    WHERE p.SupportedActions LIKE '%PAYINFIAT%';

    OPEN db_cursor1;
    FETCH NEXT FROM db_cursor1 INTO @ProductId, @Currency, @CurrencyType;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Declare and populate channel list
        DECLARE @Channel NVARCHAR(20);
        DECLARE @channels TABLE (ChannelName NVARCHAR(20));
        
        INSERT INTO @channels (ChannelName)
        VALUES ('DANA'), ('Virtual Account');  -- Add more channels if needed

        -- Cursor for Channels
        DECLARE channel_cursor CURSOR FOR
            SELECT ChannelName FROM @channels;

        OPEN channel_cursor;
        FETCH NEXT FROM channel_cursor INTO @Channel;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Check if commission already exists
            IF NOT EXISTS (SELECT 1 FROM Common.Commissions WHERE CommissionsMasterId = @MembershipId
                    AND ProductId = @ProductId AND Action = 'PAYINFIAT' AND Currency = @Currency
                    AND Channel = @Channel)
            BEGIN
			PRINT @Channel
                INSERT INTO common.Commissions
                (Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,
                    IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, CreatedDate, UserCreated,
                    Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee,
                    MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee, Channel)
                VALUES(NEWID(), @ProductId, @MembershipType, 'PAYMENTS', 'PAYINFIAT',
                    @Currency, @CurrencyType, 1, 10, 1, 1, 2, GETDATE(), 'System',
                    1, 1, @MembershipId, 0, 0, 200000, 200000, 10000000, 10000000, 2, @Channel);
            END
            FETCH NEXT FROM channel_cursor INTO @Channel;
        END
        CLOSE channel_cursor;
        DEALLOCATE channel_cursor;
        FETCH NEXT FROM db_cursor1 INTO @ProductId, @Currency, @CurrencyType;
    END
    CLOSE db_cursor1;
    DEALLOCATE db_cursor1;
    FETCH NEXT FROM db_cursor INTO @MembershipId, @MembershipType;
END
CLOSE db_cursor;
DEALLOCATE db_cursor;


-----------------------payout----------------------
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'JsonList' AND name='BusinessRegistrationProof')
BEGIN
update Common.JsonList set JsonData='{"BusinessRegistrationProof":[{"Name":"Certificate of Incorporation","Code":"Certificate of Incorporation","Recorder":1},{"Name":"Shareholder registry","Code":"Shareholder registry","Recorder":2},{"Name":"Incorporation Articles","Code":"Incorporation Articles","Recorder":3}]}' where name='BusinessRegistrationProof'
END



IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'JsonList' AND name='BusinessTypes')
BEGIN
update  Common.JsonList set JsonData='{"businessTypes":[{"name":"Sole Proprietorship","code":"Sole Proprietorship","recorder":1},{"name":"Corporation","code":"Corporation","recorder":2},{"name":"Limited Liability Company","code":"Limited Liability Company","recorder":3},{"name":"Partnership","code":"Partnership","recorder":4},{"name":"Other","code":"Other","recorder":5}]}' where name='BusinessTypes'
END


IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'AyolinxAccountDetails')
BEGIN
    INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, Createdby, Status) VALUES (NEWID(), 'AyolinxAccountDetails', '{"CustomerName":"test","CustomerEmail":"test@surfin.sg","CustomerPhoneNumber":"19999999999","CustomerPhoneNumberCountryCode":"+62"}', GETDATE(), 'System', 1);
END
GO













---------17-10-25--------------------


IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'Note') AND Object_ID = Object_ID(N'Master.ProductPairs'))
BEGIN
	ALTER TABLE Master.ProductPairs ADD Note nvarchar(256) null
END
GO



update Master.ProductPairs set note ='Only supports  bussiness payees' where ProductId='6E6F98B5-A8AD-4466-A708-7F0826E68030' and pair='usd'

update Master.ProductPairs set note ='Only supports personal payees' where ProductId='6E6F98B5-A8AD-4466-A708-7F0826E68030' and pair='cny'

update Master.ProductPairs set TransactionAdditionalFields='[{"label":"Purpose","key":"purpose","isMandatory":"true","fieldType":"dropdown","url":"purpose"},{"label":"Source Of Funds","key":"SourceOfFunds","isMandatory":"true","fieldType":"dropdown","url":"sourceoffunds"},{"label":"NationalId Number","key":"NationalId Number","isMandatory":"true","fieldType":"","url":""}]'  where action='payoutfiat' and pair='cny'



IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'"NationalId Number') AND Object_ID = Object_ID(N'[Finance].[Transaction]'))
BEGIN
	ALTER TABLE [Finance].[Transaction] ADD NationalIdNumber nvarchar(100) null
END
GO


---15-10-2025----

-- Add KytTxnId column if it does not exist
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Finance'
      AND TABLE_NAME = 'Transaction'
      AND COLUMN_NAME = 'KytTxnId'
)
BEGIN
    ALTER TABLE [Finance].[Transaction]
    ADD KytTxnId NVARCHAR(100) NULL;
END;

-- Add SumsubScore column if it does not exist
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Finance'
      AND TABLE_NAME = 'Transaction'
      AND COLUMN_NAME = 'KYTScore'
)
BEGIN
    ALTER TABLE [Finance].[Transaction]
    ADD KYTScore DECIMAL(5,2) NULL;
END;

---15-10-2025----

GO


if not exists (select * from common.GridMetaData where ScreenName='Wallets Crypto')
begin
insert  into common.GridMetaData
values (newid(),'00000000-0000-0000-0000-000000000000', 'Wallets Crypto','https://tstcore.rapidz.money/','api/v1/admin/vaults/wallets/Crypto',
'{"columns":[{"field":"","title":"","width":110,"customCell":"RFP","show":true,"orderIndex":1,"originalIndex":1,"isFiltered":false},{"field":"asset","title":"Wallet Name","filter":true,"width":140,"show":true,"orderIndex":2,"originalIndex":2,"isFiltered":false},{"field":"network","title":"Network","filter":true,"width":120,"show":true,"orderIndex":3,"originalIndex":3,"isFiltered":false},{"field":"address","title":"Address","filter":true,"width":210,"customCell":"RFP","show":true,"orderIndex":4,"originalIndex":4,"isFiltered":false},{"field":"amount","title":"Available Amount","filter":true,"width":170,"dataType":"number","filterType":"numeric","customCell":"RFP","show":true,"orderIndex":5,"originalIndex":5,"isFiltered":false},{"field":"amountInBase","title":"Amount in USD","filter":true,"width":160,"dataType":"number","filterType":"numeric","customCell":"RFP","show":true,"orderIndex":6,"originalIndex":6,"isFiltered":false}],"dataState":{}}',
null, 'System',null, GETUTCDATE(),null,1)
end


if not exists (select * from common.GridMetaData where ScreenName='Wallets Fiat')
begin
insert  into common.GridMetaData
values (newid(),'00000000-0000-0000-0000-000000000000', 'Wallets Fiat','https://tstcore.rapidz.money/','api/v1/admin/vaults/wallets/Fiat',
'{"columns":[{"field":"","title":"","width":110,"customCell":"RFP","show":true,"orderIndex":1,"originalIndex":1,"isFiltered":false},{"field":"asset","title":"Wallet Name","filter":true,"width":140,"show":true,"orderIndex":2,"originalIndex":2,"isFiltered":false},{"field":"amount","title":"Available Amount","filter":true,"width":170,"dataType":"number","filterType":"numeric","customCell":"RFP","show":true,"orderIndex":3,"originalIndex":3,"isFiltered":false},{"field":"amountInBase","title":"Amount in USD","filter":true,"width":160,"dataType":"number","filterType":"numeric","customCell":"RFP","show":true,"orderIndex":4,"originalIndex":4,"isFiltered":false}],"dataState":{}}',
null, 'System',null, GETUTCDATE(),null,1)
end
 