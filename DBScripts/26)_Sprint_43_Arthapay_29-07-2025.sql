IF NOT EXISTS (
    SELECT CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) AS TABLENAME
    FROM INFORMATION_SCHEMA.TABLES
    WHERE CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) = 'Common.PayeeAccountsDetails'
)
BEGIN
    CREATE TABLE [Common].[PayeeAccountsDetails] (
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [TypeId] UNIQUEIDENTIFIER NOT NULL, -- PayeeId
        [ModuleName] NVARCHAR(50) NULL,     -- Bank, Cards
        [ProviderName] NVARCHAR(50) NULL,   -- Fiatrepublic, Mesta, Easylinks
        [ProviderRequestJson] NVARCHAR(MAX) NULL, -- Request payload
        [ProviderRefId] NVARCHAR(50) NULL,  -- ProviderId
        [ProviderStatus] NVARCHAR(50) NULL, -- Submitted, Approved, Rejected
        [FailedRemarks] NVARCHAR(250) NULL, -- Provider Rejected reason
        [Remarks] NVARCHAR(500) NULL,       -- Additional information
        [CreatedDate] DATETIME2(7) NOT NULL,
        [ModifiedDate] DATETIME2(7) NULL,
 
        CONSTRAINT [PK_PayeeAccountsDetails_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
CONSTRAINT [FK_PayeeAccountsDetails_TypeId] FOREIGN KEY ([TypeId]) REFERENCES [Common].[PayeeAccounts] ([Id])
 
    )
END
GO

---------------29-07-2025---
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'Customer'
      AND COLUMN_NAME = 'ReKYC'
)
BEGIN
    -- Step 2: Add the 'ReKYC' column with VARCHAR type
    ALTER TABLE Member.Customer
    ADD ReKYC VARCHAR(100) NULL;  -- Add the column with a maximum length of 100 characters
END
GO
----------29-07-2025----
IF NOT EXISTS (
    SELECT 1 FROM Common.StateChange 
    WHERE Type = 'ReKyc' AND FromState = 'ParitalKyc' AND ToStates = 'Forcedkyc'
)
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES (NEWID(), 'ReKyc', 'ParitalKyc', 'Forcedkyc', 1, NULL);
END

IF NOT EXISTS (
    SELECT 1 FROM Common.StateChange 
    WHERE Type = 'ReKyc' AND FromState = 'Forcedkyc' AND ToStates = 'ParitalKyc'
)
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES (NEWID(), 'ReKyc', 'Forcedkyc', 'ParitalKyc', 1, NULL);
END

-------29-07-2025---- Adding Permision For Rekyc---
DECLARE @existingPermissions NVARCHAR(MAX)

SELECT @existingPermissions = Permissions
FROM Security.RolePermission
WHERE FeatureName = 'Customers'

-- Update only if 'Rekyc' action is not already included
IF @existingPermissions NOT LIKE '%"Name":"Rekyc"%'
BEGIN
    UPDATE Security.RolePermission
    SET Permissions = '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"Affiliate","IsEnabled":true,"Icon":"affiliate"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Rekyc","IsEnabled":true,"Icon":"rekyc"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'
    WHERE FeatureName = 'Customers'
END

----------------------------------------31-07-2025---------------------------------------------------------------------------
IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'Admin' AND FeatureName = 'Accounts' AND ScreenName = 'Accounts' AND PermissionKey = 'Admin_BankAccounts') 
BEGIN 
UPDATE Security.RolePermission SET Permissions = '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"KYC/KYB Details","IsEnabled":true,"Icon":"kyckybdetails"}],"Tabs":[]}' WHERE AppName = 'Admin' AND FeatureName = 'Accounts' 
AND ScreenName = 'Accounts' AND PermissionKey = 'Admin_BankAccounts' 
END


