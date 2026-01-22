IF EXISTS (SELECT 1 FROM Master.Products WHERE AppName = 'Banks')
BEGIN
    UPDATE  Master.Products SET PayeeAccountTypes = '1st Party' WHERE AppName = 'Banks';
END


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master'AND TABLE_NAME = 'Products'AND COLUMN_NAME = 'PayeeAccountTypes')
BEGIN
    ALTER TABLE master.Products
    ADD [PayeeAccountTypes] NVARCHAR(100) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master'AND TABLE_NAME = 'Products'AND COLUMN_NAME = 'RecipientAdditionalRequirements')
BEGIN
    ALTER TABLE master.Products
    ADD [RecipientAdditionalRequirements] NVARCHAR(200) NULL;
END
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Master'AND TABLE_NAME = 'Products'AND COLUMN_NAME = 'TransactionAdditionalFields')
BEGIN
    ALTER TABLE master.Products
    ADD [TransactionAdditionalFields] NVARCHAR(200) NULL;
END

IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'ActionBehaviors')  --for arthapay(Automatic) for mlm (Manual)
BEGIN
    INSERT INTO [Common].[TenantConfigurations] 
        (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'ActionBehaviors', '{"ReferenceBehaviors": {"ReferenceCodeGeneration": "Automatic"}}', GETDATE(), 'System', 1)
END
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common'AND TABLE_NAME = 'PayeeAccounts'AND COLUMN_NAME = 'Relation')
BEGIN
    ALTER TABLE master.Products
    ADD [Relation] NVARCHAR(50) NULL;
END



IF NOT EXISTS (SELECT 1 FROM Common.JsonList where name='Payees')
BEGIN
    INSERT INTO Common.JsonList (
	    Id,
        ModuleName,
        ScreenName,
        Code,
        Name,
        JsonData,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        Status
    )
    VALUES (
	    NEWID(),
        'Payees',
        'Payees',
        'Relationships',
        'Relationships',
        '{"Individual":[{"Name":"Parents","Code":"01"},{"Name":"Siblings","Code":"02"},{"Name":"Other Relatives","Code":"03"},{"Name":"Vendor","Code":"04"},{"Name":"Supplier","Code":"05"},{"Name":"Employee","Code":"06"},{"Name":"Spouse","Code":"07"},{"Name":"Friends","Code":"08"},{"Name":"Employer","Code":"09"},{"Name":"Child","Code":"10"},{"Name":"Self","Code":"11"},{"Name":"Business Partner","Code":"12"},{"Name":"Agent","Code":"13"},{"Name":"Creditor","Code":"14"},{"Name":"Others","Code":"99"}],"Business":[{"Name":"Vendor","Code":"04"},{"Name":"Supplier","Code":"05"},{"Name":"Business Partner","Code":"12"},{"Name":"Agent","Code":"13"},{"Name":"Self","Code":"11"}]}',
        GETDATE(),
        'System',
        NULL,
        'System',
        1
    )
END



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

IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'ArthaPayConfiguration')
BEGIN
    UPDATE Common.TenantConfigurations
    SET ValueorJson = '[
  {
    "Name": "DarkThemeLogo",
    "Url": "https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-white.svg"
  },
  {
    "Name": "LightThemeLogo",
    "Url": "https://rapidzstoragespacetst.blob.core.windows.net/images/rapidz-dark.svg"
  },
  {
    "Name": "DocumentFavicon",
    "Url": "https://devdottstoragespace.blob.core.windows.net/arthaimages/artha_fav.png"
  }
]'
    WHERE Name = 'ArthaPayConfiguration';
END


IF EXISTS (
    SELECT 1 
    FROM Common.TenantConfigurations 
    WHERE Name = 'Sum Sub'
      AND ISNULL(ValueorJson, '') <> '{
  "kyb": "basic-kyb-level-rm-dev",
  "kyc": "basic-kyc-level-dev-rm"
}'
)
BEGIN
    UPDATE Common.TenantConfigurations
    SET ValueorJson = '{
  "kyb": "basic-kyb-level-rm-dev",
  "kyc": "basic-kyc-level-dev-rm"
}'
    WHERE Name = 'Sum Sub';
END




IF NOT EXISTS (

    SELECT 1

    FROM common.statechange

    WHERE Type = 'Payout Fiat'  and FromState='Submitted' 

)

BEGIN

    INSERT INTO common.statechange (

        Id,

        Type,

        FromState,

        ToStates,

        Status  )

    VALUES (

        NEWID(),          -- or your specific Id

        'Payout Fiat',

        'Submitted',

        'Pending,Rejected',

        1

    )

END
 
 
IF NOT EXISTS (

    SELECT 1

    FROM common.statechange

    WHERE Type = 'Payout Fiat'  and FromState='Pending' 

)

BEGIN

    INSERT INTO common.statechange (

        Id,

        Type,

        FromState,

        ToStates,

        Status  )

    VALUES (

        NEWID(),          -- or your specific Id

        'Payout Fiat',

        'Pending',

        'Approved,Rejected',

        1

    )

END
 
 
 IF NOT EXISTS (
    SELECT 1
    FROM common.statechange
    WHERE Type = 'Payout Crypto'  and FromState='Submitted' 
)
BEGIN
    INSERT INTO common.statechange (
        Id,
        Type,
        FromState,
        ToStates,
        Status  )
    VALUES (
        NEWID(),          -- or your specific Id
        'Payout Crypto',
        'Submitted',
        'Pending,Rejected',
        1
    )
END
 
 
IF NOT EXISTS (
    SELECT 1
    FROM common.statechange
    WHERE Type = 'Payout Crypto'  and FromState='Pending' 
)
BEGIN
    INSERT INTO common.statechange (
        Id,
        Type,
        FromState,
        ToStates,
        Status  )
    VALUES (
        NEWID(),          -- or your specific Id
        'Payout Crypto',
        'Pending',
        'Approved,Rejected',
        1
    )
END
 


 
IF NOT EXISTS (SELECT * FROM [Common].[TenantConfigurations] WHERE Name = 'MembershipSettings' )
BEGIN
    INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, CreatedBy, Status) 
    VALUES (NEWID(), 'MembershipSettings', '{ "HideMembership": false}', GETDATE(), 'System', 1)
END

