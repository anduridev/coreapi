

IF EXISTS ( SELECT 1FROM sys.columns WHERE Name = 'UserCreated' AND Object_ID = OBJECT_ID('Common.PayeeAccounts'))
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ALTER COLUMN UserCreated NVARCHAR(128) NULL;
END
GO
 


IF EXISTS ( SELECT 1 FROM sys.columns WHERE Name = 'ModifiedBy' AND Object_ID = OBJECT_ID('Common.PayeeAccounts'))
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ALTER COLUMN ModifiedBy NVARCHAR(128) NULL;
END
GO
 
IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = 'BeneficiaryName' AND Object_ID = OBJECT_ID('Common.PayeeAccounts'))
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ALTER COLUMN BeneficiaryName NVARCHAR(128) NULL;
END
GO



-----payoutcrypyo----------
IF EXISTS (SELECT 1 FROM master.products WHERE type='crypto' AND SupportedActions LIKE '%PAYOUTCRYPTO%') 
BEGIN
UPDATE master.products SET KycRequirements='[{"AccountType":"Personal","requirements":"FullName,Basic,Address,Kycpfc"},{"AccountType":"Business","requirements":"FullName,Basic,Address,UBO,Documents"}]' WHERE type='crypto' AND SupportedActions 
LIKE '%PAYOUTCRYPTO%' 
END

 


 ------cards script-----------

 CREATE  or alter    PROCEDURE [dbo].[GetWeeklyTransactionSummary]  
    @TxSource NVARCHAR(50),  
    @CustomerId UNIQUEIDENTIFIER,  
    @Days INT  
