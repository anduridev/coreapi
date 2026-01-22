
------------>Rapidz

IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'Registration Process')
BEGIN
update Common.TenantConfigurations set ValueorJson ='{"IsKycRequired":true,"IsEmailApprovalRequired":true,"IsPhNoApprovalRequired":true,"IsCustAdminApproval":true,"AccountType":"Personal","IsReferralRequiredOrNot":true,"IsReferralMandatory":false,"IsApprovalRequireWhileSignup":true,"isAddressRequiredWhileSignup":false,"IsInitialKycRequired":true,"IsInitialVaultRequired":true,"ReferralValueType":"netprofit","kycType":"SumSub","chooseAccount":{"web":{"chooseAccount":"Both"},"mobile":{"chooseAccount":"Personal"}},"IsSumsubShowOnPending":false,"IsAssignPersonalRoleOnInvite": false}' 
where name='Registration Process';
End


------------>Paybase
IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'Registration Process')
BEGIN
update Common.TenantConfigurations set ValueorJson ='{"IsKycRequired":true,"IsEmailApprovalRequired":true,"IsPhNoApprovalRequired":true,"IsCustAdminApproval":false,"AccountType":"Personal","IsReferralRequiredOrNot":false,"IsReferralMandatory":false,"IsApprovalRequireWhileSignup":true,"isAddressRequiredWhileSignup":false,"IsInitialKycRequired":true,"IsInitialVaultRequired":true,"ReferralValueType":"netprofit","kycType":"SumSub","chooseAccount":{"web":{"chooseAccount":"Business"},"mobile":{"chooseAccount":"Business"}},"IsSumsubShowOnPending":true, "IsAssignPersonalRoleOnInvite": false}' 
where name='Registration Process';
End

------------>Fastxe

IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'Registration Process')
BEGIN
update Common.TenantConfigurations set ValueorJson ='{"IsKycRequired":true,"IsEmailApprovalRequired":true,"IsPhNoApprovalRequired":true,"IsCustAdminApproval":false,"AccountType":"Personal","IsReferralRequiredOrNot":true,"IsReferralMandatory":false,"IsApprovalRequireWhileSignup":false,"isAddressRequiredWhileSignup":false,"IsInitialKycRequired":false,"IsInitialVaultRequired":true,"ReferralValueType":"netprofit","kycType":"Sumsub","chooseAccount":{"web":{"chooseAccount":"Both"},"mobile":{"chooseAccount":"Both"}},"IsSumsubShowOnPending":true, "IsAssignPersonalRoleOnInvite": false}' 
where name='Registration Process';
End



----------------->kyropay
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Member.TeamInvites'
      AND COLUMN_NAME = 'MemberId'
)
BEGIN
    ALTER TABLE Member.TeamInvites
    ADD MemberId VARCHAR(25);
END

if not exists(SELECT * FROM sys.columns WHERE Name = N'FavoriteName' AND Object_ID = Object_ID(N'Member.CustomerWallet'))
Begin
Alter table member.customerwallet add FavoriteName nvarchar (100) NULL
end

if not exists(SELECT * FROM sys.columns WHERE Name = N'IsFreeCard' AND Object_ID = Object_ID(N'Member.CustomerWallet'))
Begin
Alter table Master.Products add IsFreeCard bit NULL
end


if not exists(select 1 from Common.StateChange where ToStates ='Pending,Approved,Rejected' and FromState ='Submitted' and Type ='Kyc-Kyb')
begin
update Common.StateChange set ToStates ='Pending,Approved,Rejected' where FromState ='Submitted' and Type ='Kyc-Kyb'
end 


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'BusinessCustomerId') AND Object_ID = Object_ID(N'Member.ProviderCustomers'))
BEGIN
alter table Member.ProviderCustomers  add BusinessCustomerId uniqueidentifier NULl
END
GO


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'BusinessInfromationId') AND Object_ID = Object_ID(N'Member.ProviderCustomers'))
BEGIN
alter table Member.ProviderCustomers  add BusinessInfromationId uniqueidentifier NULl
END
GO
