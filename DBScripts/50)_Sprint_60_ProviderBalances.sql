--------------------rapidz script for provider balances--------------------------

update  Master.Products set Provider='Narvi' where name='eur' and type='pooledfiat'
IF NOT EXISTS (SELECT 1 FROM Master.ProviderBalances WHERE ModuleName = 'Cards' AND ProviderName = 'Rain')
BEGIN
    INSERT INTO Master.ProviderBalances(Id, ModuleName, ProviderName, ProviderBalance, DBBalance,ProviderBalanceDetails, DBBalanceDetails, LastFetchedAt)
    VALUES(NEWID(), 'Cards', 'Rain', 0, 0, '[]', '[]', GETUTCDATE());
END


 IF NOT EXISTS ( SELECT 1 FROM Master.ProviderBalances WHERE ModuleName = 'Wallets' AND ProviderName='Narvi')
BEGIN
    INSERT INTO Master.ProviderBalances(  Id,ModuleName,ProviderName,ProviderBalance,DBBalance,ProviderBalanceDetails,DBBalanceDetails,LastFetchedAt )
    VALUES (NEWID(),'Wallets','Narvi', 0,0,  N'[]', N'[]', GETUTCDATE());

END


IF NOT EXISTS (SELECT 1 FROM Security.RolePermission  WHERE AppName='Admin' and FeatureName = 'Provider Balances' AND ScreenName = 'Provider Balances')
BEGIN
    INSERT INTO Security.RolePermission 
    (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, [Permissions], [Permissionkey], Status, RecOrder, CreatedDate, CreatedBy,Path,ClassName,IsAnalytics,IsEnableHelpLink,HelpLinkURL)
    VALUES (NEWID(), (select id from Security.Role where Role='Admin'), 
        'Admin', 
        'Provider Balances', 
        'Provider Balances', 
        1, 
        '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"Exchange","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":false,"Icon":""}]},{"Name":"Banks","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":false,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":false,"Icon":""}]}]}', 
        'Admin_ProviderBalances', 
        1, 
        23, 
        GETUTCDATE(), 
        'System',
		'/providerbalances',
		'icon ProviderBalances-icon',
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
        ProviderName VARCHAR(100) NULL,   -- Fireblocks, Kraken, OpenPayd, Raincards, Easylink
        -- Main balance
        ProviderBalance DECIMAL(36, 18) NOT NULL,      -- In USD
        -- DB Main balance
        DBBalance DECIMAL(36, 18) NOT NULL,      -- In USD
        -- Raw JSON from provider
        ProviderBalanceDetails NVARCHAR(4000) NULL,
        -- Raw JSON from databse
        DBBalanceDetails NVARCHAR(4000) NULL,
        -- Timestamps
        LastFetchedAt DATETIME NOT NULL,
        CONSTRAINT [PK_ProviderBalances_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END