AS  
BEGIN  
    IF @TxSource = 'Payees'  
    BEGIN  
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        CurrencyTypes AS (  
            SELECT 'Fiat' AS CurrencyType  
            UNION ALL  
            SELECT 'Crypto'  
        ),  
        DateCurrencyGrid AS (  
            SELECT D.TxDate, C.CurrencyType  
            FROM DateRange D  
            CROSS JOIN CurrencyTypes C  
        ),  
        PayeeData AS (  
            SELECT   
                CAST(CreatedDate AS DATE) AS CreatedDate,  
                CurrencyType,  
                COUNT(*) AS Count  
            FROM common.PayeeAccounts  
            WHERE   
                CustomerId = @CustomerId  
                AND CreatedDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
                AND CreatedDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
                AND CurrencyType IN ('Fiat', 'Crypto')  
            GROUP BY CAST(CreatedDate AS DATE), CurrencyType  
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.CurrencyType,  
            ISNULL(P.Count, 0) AS TransactionCount  
        FROM DateCurrencyGrid G  
        LEFT JOIN PayeeData P  
            ON G.TxDate = P.CreatedDate AND G.CurrencyType = P.CurrencyType  
        ORDER BY G.TxDate, G.CurrencyType  
        OPTION (MAXRECURSION 100);  
    END  
ELSE IF @TxSource = 'Cards'
    BEGIN
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        TxTypes AS (  
            SELECT 'Card Recharge' AS TxType  
            UNION ALL  
            SELECT 'Card Consume'  
        ),  
        DateTxTypeGrid AS (  
            SELECT D.TxDate, T.TxType  
            FROM DateRange D  
            CROSS JOIN TxTypes T  
        ),  
        AggregatedCards AS (  
            SELECT
                CAST(TxDate AS DATE) AS TxDate,  
                CASE 
                    WHEN TxType = 'Deposit' THEN 'Card Recharge'  
                    WHEN TxType = 'Withdraw' THEN 'Card Consume'  
                END AS TxType,
                SUM(
                    CASE 
                        WHEN TxType = 'Deposit' AND Action IN ('Top up Card','First Recharge') 
                            THEN Amount 
                        WHEN TxType = 'Withdraw' AND Action = 'Consume' 
                            THEN Amount 
                        ELSE 0 
                    END
                ) AS TotalAmountinUSD
            FROM Finance.[Transaction]
            WHERE 
                CustomerId = @CustomerId
                AND Action IN ('Top up Card','First Recharge','Consume')
                AND TxSource = 'Cards'
                AND TxSubType = 'Fiat'
                AND State = 'Approved'
                AND TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
                AND TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))
            GROUP BY CAST(TxDate AS DATE), TxType
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.TxType,  
            ISNULL(A.TotalAmountinUSD, 0) AS TotalAmountInUSD  
        FROM DateTxTypeGrid G  
        LEFT JOIN AggregatedCards A   
            ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
        ORDER BY G.TxDate, G.TxType  
        OPTION (MAXRECURSION 100);  
    END
    ELSE  IF @TxSource = 'Payments' 
    BEGIN  
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        TxTypes AS (  
            SELECT 'PayIn' AS TxType  
            UNION ALL  
            SELECT 'PayOut'  
        ),  
        DateTxTypeGrid AS (  
            SELECT D.TxDate, T.TxType  
            FROM DateRange D  
            CROSS JOIN TxTypes T  
        ),  
        LatestCurrencyRates AS (  
            SELECT   
                CER.FromCoin,  
                CER.Rate,  
                ROW_NUMBER() OVER (PARTITION BY CER.FromCoin ORDER BY CER.Date DESC) AS RowNum  
            FROM MarketData.ExchangeApiRates CER   
            WHERE CER.ToCoin = 'USD'  
            UNION ALL  
            SELECT 'USD' AS FromCoin, 1.0 AS Rate, 1 AS RowNum  
        ),  
        DistinctCurrencyRates AS (  
            SELECT FromCoin, Rate  
            FROM LatestCurrencyRates  
            WHERE RowNum = 1  
        ),  
        AggregatedTransactions AS (  
            SELECT   
                CAST(T.TxDate AS DATE) AS TxDate,  
                T.TxType,  
                SUM(T.Volume * ISNULL(DCR.Rate, 1)) AS TotalAmountInUSD  
            FROM [Finance].[Transaction] T  
            INNER JOIN DistinctCurrencyRates DCR ON T.TxWallet = DCR.FromCoin  
            WHERE   
                T.TxSource = @TxSource   
                AND T.CustomerId = @CustomerId  
                AND T.TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))   
                AND T.TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
                AND T.TxType IN ('PayIn','PayOut')
                AND State='Approved'
            GROUP BY CAST(T.TxDate AS DATE), T.TxType  
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.TxType,  
            ISNULL(A.TotalAmountInUSD, 0) AS TotalAmountInUSD  
        FROM DateTxTypeGrid G  
        LEFT JOIN AggregatedTransactions A   
            ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
        ORDER BY G.TxDate, G.TxType  
        OPTION (MAXRECURSION 100);  
    END
	ELSE   
    BEGIN  
        WITH DateRange AS (  
            SELECT CAST(GETDATE() AS DATE) AS TxDate  
            UNION ALL  
            SELECT DATEADD(DAY, -1, TxDate)  
            FROM DateRange  
            WHERE TxDate > DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))  
        ),  
        TxTypes AS (  
            SELECT 'Deposit' AS TxType  
            UNION ALL  
            SELECT 'Withdraw'  
        ),  
        DateTxTypeGrid AS (  
            SELECT D.TxDate, T.TxType  
            FROM DateRange D  
            CROSS JOIN TxTypes T  
        ),  
        LatestCurrencyRates AS (  
            SELECT   
                CER.FromCoin,  
                CER.Rate,  
                ROW_NUMBER() OVER (PARTITION BY CER.FromCoin ORDER BY CER.Date DESC) AS RowNum  
            FROM MarketData.ExchangeApiRates CER   
            WHERE CER.ToCoin = 'USD'  
            UNION ALL  
            SELECT 'USD' AS FromCoin, 1.0 AS Rate, 1 AS RowNum  
        ),  
        DistinctCurrencyRates AS (  
            SELECT FromCoin, Rate  
            FROM LatestCurrencyRates  
            WHERE RowNum = 1  
        ),  
        AggregatedTransactions AS (  
            SELECT   
                CAST(T.TxDate AS DATE) AS TxDate,  
                T.TxType,  
                SUM(T.Volume * ISNULL(DCR.Rate, 1)) AS TotalAmountInUSD  
            FROM [Finance].[Transaction] T  
            INNER JOIN DistinctCurrencyRates DCR ON T.TxWallet = DCR.FromCoin  
            WHERE   
                T.TxSource = @TxSource   
                AND T.CustomerId = @CustomerId  
                AND T.TxDate >= DATEADD(DAY, -(@Days -1), CAST(GETDATE() AS DATE))   
                AND T.TxDate < DATEADD(DAY, 1, CAST(GETDATE() AS DATE))  
                AND T.TxType IN ('Deposit','Withdraw')
                AND State='Approved'
            GROUP BY CAST(T.TxDate AS DATE), T.TxType  
        )  
        SELECT   
            G.TxDate AS TransactionDate,  
            G.TxType,  
            ISNULL(A.TotalAmountInUSD, 0) AS TotalAmountInUSD  
        FROM DateTxTypeGrid G  
        LEFT JOIN AggregatedTransactions A   
            ON G.TxDate = A.TxDate AND G.TxType = A.TxType  
        ORDER BY G.TxDate, G.TxType  
        OPTION (MAXRECURSION 100);  
    END  
