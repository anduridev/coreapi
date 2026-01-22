
 ---Layout Permissions--

------------PaybaseTst permissions-------------

UPDATE RP
SET RP.Permissions =
CASE

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Notices'
     AND RP.Permissionkey = 'Admin_Settings_Notices'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'


    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'AuditLogs'
     AND RP.Permissionkey = 'Admin_Settings_AuditLogs'
    THEN '{"Actions":[{"Name":"View","IsEnabled":false,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'


    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Commissions'
     AND RP.Permissionkey = 'Admin_Settings_Commissions'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Enable/Disable","IsEnabled":true,"Icon":""},{"Name":"Set Default","IsEnabled":true,"Icon":""},{"Name":"Set Fees","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'


    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Banks'
     AND RP.Permissionkey = 'Admin_Settings_Banks'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'


    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Cards Set Up'
     AND RP.Permissionkey = 'Admin_Settings_Cards_Setup'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Suspend","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'


    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Users'
     AND RP.Permissionkey = 'Admin_Settings_Users'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'


    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Roles'
     AND RP.Permissionkey = 'Admin_Settings_Roles'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Compliance'
     AND RP.ScreenName = 'Compliance'
     AND RP.Permissionkey = 'Admin_Compliance'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[{"name":"KYC","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"KYT","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Payees","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Cases","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}'

    WHEN RP.FeatureName = 'Cases'
     AND RP.ScreenName = 'Cases'
     AND RP.Permissionkey = 'Admin_Cases'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}]},{"Name":"Templates","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Delete","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}]}]}'

    WHEN RP.FeatureName = 'Transactions'
     AND RP.ScreenName = 'Transactions'
     AND RP.Permissionkey = 'Admin_Transactions'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"Deposit Fiat Add","isEnabled":true,"icon":"add-icon"},{"name":"Deposit Fiat Edit","isEnabled":true,"icon":"add-icon"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""},{"Name":"Fund Reversal","IsEnabled":true,"Icon":"fundreversal"}],"tabs":[]}'

    WHEN RP.FeatureName = 'Payees'
     AND RP.ScreenName = 'Payees'
     AND RP.Permissionkey = 'Admin_Payees'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[]}'

    WHEN RP.FeatureName = 'Payments'
     AND RP.ScreenName = 'Payments'
     AND RP.Permissionkey = 'Admin_Payments'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Accounts'
     AND RP.ScreenName = 'Accounts'
     AND RP.Permissionkey = 'Admin_BankAccounts'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"KYC/KYB Details","IsEnabled":true,"Icon":"kyckybdetails"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Exchange'
     AND RP.ScreenName = 'Exchange'
     AND RP.Permissionkey = 'Admin_Exchange'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Cards'
     AND RP.ScreenName = 'Cards'
     AND RP.Permissionkey = 'Admin_Cards'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"name":"ApproveorReject","isEnabled":true,"icon":"approveorreject"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Card History","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'

    WHEN RP.FeatureName = 'Customers'
     AND RP.ScreenName = 'Customers'
     AND RP.Permissionkey = 'Admin_Customers'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"},{"Name":"Enable/Disable Pooled Account","IsEnabled":true,"Icon":"Pooled Account","Actions":[{"Name":"Enable","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""}]},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-ico"}]},{"name":"Personal Information","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]}]}'


    WHEN RP.FeatureName = 'Support Tickets'
     AND RP.ScreenName = 'Support Tickets'
     AND RP.Permissionkey = 'Support_Tickets'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Add","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[{"name":"All Tickets","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Create","isEnabled":true,"icon":""},{"name":"Reply","isEnabled":true,"icon":""}]}]}'
    ELSE RP.Permissions
END
FROM Security.RolePermission RP
JOIN Security.[Role] R ON R.Id = RP.RoleId
WHERE R.Role IN ('Admin','Finance','Support','Compliance');


------------PaybaseTst permissions-------------




------------Rapidz projects permissions-------------



