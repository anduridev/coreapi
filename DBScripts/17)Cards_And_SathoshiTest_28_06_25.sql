IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'master' AND TABLE_NAME = 'WalletConfigurations'  AND COLUMN_NAME = 'SelfSignedMinValue')
BEGIN
    ALTER TABLE master.WalletConfigurations
    ADD SelfSignedMinValue DECIMAL(36, 18) NULL;
END;

-- Add SelfSignedMaxValue if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'master' AND TABLE_NAME = 'WalletConfigurations'  AND COLUMN_NAME = 'SelfSignedMaxValue')
BEGIN
    ALTER TABLE master.WalletConfigurations
    ADD SelfSignedMaxValue DECIMAL(36, 18) NULL;
END;

-- Add SelfSignedToAddress if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'master' AND TABLE_NAME = 'WalletConfigurations' AND COLUMN_NAME = 'SelfSignedToAddress')
BEGIN
    ALTER TABLE master.WalletConfigurations
    ADD SelfSignedToAddress NVARCHAR(255) NULL;
END;

update master.WalletConfigurations set SelfSignedMinValue=0.9,SelfSignedMaxValue=1.1,SelfSignedToAddress='0x93E28D77ee15fa4820C3248616782a773297AafA' where Network='ERC-20'

update master.WalletConfigurations set SelfSignedMinValue=0.9,SelfSignedMaxValue=1.1,SelfSignedToAddress='TCSEs1UUQXvzK9DZKSzDMChMpdjw8MBwnf' where Network='TRC-20'

update master.WalletConfigurations set SelfSignedMinValue=0.9,SelfSignedMaxValue=1.1,SelfSignedToAddress='tb1qjk3umlasjkxezszcup5v7y2dtkwynwxcu5rn67' where Network='BTC'


IF NOT EXISTS (SELECT * FROM Common.JsonList WHERE Name = 'BeneficiaryTypes')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code,Name,JsonData,CreatedDate, Createdby,ModifiedDate,ModifiedBy, Status)
    VALUES (NEWID(),'Cards','BeneficiaryTypes','BT','BeneficiaryTypes','{"BeneficiaryTypes":[{"Name":"Ubo","Code":"Ubo","Recorder":1},{"Name":"Director","Code":"Director","Recorder":2}]}',
	GETDATE(),'System',GETDATE(),'System',1)	
END





  IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'ProofTypes') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Payees ','Payees','ProofTypes','ProofTypes',
'{"ProofTypes":[{"Name":"Self","Code":"Self","Recorder":1},{"Name":"Sathoshi Test","Code":"Sathoshi Test","Recorder":2}]}',GETUTCDATE(),'System',1)
end
GO
  