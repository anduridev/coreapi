IF EXISTS (SELECT * FROM [Common].[JsonList] WHERE [Name] = 'Gender')
BEGIN
    UPDATE [Common].[JsonList] SET JsonData = '{"Gender":[{"Name":"Male","Code":"M","Recorder":1},{"Name":"Female","Code":"Fm","Recorder":2},{"Name":"Others","Code":"Ot","Recorder":3}]}' WHERE [Name] = 'Gender'
END
GO
  
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Countries' AND COLUMN_NAME = 'FlagUrl')
BEGIN
    ALTER TABLE Common.Countries ADD FlagUrl NVARCHAR(255);
END
GO