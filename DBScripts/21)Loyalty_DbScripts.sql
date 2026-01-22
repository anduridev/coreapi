-------------------------Loyalty----------------------

alter table Common.Commissions add RewardMultiplier DECIMAL(5, 2) NULL
 
alter table Common.Commissions add XP int NULL
 
update Common.Commissions set RewardMultiplier='1', XP='0'where MembershipType ='Free'
update Common.Commissions set RewardMultiplier='1.25', XP='5000'where MembershipType ='Baic'
update Common.Commissions set RewardMultiplier='1.5', XP='10000'where MembershipType ='Premium'
update Common.Commissions set RewardMultiplier='1.75', XP='15000'where MembershipType ='VIP'

EXEC sp_rename 'Loyalty.Rules.AwardedXP', 'AwardedTierPoints', 'COLUMN';

EXEC sp_rename 'Loyalty.Quests.RewardXP', 'RewardTierPoints', 'COLUMN';


IF NOT EXISTS (SELECT * FROM common.tenantconfigurations WHERE Name = 'LoyaltyApp')
BEGIN
    INSERT INTO common.tenantconfigurations(Id, Name, ValueorJson, CreatedDate, CreatedBy, Status)
    VALUES
    (
        NEWID(),
        'LoyaltyApp',
        '[{"Name": "LoyaltyApp", "Enable": true}]',
        GETDATE(),
        'System',
        1
    )
END

IF NOT EXISTS (SELECT * FROM common.tenantconfigurations WHERE Name = 'LoyaltyProgram')
BEGIN
    INSERT INTO common.tenantconfigurations(Id, Name, ValueorJson, CreatedDate, CreatedBy, Status)
    VALUES
    (
        NEWID(),
        'LoyaltyProgram',
        '{"LoyaltyProgram": {"Enabled": true,"Currencies": ["USDT","XP"]}}',
        GETDATE(),
        'System',
        1
    )
END


IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Loyalty')
BEGIN
    EXEC('CREATE SCHEMA Loyalty');
END
GO

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Tiers]')
BEGIN
   CREATE TABLE [Loyalty].[Tiers](
       [Id] uniqueidentifier  NOT NULL, 
	   [Name] NVARCHAR(100) NOT NULL,
       [MinXP] BIGINT NOT NULL,
	   [RewardMultiplier] DECIMAL(5, 2) NOT NULL DEFAULT 1.0,
       [BenefitsDescription] NVARCHAR(1000) NULL,
       [IconUrl] NVARCHAR(256) NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_Tiers_Id] PRIMARY KEY CLUSTERED ([Id] ASC)) ON [PRIMARY]
END
GO

select * from [Loyalty].[Tiers]

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Accounts]')
BEGIN
   CREATE TABLE [Loyalty].[Accounts](
       [Id] uniqueidentifier  NOT NULL, 
	   [CustomerId] UNIQUEIDENTIFIER NOT NULL,
       [ExperiencePoints] BIGINT NOT NULL DEFAULT 0,
       [TierId] UNIQUEIDENTIFIER NOT NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_Accounts_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_LoyaltyAccounts_Customer] FOREIGN KEY (CustomerId) REFERENCES Member.Customer(Id),
	   CONSTRAINT [FK_LoyaltyAccounts_Tier] FOREIGN KEY (TierId) REFERENCES [Loyalty].[Tiers](Id)) ON [PRIMARY]
END
GO

select * from [Member].[Customer]

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Wallets]')
BEGIN
   CREATE TABLE [Loyalty].[Wallets](
       [Id] uniqueidentifier  NOT NULL, 
	   [AccountId] UNIQUEIDENTIFIER NOT NULL,
       [CurrencyCode] NVARCHAR(20) NOT NULL,
       [Balance] DECIMAL(18, 8) NOT NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_Wallets_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_LoyaltyWallets_Account] FOREIGN KEY (AccountId) REFERENCES [Loyalty].[Accounts](Id)) ON [PRIMARY]
END
GO

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Rules]')
BEGIN
   CREATE TABLE [Loyalty].[Rules](
       [Id] uniqueidentifier  NOT NULL, 
       [FinanceTxType] NVARCHAR(255) NOT NULL,
       [RewardCurrencyCode] NVARCHAR(255) NOT NULL,--USDT
	   [RewardPercentage] DECIMAL(5, 2) NULL, --
	   [FixedReward] DECIMAL(18, 8) NULL, --Null
       [AwardedXP] BIGINT NOT NULL DEFAULT 0,
       [IsActive] BIT NOT NULL DEFAULT 1,
       [Description] NVARCHAR(1000) NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
	   CONSTRAINT [PK_Rules_Id] PRIMARY KEY CLUSTERED ([Id] ASC)) ON [PRIMARY]
END
GO


ALTER TABLE [Loyalty].[Rules]
ADD AwardMysteryBox BIT NOT NULL DEFAULT 0;
GO
 
