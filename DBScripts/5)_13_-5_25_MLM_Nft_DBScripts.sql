IF NOT EXISTS (
    SELECT CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) AS TABLENAME
    FROM INFORMATION_SCHEMA.TABLES
    WHERE CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) = 'Common.Minting'
)
BEGIN
    CREATE TABLE [Common].[Minting](
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [Name] NVARCHAR(100) NULL,
        [Description] NVARCHAR(256) NULL,
        [MetadataURI] NVARCHAR(256) NULL,
        [Image] NVARCHAR(256) NULL,
        [CustomerId] UNIQUEIDENTIFIER NULL,
        [CreatedDate] DATETIME2(2) NULL,
        [Hash] NVARCHAR(256) NULL,
        [FromAddress] NVARCHAR(256) NULL,
        [ToAddress] NVARCHAR(256) NULL,
        CONSTRAINT [PK_Minting_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_Minting_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Member].[Customer]([Id])
    )
END
GO
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Minting' AND COLUMN_NAME = 'Description')
BEGIN
    ALTER TABLE [Common].[Minting] ALTER COLUMN [Description] NVARCHAR(MAX) NOT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'CurrentOwner' AND Object_ID = OBJECT_ID(N'Common.Minting'))
BEGIN
    ALTER TABLE [Common].[Minting] ADD CurrentOwner NVARCHAR(256) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'Creator' AND Object_ID = OBJECT_ID(N'Common.Minting'))
BEGIN
    ALTER TABLE [Common].[Minting] ADD Creator NVARCHAR(256) NULL;
END
GO

----------------------------------------------------------Nps Bonuses Script-------------------------------------------------

IF NOT EXISTS (SELECT * FROM Configuration.NetworkConfiguration WHERE Name = 'NPS')
BEGIN
    INSERT INTO Configuration.NetworkConfiguration VALUES (NEWID(), 'NPS', 6, 5, 14, 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.BonusConfig BC JOIN Configuration.NetworkConfiguration NC ON BC.NetworkId = NC.Id WHERE NC.Name = 'NPS' AND BC.Code = 'NPS-Bonus')
BEGIN
    INSERT INTO Configuration.BonusConfig (Id, NetworkId, Name, Code, Method, IsCommonForAllCycle, RecOrder)
    VALUES (NEWID(), (SELECT Id FROM Configuration.NetworkConfiguration WHERE Name = 'NPS'), 'NPS-Bonus', 'NPS-Bonus', 'PackagePurchase, CycleEngine', 0, 1)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 1 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 1, 1, 1, 3, 40, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 2 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 2, 1, 1, 3, 80, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 3 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 3, 1, 1, 3, 130, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 4 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 4, 1, 1, 3, 300, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 5 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 5, 1, 1, 3, 450, 'Valuewithdivide', 3)
END

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 6 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 6, 1, 1, 3, 800, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 7 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 7, 1, 1, 3, 2700, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 8 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 8, 1, 1, 3, 6500, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 9 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 9, 1, 1, 3, 14000, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 10 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 10, 1, 1, 3, 25000, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT 1 FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus') AND Cycle = 11 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail
    (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 11, 1, 1, 3, 60000, 'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT * FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus')
 AND Cycle = 12 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
Insert into Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident) values (NewId(), (Select Id from Configuration.BonusConfig where Code = 'NPS-Bonus'), 12,1,1,3,140000,'Valuewithdivide', 3)
END
GO

 IF NOT EXISTS (SELECT * FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus')
 AND Cycle = 13 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
Insert into Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident) values (NewId(), (Select Id from Configuration.BonusConfig where Code = 'NPS-Bonus'), 13,1,1,3,250000,'Valuewithdivide', 3)
END
GO

IF NOT EXISTS (SELECT * FROM Configuration.Detail WHERE BonusConfigId = (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus')
 AND Cycle = 14 AND [Level] = 1 AND [From] = 1 AND [To] = 3)
BEGIN
    INSERT INTO Configuration.Detail (Id, BonusConfigId, Cycle, [Level], [From], [To], Bonus, BonusType, Divident)
    VALUES (NEWID(), (SELECT Id FROM Configuration.BonusConfig WHERE Code = 'NPS-Bonus'), 14, 1, 1, 3, 500000, 'Valuewithdivide', 3)
END
GO

IF EXISTS (SELECT 1 FROM [Common].[JsonList] WHERE Code = 'Bonus Types')
BEGIN
    UPDATE [Common].[JsonList]
    SET JsonData = '{"Bonus Types":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Level Bonus","Code":"Level Bonus","Recorder":2},{"Name":"Group Bonus","Code":"GDB","Recorder":3},{"Name":"Consumer Bonus","Code":"Consumer Bonus","Recorder":4},{"Name":"Dividend bonus","Code":"Dividend bonus","Recorder":5},{"Name":"NPS bonus","Code":"NPS bonus","Recorder":6}]}'
    WHERE Code = 'Bonus Types'
END
GO

-------------------------------------------------Role Permissions----------------------------------


if exists(select * from Security.RolePermission WHERE RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin') and FeatureName='Customers' and ScreenName='Customers' and Permissionkey='Admin_Customers')
begin
update [Security].[RolePermission] set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC","IsEnabled":true,"Icon":"verifykyc"},{"Name":"Affiliate","IsEnabled":true,"Icon":"affiliate"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Create Case","IsEnabled":false,"Icon":"createcases"},{"Name":"Mint Nft","IsEnabled":false,"Icon":"mintnft"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Network","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Genealogy","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Bonus","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"NFT","IsEnabled":false,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'  where RoleId = (SELECT Id FROM Security.Role WHERE Role = 'AS' AND AppName = 'Admin')and FeatureName='Customers' and ScreenName='Customers' and Permissionkey='Admin_Customers'; 
END
GO

