IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.TABLES 
    WHERE TABLE_SCHEMA = 'Finance' 
      AND TABLE_NAME = 'FiatSweeping'
)
BEGIN
    CREATE TABLE [Finance].[FiatSweeping]
    (
        [Id]                        UNIQUEIDENTIFIER    NOT NULL,
        [CustomerId]                UNIQUEIDENTIFIER    NOT NULL,
        [TransactionId]             UNIQUEIDENTIFIER    NOT NULL,   -- transaction table mainid    
        [TxDate]                    DATETIME2           NULL,
        [Amount]                    DECIMAL(36, 18)     NULL,
        [SourceAddress]             NVARCHAR(200)       NULL,
        [DestinationAddress]        NVARCHAR(200)       NULL,
        [FromCurrency]              NVARCHAR(200)       NULL,
        [ToCurrency]                NVARCHAR(50)        NULL,
        [TransactionReference]      NVARCHAR(200)       NULL,   -- avenia id (TransactionId)
        [RetryCount]                INT                 NULL,   -- retry 3 times
        [State]                     NVARCHAR(50)        NULL,
        [ProviderState]             NVARCHAR(50)        NULL,
        [Remarks]                   NVARCHAR(500)       NULL,
        [CreatedDate]               DATETIME2           NULL,
        [ModifiedDate]             DATETIME2           NULL,
        CONSTRAINT [PK_FiatSweeping] PRIMARY KEY ([Id])
    );
END;