ALTER TABLE [Loyalty].[Rules]
ADD CompletesQuestId UNIQUEIDENTIFIER NULL;
GO




IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Ledger]')
BEGIN
   CREATE TABLE [Loyalty].[Ledger](
       [Id] uniqueidentifier  NOT NULL,
	   [AccountId] UNIQUEIDENTIFIER NOT NULL,
	   [TransactionId] UNIQUEIDENTIFIER NOT NULL,
	   [SourceId] UNIQUEIDENTIFIER NOT NULL,
       [CurrencyCode] NVARCHAR(20) NOT NULL,
       [Amount] DECIMAL(18, 8) NOT NULL,
       [Source] NVARCHAR(255) NOT NULL,
	   [Description] NVARCHAR(1000) NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_Ledger_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_LoyaltyLedger_Account] FOREIGN KEY (AccountId) REFERENCES [Loyalty].[Accounts](Id),
	   CONSTRAINT [FK_LoyaltyLedger_Transaction] FOREIGN KEY (TransactionId) REFERENCES [Finance].[Transaction](Id)
       )
END
GO

---delete foreign key relation [Loyalty].[Rules](Id)) in [Loyalty].[Ledger] table
ALTER TABLE [Loyalty].[Ledger]
DROP CONSTRAINT [FK_LoyaltyLedger_Rules];

----Change [RuleId] to SourceId
EXEC sp_rename 'Loyalty.Ledger.RuleId', 'SourceId', 'COLUMN';


-- Step 1: Add as nullable
ALTER TABLE [Loyalty].[Ledger]
ADD SourceType NVARCHAR(255) NULL;

-- Step 2: Update existing rows
UPDATE [Loyalty].[Ledger]
SET SourceType = 'System'; -- or your desired default

-- Step 3: Alter to NOT NULL
ALTER TABLE [Loyalty].[Ledger]
ALTER COLUMN SourceType NVARCHAR(255) NOT NULL;

alter table [Loyalty].[Ledger] add TriggerEvent NVARCHAR(255) NULL

alter table [Loyalty].[Ledger] add Status NVARCHAR(50) NOT NULL




IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Achievements]')
BEGIN
   CREATE TABLE [Loyalty].[Achievements](
       [Id] uniqueidentifier  NOT NULL, 
	   [Name] NVARCHAR(100) NOT NULL, 
	   [TriggerEvent] NVARCHAR(255) NOT NULL,
       [AwardedXP] BIGINT NOT NULL DEFAULT 0,
       [IconUrl] NVARCHAR(MAX) NULL,
	   [Description] NVARCHAR(1000) NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_Achievements_Id] PRIMARY KEY CLUSTERED ([Id] ASC)) ON [PRIMARY]
END
GO

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[UserAchievements]')
BEGIN
   CREATE TABLE [Loyalty].[UserAchievements](
       [Id] uniqueidentifier  NOT NULL, 
	   [CustomerId] UNIQUEIDENTIFIER NOT NULL,
	   [AchievementId] UNIQUEIDENTIFIER NOT NULL,
       [UnlockedAt] DATETIME2 NOT NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_UserAchievements_Id] PRIMARY KEY CLUSTERED ([Id] ASC),	
	   CONSTRAINT [FK_UserAchievements_Customer] FOREIGN KEY (CustomerId) REFERENCES Member.Customer(Id),
	   CONSTRAINT [FK_UserAchievements_Achievement] FOREIGN KEY (AchievementId) REFERENCES [Loyalty].[Achievements](Id),
	   CONSTRAINT [UQ_UserAchievements_CustomerAchievement] UNIQUE (CustomerId, AchievementId)) ON [PRIMARY]
END
GO



IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[Quests]')
BEGIN
   CREATE TABLE [Loyalty].[Quests](
       [Id] uniqueidentifier  NOT NULL, 
	   [Name] NVARCHAR(100) NOT NULL,
	   [Description] NVARCHAR(1000) NULL,
       [IsActive] BIT NOT NULL DEFAULT 1,
       [RewardXP] BIGINT NOT NULL,
       [RewardCurrencyCode] NVARCHAR(20) NULL,
       [RewardAmount] DECIMAL(18, 8) NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_Quests_Id] PRIMARY KEY CLUSTERED ([Id] ASC)) ON [PRIMARY]
END
GO


--Adding the two columns in [Loyalty].[Quests] Table---

ALTER TABLE Loyalty.Quests
ADD MysteryBoxRewardId UNIQUEIDENTIFIER NULL,
    MysteryBoxRewardName NVARCHAR(255) NULL;




IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[QuestSteps]')
BEGIN
   CREATE TABLE [Loyalty].[QuestSteps](
       [Id] uniqueidentifier  NOT NULL, 
       [QuestId] uniqueidentifier NOT NULL,
	   [Description] NVARCHAR(1000) NULL,
       [TriggerEvent] NVARCHAR(255) NOT NULL,
       [TargetCount] INT NOT NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_QuestSteps_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_QuestSteps_Quest] FOREIGN KEY (QuestId) REFERENCES [Loyalty].[Quests](Id) ON DELETE CASCADE) ON [PRIMARY]