IF NOT EXISTS (SELECT 1 FROM [Common].[Template] WHERE Code = 'Payment Link')
BEGIN
    INSERT INTO [Common].[Template] (Id, Code, Subject, TemplateContent, Status, Type, ScreenName)
    VALUES (NEWID(), 'Payment Link', 'Payment Link', '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><link href="https://fonts.googleapis.com/css2?family=Lato:ital,wght@0,100;0,300;0,400;0,700;0,900;1,100;1,300;1,400;1,700;1,900&display=swap" rel="stylesheet"><style type="text/css">body{font-size:16px;padding:16px;font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto;background-color:#151619;color:#fff}th{text-align:left}.items-table th{padding:16px;font-size:14px;font-weight:600}.items-table td{padding:12px 16px;font-size:14px;font-weight:400}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:706px" cellpadding="0" cellspacing="0"><tbody><tr><td><p style="font-size:30px;font-weight:500;color:#fff;margin:4px 0">{{Amount}} {{Currency}}</p></td><td style="text-align:end"><p style="font-size:18px;font-weight:600;color:#b6b8ba;margin:0">{{PaymentType}}</p><p style="font-size:14px;font-weight:400;color:#b6b8ba">Order ID : {{OrderId}}</p><p style="font-size:14px;font-weight:400">Due Date : {{RenderDueDate}}</p></td></tr><tr><td colspan="2"><div style="border-radius:2px;border:1px solid rgba(216,244,246,.09);background:rgba(56,57,59,.04);padding:0 136px;margin-top:20px"><table style="width:100%" cellspacing="0"><tr><td style="text-align:center;padding:20px 0"><h1 style="font-size:18px;font-weight:600">{{Currency}} </h1><img src="{{QRCodeUrl}}" style="display:inline-block!important;width:152px;margin:0 auto" alt=""><p style="font-size:14px;font-weight:400;color:#b6b8ba;margin:0;margin-top:10px">{{DueAmount}} {{Currency}}</p><div style="display:flex;justify-content:center"><p style="font-size:10px;font-weight:600;color:{};">{{InvoiceState}}</p></div><p style="font-size:14px;font-weight:400;color:rgba(255,255,255,.55);margin-top:20px"><strong style="font-weight:700;color:rgba(255,255,255,255)">Note :</strong> Please double-check all details, including the selected currency before Payment. Incorrect information may result in a loss of funds.</p><div><p style="color:#b6b8ba;font-family:Lato;font-size:14px;font-weight:600;margin-bottom:6px">Payment Link</p><p style="margin:0;color:#bd9529;font-size:16px;font-weight:500;display:inline-block!important" id="copyPaymentLink">{{PaymentLink}} <img style="vertical-align:middle;margin-left:8px;cursor:pointer;display:inline-block" src="https://devdottstoragespace.blob.core.windows.net/arthaimages/copy_icon.svg" alt="" onclick="copyPaymentLink"></p></div><div><p style="color:rgba(255,255,255,.5);font-family:Lato;font-size:14px;font-weight:500;margin-bottom:6px">Share it on</p><a href="https://wa.me/" target="_blank" style="color:transparent;text-decoration:none"><img src="https://devdottstoragespace.blob.core.windows.net/arthaimages/whatsapp.svg" style="margin-right:20px;cursor:pointer;display:inline-block!important" alt=""></a><a href="mailto:" style="color:transparent;text-decoration:none"><img src="https://devdottstoragespace.blob.core.windows.net/arthaimages/email.svg" alt="" style="cursor:pointer;display:inline-block!important"></a></div></div></td></tr></table></div></td></tr></tbody></table></body></html>', 1, 'Payment Link', 'Payment Invoice'
    )
