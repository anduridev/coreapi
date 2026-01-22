IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'PatchFee') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
ALTER TABLE Member.CustomerWallet ADD PatchFee Decimal(36,18)
END
GO;

IF EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'PatchFee' AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
    UPDATE Member.CustomerWallet SET PatchFee = 0;
END
GO;
