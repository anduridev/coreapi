
---common script for all modules-----

IF NOT EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'TransactionKpis')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, CreatedBy, Status)
    VALUES (
        NEWID(),
        'TransactionKpis',
        '{"IsWalletsEnabled":true,"IsBanksEnabled":false,"IsExchangeEnabled":true,"IsCardsEnabled":true,"IsPaymentsEnabled":true}',
        GETDATE(),
        'System',
        1
    );
END



IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'SharedApps'
      AND Object_ID = Object_ID(N'common.Commissions')
)
BEGIN
    ALTER TABLE common.Commissions
    ADD SharedApps NVARCHAR(100) NULL;
END
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'KycReferenceId' AND Object_ID = Object_ID(N'Member.ProviderCustomers'))
BEGIN
    ALTER TABLE Member.ProviderCustomers ADD KycReferenceId NVARCHAR(100);
END
 
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'KycStatus' AND Object_ID = Object_ID(N'Member.ProviderCustomers'))
BEGIN
    ALTER TABLE Member.ProviderCustomers ADD KycStatus NVARCHAR(50);
END
 
IF NOT EXISTS (SELECT 1 FROM sys.columns  WHERE Name = N'TaxIdNumber' AND Object_ID = Object_ID(N'kyc.UserProfile'))
BEGIN
    ALTER TABLE kyc.UserProfile ADD TaxIdNumber NVARCHAR(100);
END

IF EXISTS (SELECT 1 FROM [Common].[JsonList] WHERE Code = 'TeamStatus')
BEGIN
    UPDATE [Common].[JsonList]
    SET JsonData = '{"TeamStatus": [{"Name": "All", "Code": "All", "Recorder": 1}, {"Name": "Registered", "Code": "Registered", "Recorder": 2}]}'
    WHERE Code = 'TeamStatus';
END
GO

IF EXISTS (SELECT 1 FROM [Common].[Template] WHERE Code = 'TeamInvites')
BEGIN
    UPDATE [Common].[Template] SET Subject = 'Your Account Has Been Invited', Type = 'Teams', AppName = 'Teams', ScreenName = 'Teams', Action = 'TeamInvites', State = 'Approved' WHERE Code = 'TeamInvites';
END
GO


IF NOT EXISTS ( SELECT 1 FROM Master.ProviderBalances WHERE ModuleName = 'Wallets' and ProviderName='Fireblocks-CardCollectionVault')
BEGIN
    INSERT INTO Master.ProviderBalances(Id,ModuleName,ProviderName,ProviderBalance,DBBalance,ProviderBalanceDetails,DBBalanceDetails,LastFetchedAt )
    VALUES (NEWID(),'Wallets','Fireblocks-CardCollectionVault', 0,0,  N'[]', N'[]', GETUTCDATE());
END
GO


IF NOT EXISTS ( SELECT 1 FROM Master.ProviderBalances WHERE ModuleName = 'Wallets' and ProviderName='Fireblocks-WithdrawVault')
BEGIN
    INSERT INTO Master.ProviderBalances(Id,ModuleName,ProviderName,ProviderBalance,DBBalance,ProviderBalanceDetails,DBBalanceDetails,LastFetchedAt )
    VALUES (NEWID(),'Wallets','Fireblocks-WithdrawVault', 0,0,  N'[]', N'[]', GETUTCDATE());
END
GO

IF NOT EXISTS ( SELECT 1 FROM Master.ProviderBalances WHERE ModuleName = 'Wallets' and ProviderName='Fireblocks-GasStation')
BEGIN
    INSERT INTO Master.ProviderBalances(Id,ModuleName,ProviderName,ProviderBalance,DBBalance,ProviderBalanceDetails,DBBalanceDetails,LastFetchedAt )
    VALUES (NEWID(),'Wallets','Fireblocks-GasStation', 0,0,  N'[]', N'[]', GETUTCDATE());
END
GO
 --------------------------------------------------Common script wallets Changes------------------------------------------------------------------


 -------------------------------------Member.Customer PooledAccount Field Adding ------------------------------------------------------------
 IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'PooledAccount' AND Object_ID = Object_ID(N'member.Customer'))
BEGIN
    ALTER TABLE member.Customer ADD PooledAccount NVARCHAR(50) NULL;
END

update Security.RolePermission  set Permissions='{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"Deposit Fiat Add","isEnabled":true,"icon":"add-icon"},{"name":"Deposit Fiat Edit","isEnabled":true,"icon":"add-icon"},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"Name":"Fund Reversal","IsEnabled":true,"Icon":"fundreversal"}],"tabs":[]}'
WHERE featurename='Transactions' and RoleId in (select Id from Security.Role WHERE Role='Admin')

---------------------------------------Only for paybase Script ---------------------------------------------------------------------------------

update Security.RolePermission  set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"},{"Name":"Enable/Disable Pooled Account","IsEnabled":true,"Icon":"Pooled Account","Actions":[{"Name":"Enable","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""}]}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-ico\n"}]},{"name":"Personal Information","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}'
WHERE featurename='Customers' and RoleId in (select Id from Security.Role WHERE Role='Admin' )

update Security.RolePermission  set Permissions='{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Crypto","isEnabled":true,"icon":""},{"name":"Fiat","isEnabled":true,"icon":""}]}'  WHERE featurename='Wallets' and  Roleid in (  select id from  Security.Role where Role in ( 'Employee','Personal','Business','Affiliate'))