UPDATE RP
SET RP.Permissions =
CASE
    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Notices'
     AND RP.Permissionkey = 'Admin_Settings_Notices'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'AuditLogs'
     AND RP.Permissionkey = 'Admin_Settings_AuditLogs'
    THEN '{"Actions":[{"Name":"View","IsEnabled":false,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Commissions'
     AND RP.Permissionkey = 'Admin_Settings_Commissions'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Enable/Disable","IsEnabled":true,"Icon":""},{"Name":"Set Default","IsEnabled":true,"Icon":""},{"Name":"Set Fees","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Banks'
     AND RP.Permissionkey = 'Admin_Settings_Banks'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Cards Set Up'
     AND RP.Permissionkey = 'Admin_Settings_Cards_Setup'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Suspend","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Users'
     AND RP.Permissionkey = 'Admin_Settings_Users'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Roles'
     AND RP.Permissionkey = 'Admin_Settings_Roles'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Compliance'
     AND RP.ScreenName = 'Compliance'
     AND RP.Permissionkey = 'Admin_Compliance'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[{"name":"KYC","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"KYT","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Payees","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Cases","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}'

    WHEN RP.FeatureName = 'Cases'
     AND RP.ScreenName = 'Cases'
     AND RP.Permissionkey = 'Admin_Cases'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}]},{"Name":"Templates","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Delete","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}]}]}'

    WHEN RP.FeatureName = 'Transactions'
     AND RP.ScreenName = 'Transactions'
     AND RP.Permissionkey = 'Admin_Transactions'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"Deposit Fiat Add","isEnabled":true,"icon":"add-icon"},{"name":"Deposit Fiat Edit","isEnabled":true,"icon":"add-icon"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""},{"Name":"Fund Reversal","IsEnabled":true,"Icon":"fundreversal"}],"tabs":[]}'

    WHEN RP.FeatureName = 'AddressBook'
     AND RP.ScreenName = 'Address Book'
     AND RP.Permissionkey = 'Admin_Address_Book'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[]}'

    WHEN RP.FeatureName = 'Payments'
     AND RP.ScreenName = 'Payments'
     AND RP.Permissionkey = 'Admin_Payments'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Accounts'
     AND RP.ScreenName = 'Accounts'
     AND RP.Permissionkey = 'Admin_BankAccounts'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"KYC/KYB Details","IsEnabled":true,"Icon":"kyckybdetails"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Exchange'
     AND RP.ScreenName = 'Exchange'
     AND RP.Permissionkey = 'Admin_Exchange'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Cards'
     AND RP.ScreenName = 'Cards'
     AND RP.Permissionkey = 'Admin_Cards'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"name":"ApproveorReject","isEnabled":true,"icon":"approveorreject"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Card History","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'

    WHEN RP.FeatureName = 'Customers'
     AND RP.ScreenName = 'Customers'
     AND RP.Permissionkey = 'Admin_Customers'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Address Book","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'

     WHEN RP.FeatureName = 'Support Tickets'
     AND RP.ScreenName = 'Support Tickets'
     AND RP.Permissionkey = 'Support_Tickets'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Add","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[{"name":"All Tickets","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Create","isEnabled":true,"icon":""},{"name":"Reply","isEnabled":true,"icon":""}]}]}'
    ELSE RP.Permissions
END
FROM Security.RolePermission RP
JOIN Security.[Role] R ON R.Id = RP.RoleId
WHERE R.Role IN ('Admin', 'Finance', 'Support', 'Compliance');


------------Rapidz projects permissions-------------


------------Fast-XE projects permissions-------------



