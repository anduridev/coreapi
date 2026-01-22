IF NOT EXISTS (SELECT CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) AS TABLENAME  
               FROM INFORMATION_SCHEMA.TABLES 
               WHERE CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) = 'Finance.WithdrawTransactions')
BEGIN
    CREATE TABLE [Finance].[WithdrawTransactions](
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [CustomerId] UNIQUEIDENTIFIER NULL,
        [TransactionId] UNIQUEIDENTIFIER NULL,
        [PayLoad] NVARCHAR(MAX) NULL,
        [CreatedDate] DATETIME2(7) NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [ModifiedDate] DATETIME2(7) NULL,
        [ModifiedBy] NVARCHAR(100) NULL,
        [Status] INT NULL,
        CONSTRAINT [PK_WithdrawTransactions_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END
GO