END
GO

IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[UserQuestProgress]')
BEGIN
   CREATE TABLE [Loyalty].[UserQuestProgress](
       [Id] uniqueidentifier  NOT NULL, 
       [AccountId] uniqueidentifier NOT NULL,
	   [QuestStepId] uniqueidentifier NOT NULL,
       [CurrentCount] INT NOT NULL DEFAULT 0,
       [IsCompleted] BIT NOT NULL DEFAULT 0,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_UserQuestProgress_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_UserQuestProgress_Account] FOREIGN KEY (AccountId) REFERENCES [Loyalty].[Accounts](Id),
       CONSTRAINT [FK_UserQuestProgress_Step] FOREIGN KEY (QuestStepId) REFERENCES [Loyalty].[QuestSteps](Id) ON DELETE CASCADE) ON [PRIMARY]
END
GO


IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[MysteryBoxRewards]')
BEGIN
   CREATE TABLE [Loyalty].[MysteryBoxRewards](
       [Id] uniqueidentifier  NOT NULL, 
	   [Name] NVARCHAR(100) NOT NULL,
       [CurrencyCode] NVARCHAR(20) NOT NULL,
	   [MinAmount] DECIMAL(18, 8) NOT NULL,
	   [MaxAmount] DECIMAL(18, 8) NOT NULL,
	   [ProbabilityWeight] INT NOT NULL,
       [IsActive] BIT NOT NULL DEFAULT 1,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_MysteryBoxRewards_Id] PRIMARY KEY CLUSTERED ([Id] ASC)) ON [PRIMARY]
END
GO


IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME 
             FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Loyalty].[UserMysteryBoxes]')
BEGIN
   CREATE TABLE [Loyalty].[UserMysteryBoxes](
       [Id] uniqueidentifier  NOT NULL, 
	   [TransactionId] uniqueidentifier  NOT NULL, 
	   [AccountId] uniqueidentifier  NOT NULL, 
       [Status] NVARCHAR(50) NOT NULL,
       [AwardedAt] DATETIME2 NOT NULL,
       [OpenedAt] DATETIME2 NULL,
       [RewardEarned] NVARCHAR(255) NULL,
	   [CreatedBy] NVARCHAR(200) NULL,
	   [CreatedDate] Datetime2(7) NOT NULL DEFAULT GETUTCDATE(),
	   [ModifiedBy] NVARCHAR(200) NULL,
	   [ModifiedDate] Datetime2(7) NOT NULL,
       CONSTRAINT [PK_UserMysteryBoxes_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_UserMysteryBoxes_Account] FOREIGN KEY (AccountId) REFERENCES [Loyalty].[Accounts](Id),
	   CONSTRAINT [FK_UserMysteryBoxes_Transaction] FOREIGN KEY (TransactionId) REFERENCES [Finance].[Transaction](Id)) ON [PRIMARY]
END
GO


IF NOT EXISTS (SELECT 1 FROM [Loyalty].[Rules] WHERE FinanceTxType = 'CardPurchase' AND  FinanceTxType = 'Deposit' AND  FinanceTxType = 'Topup' AND FinanceTxType = 'Upgrade' And FinanceTxType = 'Consume')
BEGIN
    INSERT INTO [Loyalty].[Rules]
	(
        [Id],
        [FinanceTxType],
        [RewardCurrencyCode],
        [RewardPercentage],
        [FixedReward],
        [AwardedXP],
        [IsActive],
        [Description],
        [CreatedBy],
        [CreatedDate],
        [ModifiedBy],
        [ModifiedDate]
    )VALUES
	 (NEWID(), 'CardPurchase', 'USDT', 0.75, NULL, 300, 1, 
     'Reward rule for Card Purchases',
     'system', GETUTCDATE(), 'system', GETUTCDATE()),

    (NEWID(), 'Deposit', 'USDT', 1, NULL, 400, 1, 
     'Reward rule for Deposit transactions',
     'system', GETUTCDATE(), 'system', GETUTCDATE()),

    (NEWID(), 'Topup', 'USDT', 1.25, NULL, 500, 1, 
     'Reward rule for TopUp transactions',
     'system', GETUTCDATE(), 'system', GETUTCDATE()),

    (NEWID(), 'Upgrade', 'USDT', 0.5, NULL,1000, 1, 
     'Reward rule for Upgrades (fixed reward)',
     'system', GETUTCDATE(), 'system', GETUTCDATE()),

	 (NEWID(), 'Consume', 'USDT', 0.50, NULL, 200, 1, 
     'XP awarded for Consume transactions',
     'system', GETUTCDATE(), 'system', GETUTCDATE())

END