UPDATE RP
SET RP.Permissions =
CASE
    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Notices'
     AND RP.Permissionkey = 'Admin_Settings_Notices'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'AuditLogs'
     AND RP.Permissionkey = 'Admin_Settings_AuditLogs'
    THEN '{"Actions":[{"Name":"View","IsEnabled":false,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Commissions'
     AND RP.Permissionkey = 'Admin_Settings_Commissions'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Enable/Disable","IsEnabled":true,"Icon":""},{"Name":"Set Default","IsEnabled":true,"Icon":""},{"Name":"Set Fees","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Banks'
     AND RP.Permissionkey = 'Admin_Settings_Banks'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Cards Set Up'
     AND RP.Permissionkey = 'Admin_Settings_Cards_Setup'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Suspend","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Users'
     AND RP.Permissionkey = 'Admin_Settings_Users'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Disable","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Settings'
     AND RP.ScreenName = 'Roles'
     AND RP.Permissionkey = 'Admin_Settings_Roles'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Compliance'
     AND RP.ScreenName = 'Compliance'
     AND RP.Permissionkey = 'Admin_Compliance'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[{"name":"KYC","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"KYT","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Payees","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Cases","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}'

    WHEN RP.FeatureName = 'Cases'
     AND RP.ScreenName = 'Cases'
     AND RP.Permissionkey = 'Admin_Cases'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}]},{"Name":"Templates","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""},{"Name":"Delete","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}]}]}'

    WHEN RP.FeatureName = 'Transactions'
     AND RP.ScreenName = 'Transactions'
     AND RP.Permissionkey = 'Admin_Transactions'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"Deposit Fiat Add","isEnabled":true,"icon":"add-icon"},{"name":"Deposit Fiat Edit","isEnabled":true,"icon":"add-icon"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""},{"Name":"Fund Reversal","IsEnabled":true,"Icon":"fundreversal"}],"tabs":[]}'

    WHEN RP.FeatureName = 'AddressBook'
     AND RP.ScreenName = 'Address Book'
     AND RP.Permissionkey = 'Admin_Address_Book'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[]}'


    WHEN RP.FeatureName = 'Payees'
     AND RP.ScreenName = 'Payees'
     AND RP.Permissionkey = 'Admin_Payees'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[]}'


    WHEN RP.FeatureName = 'Payments'
     AND RP.ScreenName = 'Payments'
     AND RP.Permissionkey = 'Admin_Payments'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Accounts'
     AND RP.ScreenName = 'Accounts'
     AND RP.Permissionkey = 'Admin_BankAccounts'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"KYC/KYB Details","IsEnabled":true,"Icon":"kyckybdetails"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Exchange'
     AND RP.ScreenName = 'Exchange'
     AND RP.Permissionkey = 'Admin_Exchange'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'

    WHEN RP.FeatureName = 'Cards'
     AND RP.ScreenName = 'Cards'
     AND RP.Permissionkey = 'Admin_Cards'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"name":"ApproveorReject","isEnabled":true,"icon":"approveorreject"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Card History","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'

    WHEN RP.FeatureName = 'Customers'
     AND RP.ScreenName = 'Customers'
     AND RP.Permissionkey = 'Admin_Customers'
    THEN '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'

     WHEN RP.FeatureName = 'Support Tickets'
     AND RP.ScreenName = 'Support Tickets'
     AND RP.Permissionkey = 'Support_Tickets'
    THEN '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Add","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"tabs":[{"name":"All Tickets","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Create","isEnabled":true,"icon":""},{"name":"Reply","isEnabled":true,"icon":""}]}]}'
    ELSE RP.Permissions
END
FROM Security.RolePermission RP
JOIN Security.[Role] R ON R.Id = RP.RoleId
WHERE R.Role IN ('Admin', 'Finance', 'Support', 'Compliance');









----Fast-XE TST-------- Rename The URL


IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance_Transactions' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance_Transactions','https://tstadmin.fast-xe.com/','v1/admin/transactions',
'{\"columns\":[{\"field\":\"txId\",\"title\":\"ID\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false,\"locked\":true},{\"field\":\"date\",\"title\":\"Date\",\"filter\":\"date\",\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"actionType\",\"title\":\"Transaction Type\",\"filter\":true,\"sortable\":true,\"width\":200,\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"amount\",\"title\":\"Amount\",\"filter\":false,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"sortable\":false,\"isFiltered\":false},{\"field\":\"accountNumberOrAddress\",\"title\":\"AccountNumber/Address\",\"filter\":true,\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false},{\"field\":\"riskscore\",\"title\":\"KYT Score (%)\",\"filter\":false,\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"isFiltered\":false},{\"field\":\"amlStatus\",\"title\":\"KYT Status\",\"filter\":false,\"sortable\":false,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false},{\"field\":\"state\",\"title\":\"Status\",\"filter\":true,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":8,\"originalIndex\":8,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO


IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance_Payees' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance_Payees','https://tstadmin.fast-xe.com/','v1/admin/payees',
'{\"columns\":[{\"field\":\"name\",\"title\":\"Customer Name\",\"filter\":true,\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false,\"locked\":true},{\"field\":\"type\",\"title\":\"Type\",\"filter\":true,\"width\":150,\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"walletaddress\",\"title\":\"Wallet Address/Account Number/IBAN\",\"filter\":true,\"width\":350,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"network\",\"title\":\"Network/BIC/SWIFT/Sort Number\",\"filter\":true,\"width\":350,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false},{\"field\":\"kytScore\",\"title\":\"KYT Score (%)\",\"filter\":false,\"sortable\":false,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false},{\"field\":\"amlStatus\",\"title\":\"KYT Status\",\"filter\":true,\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"Filtered\":false},{\"field\":\"whiteListStatus\",\"title\":\"Status\",\"filter\":true,\"sortable\":true,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO


IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance_Cases' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance_Cases','https://tstadmin.fast-xe.com/','v1/admin/cases',
'{\"columns\":[{\"field\":\"number\",\"title\":\"Case Number\",\"filter\":true,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false,\"locked\":true},{\"field\":\"createdDate\",\"title\":\"Date\",\"filter\":true,\"width\":220,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"title\",\"title\":\"Case Title\",\"filter\":true,\"width\":320,\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"name\",\"title\":\"Customer Name\",\"filter\":true,\"width\":170,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false},{\"field\":\"email\",\"title\":\"Email\",\"filter\":true,\"width\":220,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false},{\"field\":\"createdBy\",\"title\":\"Created By\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"isFiltered\":false},{\"field\":\"modifiedBy\",\"title\":\"Modified By\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false},{\"field\":\"state\",\"title\":\"State\",\"filter\":true,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":8,\"originalIndex\":8,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO



IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance_Customer_Transactions' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance_Customer_Transactions','https://tstadmin.fast-xe.com/','v1/admin/customers/{id}/transactions',
'{\"columns\":[{\"field\":\"txId\",\"title\":\"ID\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false,\"locked\":true},{\"field\":\"date\",\"title\":\"Date\",\"filter\":\"date\",\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"actionType\",\"title\":\"Transaction Type\",\"filter\":true,\"sortable\":true,\"width\":200,\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"amount\",\"title\":\"Amount\",\"filter\":false,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"sortable\":false,\"isFiltered\":false},{\"field\":\"accountNumberOrAddress\",\"title\":\"AccountNumber/Address\",\"filter\":true,\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false},{\"field\":\"riskscore\",\"title\":\"KYT Score (%)\",\"filter\":false,\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"isFiltered\":false},{\"field\":\"amlStatus\",\"title\":\"KYT Status\",\"filter\":false,\"sortable\":false,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false},{\"field\":\"state\",\"title\":\"Status\",\"filter\":true,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":8,\"originalIndex\":8,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO


IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance_Customer_Payees' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance_Customer_Payees','https://tstadmin.fast-xe.com/','v1/admin/customers/{id}/payees',
'{\"columns\":[{\"field\":\"name\",\"title\":\"Customer Name\",\"filter\":true,\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false,\"locked\":true},{\"field\":\"type\",\"title\":\"Type\",\"filter\":true,\"width\":150,\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"walletaddress\",\"title\":\"Wallet Address/Account Number/IBAN\",\"filter\":true,\"width\":350,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"network\",\"title\":\"Network/BIC/SWIFT/Sort Number\",\"filter\":true,\"width\":350,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false},{\"field\":\"kytScore\",\"title\":\"KYT Score (%)\",\"filter\":false,\"sortable\":false,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false},{\"field\":\"amlStatus\",\"title\":\"KYT Status\",\"filter\":true,\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"isFiltered\":false},{\"field\":\"whiteListStatus\",\"title\":\"Status\",\"filter\":true,\"sortable\":true,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO

IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance_Customer_Cases' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance_Customer_Cases','https://tstadmin.fast-xe.com/','v1/admin/CustomerCases',
'{\"columns\":[{\"field\":\"number\",\"title\":\"Case Number\",\"filter\":true,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false,\"locked\":true},{\"field\":\"createdDate\",\"title\":\"Date\",\"filter\":true,\"width\":220,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"title\",\"title\":\"Case Title\",\"filter\":true,\"width\":320,\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"name\",\"title\":\"Customer Name\",\"filter\":true,\"width\":170,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false},{\"field\":\"email\",\"title\":\"Email\",\"filter\":true,\"width\":220,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false},{\"field\":\"createdBy\",\"title\":\"Created By\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"isFiltered\":false},{\"field\":\"modifiedBy\",\"title\":\"Modified By\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false},{\"field\":\"state\",\"title\":\"State\",\"filter\":true,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":8,\"originalIndex\":8,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO


IF NOT EXISTS (
    SELECT 1
    FROM Security.RolePermission RP
    WHERE RP.FeatureName = 'Compliance'
      AND RP.ScreenName = 'Compliance Customers'
      AND RP.Permissionkey = 'Admin_Compliance_Customers'
      AND RP.ParentId = 'bbd12e43-d138-4d87-8550-294879461185'
      AND RP.ClassName = 'icon customers-icon'
      AND RP.Path = '/Compliance/customers'
      AND RP.RoleId IN (
            SELECT Id
            FROM Security.[Role]
            WHERE Role IN ('Admin', 'Finance', 'Support', 'Compliance')
      )
)
BEGIN
    INSERT INTO Security.RolePermission
    (
        Id,
        RoleId,
        AppName,
        FeatureName,
        ScreenName,
        Permissionkey,
        Permissions,
        IsEnabled,
        Status,
        RecOrder,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        ParentId,
        Path,
        ClassName,
        IsAnalytics,
        IsEnableHelpLink,
        HelpLinkURL
    )
    SELECT
        NEWID(),
        R.Id,
        'Admin',
        'Compliance',
        'Compliance Customers',
        'Admin_Compliance_Customers',
        '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":""},{"name":"Save Layout","isEnabled":true,"icon":""},{"name":"Reset Layout","isEnabled":true,"icon":""},{"name":"Clear Filters","isEnabled":true,"icon":""},{"name":"Refresh","isEnabled":true,"icon":""}],"tabs":[{"name":"KYC/KYB","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Transactions (KYT)","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":""}]},{"name":"Payees (KYT)","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":""}]},{"name":"Cases","isEnabled":true,"icon":null,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}',
        1,
        1,
        13,
        GETUTCDATE(),
        'System',
        NULL,
        NULL,
        'bbd12e43-d138-4d87-8550-294879461185',
        '/Compliance/customers',
        'icon customers-icon',
        0,
        0,
        NULL
    FROM Security.[Role] R
    WHERE R.Role IN ('Admin', 'Finance', 'Support', 'Compliance');
END



IF NOT EXISTS (
    SELECT 1
    FROM Security.RolePermission RP
    WHERE RP.FeatureName = 'Compliance'
      AND RP.ScreenName = 'Transactions (KYT)'
      AND RP.Permissionkey = 'Admin_Compliance_Transactions'
      AND RP.ParentId = 'bbd12e43-d138-4d87-8550-294879461185'
      AND RP.ClassName = 'icon transactions-icon'
      AND RP.Path = '/Compliance/transactions'
      AND RP.RoleId IN (
            SELECT Id
            FROM Security.[Role]
            WHERE Role IN ('Admin', 'Finance', 'Support', 'Compliance')
      )
)
BEGIN
    INSERT INTO Security.RolePermission
    (
        Id,
        RoleId,
        AppName,
        FeatureName,
        ScreenName,
        Permissionkey,
        Permissions,
        IsEnabled,
        Status,
        RecOrder,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        ParentId,
        Path,
        ClassName,
        IsAnalytics,
        IsEnableHelpLink,
        HelpLinkURL
    )
    SELECT
        NEWID(),
        R.Id,
        'Admin',
        'Compliance',
        'Transactions (KYT)',
        'Admin_Compliance_Transactions',
        '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":""},{"name":"Save Layout","isEnabled":true,"icon":""},{"name":"Reset Layout","isEnabled":true,"icon":""},{"name":"Clear Filters","isEnabled":true,"icon":""},{"name":"Refresh","isEnabled":true,"icon":""}],"tabs":[]}',
        1,
        1,
        14,
        GETUTCDATE(),
        'System',
        NULL,
        NULL,
        'bbd12e43-d138-4d87-8550-294879461185',
        '/Compliance/transactions',
        'icon transactions-icon',
        0,
        0,
        NULL
    FROM Security.[Role] R
    WHERE R.Role IN ('Admin', 'Finance', 'Support', 'Compliance');
