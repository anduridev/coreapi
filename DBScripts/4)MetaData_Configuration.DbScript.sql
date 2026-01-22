IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'CoinGeckoApiKey')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'CoinGeckoApiKey','{"CoinGeckoApiKey":"CG-PZpPwPjG6k1Sh3uL9pzHSjDY"}',GETDATE(),'System',1)
END