END
GO
------------------------------------------------------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'BankState' AND FromState = 'Pending' AND ToStates = 'Rejected,Approved')
BEGIN
    INSERT INTO Common.StateChange(Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES (NEWID(), 'BankState', 'Pending', 'Rejected,Approved', 1, NULL)
END


IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'BankState' AND FromState = 'Submitted' AND ToStates = 'Pending,Approved')
BEGIN
    INSERT INTO Common.StateChange(Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES (NEWID(), 'BankState', 'Submitted', 'Pending,Rejected', 1, NULL)
END

IF EXISTS (SELECT 1 FROM Master.Products WHERE Type = 'BankAccountCreation')
BEGIN
    UPDATE Master.Products SET KycRequirements = 'FullName,Basic,PFC,PB,PPHS,Address,NI' WHERE Type = 'BankAccountCreation'
END
GO

IF EXISTS (SELECT 1 FROM [Security].[RolePermission] WHERE FeatureName = 'Vaults' AND ScreenName = 'Vaults' AND Permissionkey = 'Customer_Vaults' AND AppName = 'Customer')
BEGIN
    UPDATE [Security].[RolePermission] SET FeatureName = 'Wallets', ScreenName = 'Wallets', Permissionkey = 'Customer_Wallets', Path = '/wallets', ClassName = 'icon wallets-menu'
    WHERE FeatureName = 'Vaults' AND ScreenName = 'Vaults' AND Permissionkey = 'Customer_Vaults' AND AppName = 'Customer'
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'IsFiatCurrency')
BEGIN
    ALTER TABLE [Master].[Products] ADD IsFiatCurrency BIT;
END
GO

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'Products' AND COLUMN_NAME = 'IsFiatCurrency')
BEGIN
    UPDATE [Master].[Products] SET IsFiatCurrency = 1 WHERE Type IS NOT NULL AND LOWER(Type) IN ('payinfiat', 'depositfiat') AND CurrencyType IS NOT NULL AND LOWER(CurrencyType) = 'fiat' AND AppName IS NOT NULL AND LOWER(AppName) IN ('payments', 'vaults');
End
GO 

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'common' AND TABLE_NAME = 'PayeeAccounts' AND COLUMN_NAME = 'DOB')
BEGIN
    ALTER TABLE common.PayeeAccounts ADD DOB DATETIME2(7) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM [Common].[AutoNumber] WHERE ScreenName = 'Payment Link')
BEGIN
    INSERT INTO [Common].[AutoNumber] (Id, ScreenName, Year, Month, Day, Format, GenerateNumber) VALUES (NEWID(), 'Payment Link', '25', '7', '30', 'PL-', '00000')
END
GO

IF EXISTS (SELECT 1 FROM [Common].[JsonList] WHERE ModuleName = 'paymentlookup')
BEGIN
    UPDATE [Common].[JsonList] SET JsonData = '{"paymentlookup": [{ "Name": "Payment Link", "Code": "PaymentLink", "Recorder": 1 }, { "Name": "Invoice", "Code": "Invoice", "Recorder": 2 }]}' WHERE ModuleName = 'paymentlookup';
END
GO

IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'KybDocumentTypes')
BEGIN
    UPDATE Common.JsonList 
    SET JsonData = N'{
            "KybDocumentTypes": [{"Name":"Directors Registry","code":"DIRECTORS_REGISTRY","Recorder":1,"isMandatory":true},{"Name":"Shareholder Registry","code":"SHAREHOLDER_REGISTRY","Recorder":2,"isMandatory":true},{"Name":"Incumbency Cert","code":"INCUMBENCY_CERT","Recorder":3,"isMandatory":true},{"Name":"Incorporation Aaticles","code":"INCORPORATION_ARTICLES","Recorder":4,"isMandatory":true},{"Name":"State Registry","code":"STATE_REGISTRY","Recorder":5,"isMandatory":true}]
        }'
    WHERE Name = 'KybDocumentTypes';
END




IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE Name = 'KybDetailSections')
BEGIN
    INSERT INTO Common.JsonList (
        Id,
        ModuleName,
        ScreenName,
        Code,
        Name,
        JsonData,
        ModifiedDate,
        ModifiedBy,
        Status
    )
    VALUES (
        NEWID(),
        'Kyc-Kyb',
        'Kyb',
        'KybDetailSections',
        'KybDetailSections',
        N'{
            "KybDetailSections": [{"Name":"UBO Details","Code":"UBO Details","Recorder":4},{"Name":"Director Details","Code":"Director Details","Recorder":5},{"Name":"Shareholder Details","Code":"Shareholder Details","Recorder":6},{"Name":"Representative Details","Code":"Representative Details","Recorder":7}]
        }',
        GETDATE(),
        'System',
        1
    );
END


IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Finance'
      AND TABLE_NAME = 'Transaction'
      AND COLUMN_NAME = 'Purpose'
)
BEGIN
    ALTER TABLE [Finance].[Transaction]
    ADD Purpose NVARCHAR(50) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Finance'
      AND TABLE_NAME = 'Transaction'
      AND COLUMN_NAME = 'SourceOfFunds'
)
BEGIN
    ALTER TABLE [Finance].[Transaction]
    ADD SourceOfFunds NVARCHAR(50) NULL;
END
GO



IF NOT EXISTS (
 
    SELECT 1
 
    FROM INFORMATION_SCHEMA.COLUMNS
 
    WHERE TABLE_SCHEMA = 'Finance'
 
      AND TABLE_NAME = 'Transaction'
 
      AND COLUMN_NAME = 'PurposeCode'
 
)
 
BEGIN
 
    ALTER TABLE [Finance].[Transaction]
 
    ADD PurposeCode NVARCHAR(50) NULL;
 
END
 
GO
IF NOT EXISTS (
 
    SELECT 1
 
    FROM INFORMATION_SCHEMA.COLUMNS
 
    WHERE TABLE_SCHEMA = 'Finance'
 
      AND TABLE_NAME = 'Transaction'
 
      AND COLUMN_NAME = 'SourceOfFundsCode'
 
)
 
BEGIN
 
    ALTER TABLE [Finance].[Transaction]
 
    ADD SourceOfFundsCode NVARCHAR(50) NULL;
 
END
 
GO

ALTER TABLE Master.Products 
ALTER COLUMN TransactionAdditionalFields NVARCHAR(MAX);
 
 
IF EXISTS (
    SELECT 1
    FROM master.Products
    WHERE type = 'payoutfiat'
)
BEGIN
    UPDATE master.Products 
    SET TransactionAdditionalFields = '[{"label":"Purpose","key":"purpose","isMandatory":"true","fieldType":"dropdown","url":"api/v1/purpose"},{"label":"Source Of Funds","key":"SourceOfFunds","isMandatory":"true","fieldType":"dropdown","url":"api/v1/sourceoffunds"}]'
    WHERE type = 'payoutfiat';
END

IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'CNY'  AND [PairName] = 'CNY' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat'),
    'ArthaPay', 'CNY', 'CNY',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END



IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'HKD'  AND [PairName] = 'HKD' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat'),
    'ArthaPay', 'HKD', 'HKD',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END







	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'JPY'  AND [PairName] = 'JPY' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat'),
    'ArthaPay', 'JPY', 'JPY',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END




IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'MYR'  AND [PairName] = 'MYR' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='MYR'),
    'ArthaPay', 'MYR', 'MYR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END



	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'KRW'  AND [PairName] = 'KRW' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='KRW'),
    'ArthaPay', 'KRW', 'KRW',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END



IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'INR'  AND [PairName] = 'INR' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='INR'),
    'ArthaPay', 'INR', 'INR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END




	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'PHP'  AND [PairName] = 'PHP' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='PHP'),
    'ArthaPay', 'PHP', 'PHP',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END




IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'THB'  AND [PairName] = 'THB' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='THB'),
    'ArthaPay', 'THB', 'THB',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END




	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'GBP'  AND [PairName] = 'GBP' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='GBP'),
    'ArthaPay', 'GBP', 'GBP',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END




	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'EUR'  AND [PairName] = 'EUR' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='EUR'),
    'ArthaPay', 'EUR', 'EUR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END



	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'NPR'  AND [PairName] = 'NPR' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='NPR'),
    'ArthaPay', 'NPR', 'NPR',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END


    	IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'USD'  AND [PairName] = 'USD' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='USD'),
    'ArthaPay', 'USD', 'USD',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END



		IF NOT EXISTS (
    SELECT 1  FROM master.Products WHERE [Type] = 'payoutfiat'  AND [Name] = 'IDR' )
BEGIN
    INSERT INTO master.Products (
        Id, Type, Provider, Name, Code, Network, CurrencyType, AppName, Remarks, CreatedDate, ModifiedDate, UserCreated,
        ModifiedBy, State, Status, RecOrder,IsAutoSettlemet)
    VALUES (  NEWID(),'payoutfiat','ArthaPay','IDR', 'IDR','IDR','Fiat',       
        'Payments', NULL, GETDATE(), GETDATE(),  'system','system', NULL, 1, 0,0);
END;
 
 
IF NOT EXISTS (
    SELECT 1  FROM master.ProductPairs WHERE [Pair] = 'SGD'  AND [PairName] = 'SGD' )
BEGIN
INSERT INTO master.ProductPairs (
    Id,  ProductId,  Provider,  Pair, PairName, Explorer,
    Status,   GasCoinNetworkId, Logo)
VALUES (
    NEWID(),(select id from master.Products where type='payoutfiat' and name='SGD'),
    'ArthaPay', 'SGD', 'SGD',                               
    'https://shasta.tronscan.org/#/transaction/', 1, NULL, NULL);	 
	END


    IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'EasyLinkCompanyDetails')
BEGIN



    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'EasyLinkCompanyDetails','[{"AddressType":"business","Country":"CHN","City":"nantong","AddressLine":"jiangsu nantong aaa street 112-1-2032","CompanyName":"PT HUTA KARYA PERSADA","TradingCompanyName":"companytradingname","CompanyRegistrationNumber":"3273121504900006","CompanyRegistrationCountry":"IDN"}]',GETDATE(),'System',1)
END
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'CompanyInformation' AND TABLE_SCHEMA = 'Kyc' AND COLUMN_NAME = 'IsDefault')
BEGIN


    ALTER TABLE Kyc.CompanyInformation ADD IsDefault BIT NOT NULL DEFAULT 0;
END

--------------------------------------------- update blob urls ---------------------------------------------------------------

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'USD')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/usa.svg' WHERE WalletCode = 'USD';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'BRL')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/BRL.svg' WHERE WalletCode = 'BRL';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'ETH')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/ETH.svg' WHERE WalletCode = 'ETH';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'USDT')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/usdtclr.svg' WHERE WalletCode = 'USDT';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'MYRC')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/MYRC.svg' WHERE WalletCode = 'MYRC';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'BTC')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/BTC.svg' WHERE WalletCode = 'BTC';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'GBP')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/briton.svg' WHERE WalletCode = 'GBP';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'CHF')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/switzerland.svg' WHERE WalletCode = 'CHF';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'EUR')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/euro.svg' WHERE WalletCode = 'EUR';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'XSGD')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/XSGD.svg' WHERE WalletCode = 'XSGD';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'IDR')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/indonesia - Icon.svg' WHERE WalletCode = 'IDR';
END

IF EXISTS (SELECT 1 FROM Master.WalletConfigurations WHERE WalletCode = 'USDC')
BEGIN
    UPDATE Master.WalletConfigurations SET Logo = 'https://rapidzstoragespacetst.blob.core.windows.net/images/usdc-coin.svg' WHERE WalletCode = 'USDC';
END

