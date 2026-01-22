IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'TransactionStatus') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
	ALTER TABLE [Finance].[Transaction] ADD TransactionStatus nvarchar(50) null
END
 