END  
GO



IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'MerchantName') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
alter table Finance.[Transaction] add MerchantName nvarchar(100) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'MccCode') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
alter table Finance.[Transaction] add MccCode nvarchar(20) null
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'MccCategory') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
alter table Finance.[Transaction] add MccCategory nvarchar(250) null
END




DECLARE @ProductId UNIQUEIDENTIFIER = 'A901A9ED-B326-42E5-8132-E23DEAF6BB52'

IF @ProductId IS NULL
BEGIN
    RAISERROR('No Product found for Type = ''cards''.', 16, 1);
    RETURN;
END

-- Optional: make ProviderAddress a variable so you can change it safely
DECLARE @ProviderAddress NVARCHAR(100) = 'TCFfFET9hPhXvgMy2EoW6f6Uu83tBFfaSF345';

DECLARE @Combos TABLE
(
    Sort INT PRIMARY KEY,
    Pair NVARCHAR(20),
    PairName NVARCHAR(50),
    Network NVARCHAR(20),
    Explorer NVARCHAR(200)
);

-- USDC: TRC-20, ERC-20, POLYGON
INSERT INTO @Combos (Sort, Pair, PairName, Network, Explorer) VALUES
(1, 'USDC', 'USD/USDC', 'TRC-20',  'https://tronscan.org/#/transaction/'),
(2, 'USDC', 'USD/USDC', 'ERC-20',  'https://etherscan.io/tx/'),
(3, 'USDC', 'USD/USDC', 'POLYGON', 'https://polygonscan.com/tx/');

-- USDT: TRC-20, BEP-20, ERC-20, POLYGON
INSERT INTO @Combos (Sort, Pair, PairName, Network, Explorer) VALUES
(4, 'USDT', 'USD/USDT', 'TRC-20',  'https://tronscan.org/#/transaction/'),
(5, 'USDT', 'USD/USDT', 'BEP-20',  'https://bscscan.com/tx/'),
(6, 'USDT', 'USD/USDT', 'ERC-20',  'https://etherscan.io/tx/'),
(7, 'USDT', 'USD/USDT', 'POLYGON', 'https://polygonscan.com/tx/');

-- Insert only missing rows, preserving the specified order
INSERT INTO master.ProductPairs
(
    Id, ProductId, Provider, ProviderAddress, Pair, PairName, Network, Explorer,
    Status, GasCoinNetworkId, Logo
)
SELECT
    NEWID(),
    @ProductId,
    'Mesta',
    @ProviderAddress,
    c.Pair,
    c.PairName,
    c.Network,
    c.Explorer,
    1,
    NULL,
    NULL
FROM @Combos c
WHERE NOT EXISTS
(
    SELECT 1
    FROM master.ProductPairs mp
    WHERE mp.ProductId = @ProductId
      AND mp.Pair      = c.Pair
      AND mp.PairName  = c.PairName
      AND mp.Network   = c.Network
)
ORDER BY c.Sort;


 
