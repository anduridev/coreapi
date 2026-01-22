update security.rolepermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"name":"ApproveorReject","isEnabled":true,"icon":"approveorreject"}],"Tabs":[{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Card History","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}' where permissionkey='Admin_Cards'




update master.Products set Assoc='https://devdottstoragespace.blob.core.windows.net/arthaimages/visa.png' where type='cards' and assoc='Visa'
update security.rolepermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"name":"ApproveorReject","isEnabled":true,"icon":"approveorreject"}],"Tabs":[{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Card History","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}' where permissionkey='Admin_Cards'


IF NOT EXISTS (
    SELECT 1 
    FROM sys.columns 
    WHERE Name = N'price_change_percentage_24h' 
      AND Object_ID = Object_ID(N'MarketData.ExchangeapiRates')
)
BEGIN
    ALTER TABLE MarketData.ExchangeapiRates ADD  price_change_percentage_24h decimal(36,18)
END

IF EXISTS (SELECT 1 FROM security.rolepermission WHERE appname = 'admin' AND featurename = 'customers' AND screenname = 'customers' AND permissionkey = 'admin_customers' AND RoleId = 'B6A990F4-E7DC-465D-AFBA-0553D3B3D4DE')
BEGIN
    UPDATE security.rolepermission SET permissions = '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"Affiliate","IsEnabled":true,"Icon":"affiliate"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}' WHERE appname = 'admin' AND featurename = 'customers' AND screenname = 'customers' AND permissionkey = 'admin_customers' AND RoleId = 'B6A990F4-E7DC-465D-AFBA-0553D3B3D4DE';
END


update Common.JsonList set JsonData='{"TransactionScreens":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Vaults","Code":"Vaults","Recorder":2},{"Name":"Exchange","Code":"Exchange","Recorder":3},{"Name":"Banks","Code":"Banks","Recorder":4},{"Name":"Cards","Code":"Cards","Recorder":5}]}' where Name='TransactionScreen'



update Security.RolePermission set Permissions='{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Fiat","isEnabled":true,"icon":"","actions":[{"name":"View","isEnabled":true,"icon":"view-permission"},{"name":"Add","isEnabled":true,"icon":"add-permission"},{"name":"Edit","isEnabled":true,"icon":"Edit-links"},{"name":"Disable","isEnabled":true,"icon":"disable"}]},{"name":"Crypto","isEnabled":true,"icon":"","actions":[{"name":"View","isEnabled":true,"icon":"view-permission"},{"name":"Add","isEnabled":true,"icon":"add-permission"},{"name":"Edit","isEnabled":true,"icon":"Edit-links"},{"name":"Disable","isEnabled":true,"icon":"disable"}]}]}' where FeatureName='payees' and AppName='customer'


update  Security.RolePermission set Permissions='{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Crypto","isEnabled":true,"icon":"","actions":[{"name":"Add","isEnabled":true,"icon":"add-permission"}]},{"name":"Fiat","isEnabled":true,"icon":""}]}' where FeatureName='vaults' and AppName='customer'