END



IF NOT EXISTS (
    SELECT 1
    FROM Security.RolePermission RP
    WHERE RP.FeatureName = 'Compliance'
      AND RP.ScreenName = 'Payees (KYT)'
      AND RP.Permissionkey = 'Admin_Compliance_Payees'
      AND RP.ParentId = 'bbd12e43-d138-4d87-8550-294879461185'
      AND RP.ClassName = 'icon payees-icon'
      AND RP.Path = '/Compliance/payees'
      AND RP.RoleId IN (
            SELECT Id
            FROM Security.[Role]
            WHERE Role IN ('Admin', 'Finance', 'Support', 'Compliance')
      )
)
BEGIN
    INSERT INTO Security.RolePermission
    (
        Id,
        RoleId,
        AppName,
        FeatureName,
        ScreenName,
        Permissionkey,
        Permissions,
        IsEnabled,
        Status,
        RecOrder,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        ParentId,
        Path,
        ClassName,
        IsAnalytics,
        IsEnableHelpLink,
        HelpLinkURL
    )
    SELECT
        NEWID(),
        R.Id,
        'Admin',
        'Compliance',
        'Payees (KYT)',
        'Admin_Compliance_Payees',
        '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":""},{"name":"Save Layout","isEnabled":true,"icon":""},{"name":"Reset Layout","isEnabled":true,"icon":""},{"name":"Clear Filters","isEnabled":true,"icon":""},{"name":"Refresh","isEnabled":true,"icon":""}],"tabs":[]}',
        1,
        1,
        15,
        GETUTCDATE(),
        'System',
        NULL,
        NULL,
        'bbd12e43-d138-4d87-8550-294879461185',
        '/Compliance/payees',
        'icon payees-icon',
        0,
        0,
        NULL
    FROM Security.[Role] R
    WHERE R.Role IN ('Admin', 'Finance', 'Support', 'Compliance');
END


IF NOT EXISTS (
    SELECT 1
    FROM Security.RolePermission RP
    WHERE RP.FeatureName = 'Compliance'
      AND RP.ScreenName = 'Cases'
      AND RP.Permissionkey = 'Admin_Compliance_Cases'
      AND RP.ParentId = 'bbd12e43-d138-4d87-8550-294879461185'
      AND RP.ClassName = 'icon cases-icon'
      AND RP.Path = '/Compliance/cases'
      AND RP.RoleId IN (
            SELECT Id
            FROM Security.[Role]
            WHERE Role IN ('Admin', 'Finance', 'Support', 'Compliance')
      )
)
BEGIN
    INSERT INTO Security.RolePermission
    (
        Id,
        RoleId,
        AppName,
        FeatureName,
        ScreenName,
        Permissionkey,
        Permissions,
        IsEnabled,
        Status,
        RecOrder,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        ParentId,
        Path,
        ClassName,
        IsAnalytics,
        IsEnableHelpLink,
        HelpLinkURL
    )
    SELECT
        NEWID(),
        R.Id,
        'Admin',
        'Compliance',
        'Cases',
        'Admin_Compliance_Cases',
        '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Save Layout","isEnabled":true,"icon":""},{"name":"Reset Layout","isEnabled":true,"icon":""},{"name":"Clear Filters","isEnabled":true,"icon":""},{"name":"Refresh","isEnabled":true,"icon":""}],"tabs":[]}',
        1,
        1,
        16,
        GETUTCDATE(),
        'System',
        NULL,
        NULL,
        'bbd12e43-d138-4d87-8550-294879461185',
        '/Compliance/cases',
        'icon cases-icon',
        0,
        0,
        NULL
    FROM Security.[Role] R
    WHERE R.Role IN ('Admin', 'Finance', 'Support', 'Compliance');
END