IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'AccountName')
BEGIN
    ALTER TABLE [Member].[Customer] ADD AccountName NVARCHAR(50);
END
GO


IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'CommissionsMaster' AND COLUMN_NAME = 'SupportedCountries')
BEGIN
    ALTER TABLE Common.CommissionsMaster drop column SupportedCountries
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerBonuses' AND COLUMN_NAME = 'BonusType')
BEGIN
    ALTER TABLE [Member].[CustomerBonuses] ADD BonusType NVARCHAR(50);
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerBonuses' AND COLUMN_NAME = 'PackageAmount')
BEGIN
    ALTER TABLE [Member].[CustomerBonuses] ADD PackageAmount decimal(18,2);
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerBonuses' AND COLUMN_NAME = 'DividendAmount')
BEGIN
    ALTER TABLE [Member].[CustomerBonuses] ADD DividendAmount decimal(18,2);
END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE Name='Sao Tome and Principe' and Nationality='São Toméan')
BEGIN
    update Common.Countries set MobileCode='239' WHERE Name='Sao Tome and Principe' and Nationality='São Toméan'
END
GO


If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Johannesburg' and State='Gauteng')
begin
-- Johannesburg
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Johannesburg', 'Gauteng');
END
GO

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Cape Town' and State='Western Cape')
begin
-- Cape Town
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Cape Town', 'Western Cape');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Durban' and State='KwaZulu-Natal')
begin
-- Durban
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Durban', 'KwaZulu-Natal');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Pretoria' and State='Gauteng')
begin
-- Pretoria
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Pretoria', 'Gauteng');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Port Elizabeth' and State='Eastern Cape')
begin
-- Port Elizabeth
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Port Elizabeth', 'Eastern Cape');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Bloemfontein' and State='Free State')
begin
-- Bloemfontein
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Bloemfontein', 'Free State');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Soweto' and State='Gauteng')
begin
-- Soweto
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Soweto', 'Gauteng');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='East London' and State='Eastern Cape')
begin
-- East London
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'East London', 'Eastern Cape');
End
Go

If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Kimberley' and State='Northern Cape')
begin
-- Kimberley
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Kimberley', 'Northern Cape');
End
Go


If not exists(select * from [Common].[Towns] where CountryId=(SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa') and Town='Polokwane' and State='Limpopo')
begin
-- Polokwane
INSERT INTO [Common].[Towns] (Id, CountryId, TownRefId, City, Town, State)
VALUES (NEWID(), (SELECT Id FROM [Common].[Countries] WHERE Name = 'South Africa'), NEWID(), 1, 'Polokwane', 'Limpopo');
End
Go



If not exists(select * from [Common].[CommissionsMaster] where Name='Shopper' and ModuleName='Packages')
begin
Insert into [Common].[CommissionsMaster] (Id,Name,Amount,IsDefault,Description,Status,CreatedDate,CreatedBy,RecOrder,ModuleName,Image)values (NEWID(), 'Shopper',0,1,'Free membership',1,GETUTCDATE(),'System',1,'Packages','https://devdottstoragespace.blob.core.windows.net/arthaimages/Shopper.jpg')
End
Go


IF EXISTS (SELECT 1 FROM Common.CommissionsMaster WHERE Name='NX Hero')
BEGIN
    update Common.CommissionsMaster set IsDefault=0 where Name='NX Hero'
END
GO