----------------------------------------------- templates update ------------------------------------------------------
IF EXISTS (
    SELECT 1
    FROM Common.Template
    WHERE Code = 'WithdrawlFiatEmailTemplate'
      AND ScreenName = 'WithdrawFiat'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><style type="text/css">body,p,td{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px" cellpadding="0" cellspacing="0"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px"><img src="https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg" alt="Logo" style="max-width:150px;height:auto"></td></tr><tr><td><table style="padding-top:28px"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">Dear {{CustomerName}}</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">{{#if IsSubmitted}} Your request for fiat withdrawal has been submitted successfully. {{/if}} {{#if IsApproved}} Your request for fiat withdrawal has been approved. {{/if}} {{#if IsPending}} Your request for fiat withdrawal is currently being processed. {{/if}} {{#if IsRejected}} We regret to inform you that your fiat withdrawal request has not been approved.<p style="color:#555e67;font-size:16px;font-weight:400">The funds have been returned to your account.{{/if}}</p></td></tr><tr><td style="padding-top:26px"><table style="border-radius:5px;border:1px solid #e5ecf2;background:#f4f7fa;height:100%;width:100%;padding:12px"><tbody><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Coin:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Coin}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Network:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Network}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Requested Amount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{RequestedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Fee:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Fee}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">ReceivedAmount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{ReceivedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Date & Time:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Date}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Beneficiary Name:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Beneficiary}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">IBAN/Account No:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{BeneficiaryAccount}}</p></td></tr></tbody></table></td></tr><tr><td style="text-align:center;padding-top:36px"><a href="{{callbackurl}}" style="padding:10px 30px;background-color:#00c9ff;color:#000;font-size:16px;font-weight:600;border-radius:5px;text-decoration:none">Login</a></td></tr></tbody></table></td></tr></tbody></table></body></html>'
    WHERE Code = 'WithdrawlFiatEmailTemplate'
      AND ScreenName = 'WithdrawFiat';
END


IF EXISTS (
    SELECT 1
    FROM Common.Template
    WHERE Code = 'Banks'
      AND ScreenName = 'Banks'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><style type="text/css">body,p,td{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px" cellpadding="0" cellspacing="0"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px"><img src="https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg" alt="Logo" style="max-height:50px"></td></tr><tr><td><table style="padding-top:28px"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">Dear {{CustomerName}}</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">{{#if IsCreated}}We are pleased to inform you that your bank account with {{Bank Name}} with {{Currency}} has been successfully created. Welcome to our banking family!{{/if}} {{#if IsApproved}}We are pleased to inform you that your bank account with {{Bank Name}} with {{Currency}} has been successfully Approved.{{/if}}</td></tr><tr><td style="font-size:20px;font-weight:500;padding:4px 28px 8px 0">Your Bank Account Has Been Successfully {{State}}!</td></tr><tr><td style="color:#000;font-size:16px;font-weight:500;padding:20px 28px 0 0">Best regards,</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">The Arthapay Team</td></tr></tbody></table></td></tr></tbody></table></body></html>'
    WHERE Code = 'Banks'
      AND ScreenName = 'Banks';
END


IF EXISTS (
    SELECT 1
    FROM Common.Template
    WHERE Code = 'DepositFiatEmailTemplate'
      AND ScreenName = 'DepositFiat'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><style type="text/css">body,p,td{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px" cellpadding="0" cellspacing="0"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px"><img src="https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg" alt="Rapidz Logo" style="max-width:200px;height:auto"></td></tr><tr><td><table style="padding-top:28px"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">Dear {{CustomerName}}</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">{{#if IsSubmitted}} Your request for a fiat deposit has been submitted successfully. {{/if}} {{#if IsApproved}} Your request for a fiat deposit has been approved and has been credited to your account. {{/if}} {{#if IsPending}}Your request for a fiat deposit is currently being processed. {{/if}} {{#if IsRejected}}We regret to inform you that your request for a fiat deposit has been rejected.{{/if}}</td></tr><tr><td style="padding-top:26px"><table style="border-radius:5px;border:1px solid #e5ecf2;background:#f4f7fa;height:100%;width:100%;padding:12px"><tbody><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Coin:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Coin}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">DepositedAmount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{DepositedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Fee:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Fee}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">ReceivedAmount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{ReceivedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Date & Time:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Date}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Sender Name:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Sender}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">IBAN/Account No:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Address}}</p></td></tr></tbody></table></td></tr><tr><td style="text-align:center;padding-top:36px"><a href="{{callbackurl}}" style="padding:10px 30px;background-color:#00c9ff;color:#000;font-size:16px;font-weight:600;border-radius:5px;text-decoration:none">Login</a></td></tr></tbody></table></td></tr></tbody></table></body></html>'
    WHERE Code = 'DepositFiatEmailTemplate'
      AND ScreenName = 'DepositFiat';
END

IF EXISTS (
    SELECT 1
    FROM Common.Template
    WHERE Code = 'DepositCryptoEmailTemplate'
      AND ScreenName = 'DepositCrypto'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><style type="text/css">body,p,td{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px" cellpadding="0" cellspacing="0"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px"><img src="https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg" alt="Logo" style="max-height:40px"></td></tr><tr><td><table style="padding-top:28px"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">Dear {{CustomerName}}</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">{{#if IsSubmitted}} Your request for a crypto deposit has been submitted successfully. {{/if}} {{#if IsApproved}}Your request for a crypto deposit has been approved and successfully added to your account. {{/if}} {{#if IsPending}} Your request for a crypto deposit is currently being processed. {{/if}} {{#if IsRejected}}<br>We regret to inform you that your request for a crypto deposit has been rejected.{{/if}}</td></tr><tr><td style="padding-top:26px"><table style="border-radius:5px;border:1px solid #e5ecf2;background:#f4f7fa;height:100%;width:100%;padding:12px"><tbody><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Coin:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Coin}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Network:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Network}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">DepositedAmount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{DepositedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Fee:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Fee}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">ReceivedAmount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{ReceivedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Date & Time:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Date}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Sender Address:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Address}}</p></td></tr></tbody></table></td></tr></tbody></table></td></tr></tbody></table></body></html>' WHERE Code = 'DepositCryptoEmailTemplate' AND ScreenName = 'DepositCrypto';
END


IF EXISTS (
    SELECT 1
    FROM Common.Template
    WHERE Code = 'WithdrawlCryptoEmailTemplate'
      AND ScreenName = 'WithdrawCrypto'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><style type="text/css">body,p,td{font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:600px;background-color:#c3c4c60a;padding:30px 40px" cellpadding="0" cellspacing="0"><tbody><tr><td style="text-align:center;padding-bottom:14px"><img src="https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg" alt="Logo" style="max-height:40px"></td></tr><tr><td><table style="padding-top:28px"><tbody><tr><td style="color:#000;font-size:20px;font-weight:600;padding-bottom:14px">Dear {{CustomerName}}</td></tr><tr><td style="color:#555e67;font-size:16px;font-weight:400">{{#if IsSubmitted}} Your request for a crypto withdrawal has been submitted successfully. {{/if}} {{#if IsApproved}} Your request for a crypto withdrawal has been approved. {{/if}} {{#if IsPending}} Your request for crypto withdrawal is currently being processed. {{/if}} {{#if IsRejected}} Your crypto withdrawal request cannot be processed due to our compliance and AML policy. The funds have been returned to your account.{{/if}}</td></tr><tr><td style="padding-top:26px"><table style="border-radius:5px;border:1px solid #e5ecf2;background:#f4f7fa;height:100%;width:100%;padding:12px"><tbody><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Coin:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Coin}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Network:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Network}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Requested Amount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{RequestedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Fee:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Fee}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">ReceivedAmount:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{ReceivedAmount}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Date & Time:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{Date}}</p></td></tr><tr><td style="padding:8px 20px"><p style="margin:0;color:#000;font-size:18px;font-weight:600;line-height:21px">Destination Address:</p></td><td style="padding:8px 20px"><p style="margin:0;color:#555e67;font-size:16px;font-weight:400;line-height:21px">{{DestinationAddress}}</p></td></tr></tbody></table></td></tr><tr><td style="text-align:center;padding-top:36px"><a href="{{callbackurl}}" style="padding:10px 30px;background-color:#00c9ff;color:#000;font-size:16px;font-weight:600;border-radius:5px;text-decoration:none">Login</a></td></tr></tbody></table></td></tr></tbody></table></body></html>' WHERE Code = 'WithdrawlCryptoEmailTemplate' AND ScreenName = 'WithdrawCrypto';
END


IF NOT EXISTS (SELECT 1 FROM [Common].[Template] WHERE [Type] = 'Payment Link Download Template' AND [AppName] = 'Payment Link Download Template')
BEGIN
    INSERT INTO [Common].[Template] (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName) 
    VALUES (NEWID(), 'Payment Link Download Template', 'Payment Link Download', '  <!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=Lato:ital,wght@0,100;0,300;0,400;0,700;0,900;1,100;1,300;1,400;1,700;1,900&display=swap" rel="stylesheet"><style type="text/css">body{font-size:16px;padding:16px;font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto;color:#fff}th{text-align:left}.items-table th{padding:16px;font-size:14px;font-weight:600}.items-table td{padding:12px 16px;font-size:14px;font-weight:400}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:706px" cellpadding="0" cellspacing="0"><tbody><tr><td><p style="font-size:30px;font-weight:500;color:#000;margin:4px 0">{{DisplayAmount}} {{Currency}}</p><p style="font-size:16px;font-weight:400;color:#000;margin:0 0 4px 0"></p><p style="font-size:16px;font-weight:400;color:#000;margin:0"></p></td><td style="text-align:end"><p style="font-size:18px;font-weight:600;color:#000;margin:0 0 8px 0"></p><p style="font-size:14px;font-weight:400;color:#000;margin:0"></p><p style="font-size:14px;font-weight:400;color:#000">Order ID : {{OrderId}}</p><p style="font-size:14px;font-weight:400;color:#000">{{PaymentType}} : {{InvoiceNumber}}</p><p style="font-size:14px;font-weight:400;color:#000">Due Date : {{RenderDueDate}}</p></td></tr><tr><td colspan="2"><div style="border-radius:2px;border:1px solid rgba(216,244,246,.09);background:rgba(56,57,59,.04);padding:0 136px;margin-top:20px"><table style="width:100%" cellspacing="0"><tr><td style="text-align:center;padding:20px 0"><h1 style="font-size:18px;font-weight:600;color:#000">({{Currency}})</h1><img src="{{QRCodeUrl}}" style="display:inline-block!important;width:152px;margin:0 auto" alt=""><p style="color:#000;font-size:14px;font-weight:400;margin-bottom:6px;margin-top:12px"></p><div><p style="margin:0;color:#bd9529;font-size:12px;font-weight:500" id="copyStatic"></p><p style="font-size:14px;font-weight:400;color:#000;margin-top:20px"><strong style="font-weight:700;color:#000">Note :</strong>Please double-check all details, including the selected currency before Payment. Incorrect information may result in a loss of funds.</p><div><p style="color:#000;font-family:Lato;font-size:14px;font-weight:600;margin-bottom:6px">Payment Link</p><p style="margin:0;color:#bd9529;font-size:16px;font-weight:500;display:inline-block!important" id="copyPaymentLink">{{PaymentLink}}</p></div></div></td></tr></table></div></td></tr></tbody></table></body></html>',1,'Payment Link Download Template','Payment Link Download Template','Payment Invoice')
END
GO