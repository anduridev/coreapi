

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE name = 'ReferralCustomerId'
      AND object_id = OBJECT_ID('Finance.[Transaction]')
)
BEGIN
    ALTER TABLE Finance.[Transaction]
    ADD ReferralCustomerId UNIQUEIDENTIFIER NULL;
END;

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE name = 'ReferralTransactionAmount'
      AND object_id = OBJECT_ID('Finance.[Transaction]')
)
BEGIN
    ALTER TABLE Finance.[Transaction]
    ADD ReferralTransactionAmount Decimal(32,8) NULL;
END;



IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Configuration].[Account]')
BEGIN
   CREATE TABLE [Configuration].[Account](
       [Id] [uniqueidentifier] NOT NULL,
	[AccountName] [nvarchar](50) NOT NULL,
	[ShortName] [nvarchar](50) NULL,
	[Type] [nvarchar](50) NULL,
	[IsEscrow] [bit] NULL,
	[Status] [int] NOT NULL,
	[IsWithdrawalAccount] [bit] NOT NULL,
	[RecOrder] [int] NULL,
       CONSTRAINT [PK_Account_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
       )
END



IF NOT EXISTS(SELECT CONCAT(TABLE_SCHEMA,'.',TABLE_NAME) AS TABLENAME FROM INFORMATION_SCHEMA.TABLES 
             WHERE CONCAT(TABLE_SCHEMA,'.',TABLE_NAME)='[Configuration].[AccountWallet]')
BEGIN
   CREATE TABLE [Configuration].[AccountWallet](
    [Id] [uniqueidentifier] NOT NULL,
	[AccountId] [uniqueidentifier] NOT NULL,
	[Amount] [decimal](17, 8) NULL,
	[Credit] [decimal](17, 8) NULL,
	[Debit] [decimal](17, 8) NULL,
	[Status] [int] NOT NULL,
	[WalletAddress] [nvarchar](100) NULL,
       CONSTRAINT [PK_AccountWallet_Id] PRIMARY KEY CLUSTERED ([Id] ASC),
	   CONSTRAINT [FK_Account_AccountWallet] FOREIGN KEY (AccountId) REFERENCES [Configuration].[Account] ([Id])
       )
	   
END


IF NOT EXISTS (
    SELECT 1
    FROM Configuration.Account
    WHERE AccountName = 'Company Profit'
)
BEGIN
    INSERT INTO Configuration.Account
    (
        Id,
        AccountName,
        ShortName,
        Type,
        IsEscrow,
        Status,
        IsWithdrawalAccount,
        RecOrder
    )
    VALUES
    (
        NEWID(),
        'Company Profit',
        'Company Profit',
        'Internal',
        0,
        1,
        1,
        1
    );
END


IF NOT EXISTS (
    SELECT 1
    FROM Configuration.AccountWallet aw
    INNER JOIN Configuration.Account a
        ON aw.AccountId = a.Id
    WHERE a.AccountName = 'Company Profit'
)
BEGIN
    INSERT INTO Configuration.AccountWallet
    (
        Id,
        AccountId,
        Amount,
        Credit,
        Debit,
        Status,
        WalletAddress
    )
    SELECT
        NEWID(),
        a.Id,
        0,
        0,
        0,
        1,
        NULL
    FROM Configuration.Account a
    WHERE a.AccountName = 'Company Profit';
END


IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = 'Provider'
      AND Object_ID = OBJECT_ID('Finance.Transaction')
)
BEGIN
    ALTER TABLE Finance.[Transaction]
    ADD Provider VARCHAR(100) NULL;
END


IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE name = 'Provider'
      AND object_id = OBJECT_ID('Master.ProductPairs')
)
BEGIN
    ALTER TABLE Master.ProductPairs
    ALTER COLUMN Provider NVARCHAR(1000);
END;

update Master.ProductPairs set Provider='[
  {
    "Provider": "kraken",
    "IsEnable": 0
  },
  {
    "Provider": "stillmandigital",
    "IsEnable": 1
  },
  {
    "Provider": "aquanow",
    "IsEnable": 0
  },
  {
    "Provider": "avenia",
    "IsEnable": 0
  },
  {
    "Provider": "local",
    "IsEnable": 0
  }
]' 
where Provider='StillManDigital'


