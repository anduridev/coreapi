IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'PayeeAccounts'AND COLUMN_NAME = 'BranchCode'
)
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD BranchCode NVARCHAR(800) NULL;
END
 
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'PayeeAccounts'AND COLUMN_NAME = 'BankCode'
)
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD BankCode NVARCHAR(800) NULL;
END
 
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'PayeeAccounts'AND COLUMN_NAME = 'HolderName'
)
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD HolderName NVARCHAR(200) NULL;
END
 
 
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'Countries'AND COLUMN_NAME = 'PaymentInfo'
)
BEGIN
    ALTER TABLE Common.Countries
    ADD PaymentInfo NVARCHAR(4000) NULL;
END



IF EXISTS ( SELECT 1 FROM sys.columns WHERE Name = 'OtherWallet' AND Object_ID = OBJECT_ID('Common.PayeeAccounts'))
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ALTER COLUMN OtherWallet NVARCHAR(125) NULL;
END
GO



    UPDATE Common.Countries SET Status = 2
  



IF EXISTS (SELECT 1  FROM Common.Countries   WHERE MestaCurrencySupport  IN (
               'GBP', 'USD', 'EUR', 'IDR', 'CNY', 'VND', 'KRW',
               'INR', 'PHP', 'AUD', 'MYR', 'SGD', 'BDT', 'PKR', 'LKR', 'THB'
           ))
BEGIN
    UPDATE Common.Countries
    SET Status = 1
    WHERE MestaCurrencySupport  IN (
        'GBP', 'USD', 'EUR', 'IDR', 'CNY', 'VND', 'KRW',
        'INR', 'PHP', 'AUD', 'MYR', 'SGD', 'BDT', 'PKR', 'LKR', 'THB'
    );
END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'GBP')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'GBP';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'USD')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'USD';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'EUR')
BEGIN
    UPDATE Common.Countries SET Status = 1  WHERE MestaCurrencySupport = 'EUR';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'IDR')
BEGIN
    UPDATE Common.Countries SET Status = 1  WHERE MestaCurrencySupport = 'IDR';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'CNY')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'CNY';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'VND')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'VND';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'KRW')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'KRW';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'INR')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'INR';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'PHP')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'PHP';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'AUD')
BEGIN
    UPDATE Common.Countries SET Status = 1  WHERE MestaCurrencySupport = 'AUD';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'MYR')
BEGIN
    UPDATE Common.Countries  SET Status = 1  WHERE MestaCurrencySupport = 'MYR';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'SGD')
BEGIN
    UPDATE Common.Countries  SET Status = 1   WHERE MestaCurrencySupport = 'SGD';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'BDT')
BEGIN
    UPDATE Common.Countries  SET Status = 1   WHERE MestaCurrencySupport = 'BDT';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'PKR')
BEGIN
    UPDATE Common.Countries SET Status = 1   WHERE MestaCurrencySupport = 'PKR';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'LKR')
BEGIN
    UPDATE Common.Countries SET Status = 1  WHERE MestaCurrencySupport = 'LKR';
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'THB')
BEGIN
    UPDATE Common.Countries SET Status = 1 WHERE MestaCurrencySupport = 'THB';
END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'USD')
BEGIN
    update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"routeNumber","label":"Route Number","isMandatory":"true","validation":"^\\d{9}$","fieldType":"string","maxLength":"9"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"^[A-Za-z\\s]{5,30}$","fieldType":"string","maxLength":"30"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,9}$","fieldType":"string","maxLength":"9"},{"field":"bankAddress","label":"Address","isMandatory":"true","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,100}$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,7}$","fieldType":"string","maxLength":"7"}]}]' where MestaCurrencySupport='USD'
END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'EUR')
BEGIN
update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"IBAN","isMandatory":"true","validation":"^[A-Za-z0-9]{10,30}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"BIC","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,9}$","fieldType":"string","maxLength":"9"},{"field":"bankAddress","label":"Address","isMandatory":"true","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,100}$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^[A-Za-z0-9]{4,7}$","fieldType":"string","maxLength":"7"}]}]' where mestacurrencysupport='EUR'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'GBP')
BEGIN
update Common.Countries set  PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number/IBAN","isMandatory":"true","validation":"^[A-Za-z0-9]{10,22}$","fieldType":"string","maxLength":"22"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"sortCode","label":"Sort Code","isMandatory":"true","validation":"^\\d{2}-\\d{2}-\\d{2}$","fieldType":"string","maxLength":"8"},{"field":"swiftBIC","label":"Swift/BIC","isMandatory":"true","validation":"^[A-Za-z]{4}GB[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{1,9}$","fieldType":"string","maxLength":"9"},{"field":"bankAddress","label":"Bank Address","isMandatory":"true","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,100}$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^([A-Za-z]{1,2}\\d[A-Za-z\\d]?)\\s(\\d[A-Za-z]{2})$","fieldType":"string","maxLength":"8"}]}]' where MestaCurrencySupport='gbp'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'IDR')
BEGIN
   update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}ID[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^\\d{3,4}$","fieldType":"string","maxLength":"4"},{"field":"bankAddress","label":"Bank Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,100}$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^\\d{5}$","fieldType":"string","maxLength":"5"}]}]' where MestaCurrencySupport='IDR'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'CNY')
BEGIN
   update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}CN[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{12}$","fieldType":"string","maxLength":"12"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,100}$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^\\d{6}$","fieldType":"string","maxLength":"6"}]}]' where MestaCurrencySupport='CNY'
END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'VND')
BEGIN
   update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}VN[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[A-Za-z0-9]{3,8}$","fieldType":"string","maxLength":"8"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]+$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]+$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{6}$","fieldType":"string","maxLength":"6"}]}]' where MestaCurrencySupport='VND'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'KRW')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}KR[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^\\d{3,4}$","fieldType":"string","maxLength":"4"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]+$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]+$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{5}$","fieldType":"string","maxLength":"5"}]}]' where MestaCurrencySupport='KRW'

END
GO


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'INR')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^\\d{10,16}$","fieldType":"string","maxLength":"16"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"ifscCode","label":"IFSC Code","isMandatory":"true","validation":"^[A-Za-z]{4}0[A-Za-z0-9]{6}$","fieldType":"string","maxLength":"11"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^\\d{6}$","fieldType":"string","maxLength":"6"},{"field":"bankAddress","label":"Address","isMandatory":"true","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,50}$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"true","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^\\d{6}$","fieldType":"string","maxLength":"6"}]}]' where MestaCurrencySupport='INR'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'PHP')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}PH[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[0-9]{3,5}$","fieldType":"string","maxLength":"5"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{0,50}$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{0,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{4}$","fieldType":"string","maxLength":"4"}]}]' where MestaCurrencySupport='PHP'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'AUD')
BEGIN
  update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bsbNumber","label":"BSB Number","isMandatory":"true","validation":"^\\d{3}-?\\d{3}$","fieldType":"string","maxLength":"6"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[0-9]{3,5}$","fieldType":"string","maxLength":"5"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]+$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]+$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^[0-9]{4}$","fieldType":"string","maxLength":"4"}]}]' where MestaCurrencySupport='AUD'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'MYR')
BEGIN
update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bsbNumber","label":"BSB Number","isMandatory":"true","validation":"^\\d{3}-?\\d{3}$","fieldType":"string","maxLength":"6"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[0-9]{3,5}$","fieldType":"string","maxLength":"5"},{"field":"remittancePurpose","label":"Remittance Purpose","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]+$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]+$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^[0-9]{4}$","fieldType":"string","maxLength":"4"}]}]' where MestaCurrencySupport='AUD'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'SGD')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^\\d{3,5}$","fieldType":"string","maxLength":"5"},{"field":"bankAddress","label":"Bank Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,100}$","fieldType":"string","maxLength":"100"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"true","validation":"^\\d{6}$","fieldType":"string","maxLength":"6"}]}]' where MestaCurrencySupport='SGD'

END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'BDT')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^\\d{3,6}$","fieldType":"string","maxLength":"6"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,50}$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{4}$","fieldType":"string","maxLength":"4"}]}]' where MestaCurrencySupport='BDT'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'PKR')
BEGIN
  update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^\\d{3,5}$","fieldType":"string","maxLength":"5"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,50}$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{5}$","fieldType":"string","maxLength":"5"}]}]' where MestaCurrencySupport='PKR'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'LKR')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"true","validation":"^[0-9]{3,5}$","fieldType":"string","maxLength":"5"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]{5,50}$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]{2,30}$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{5}$","fieldType":"string","maxLength":"5"}]}]' where MestaCurrencySupport='LKR'
END
GO

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'THB')
BEGIN
 update Common.Countries set PaymentInfo='[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^[0-9]{10,17}$","fieldType":"string","maxLength":"30"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"false","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"Swift","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"false","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"branchCode","label":"Branch Code","isMandatory":"false","validation":"^[0-9]{3,5}$","fieldType":"string","maxLength":"5"},{"field":"bankAddress","label":"Address","isMandatory":"false","validation":"^[A-Za-z0-9\\s,\\.\\-#/]+$","fieldType":"string","maxLength":"50"},{"field":"bankCity","label":"City","isMandatory":"false","validation":"^[A-Za-z\\s]+$","fieldType":"string","maxLength":"30"},{"field":"bankPostalCode","label":"Postal Code","isMandatory":"false","validation":"^\\d{5}$","fieldType":"string","maxLength":"5"}]}]' where MestaCurrencySupport='THB'
END
GO




----29-09-2025---TermsndConditions


if exists (select * from Common.Template where ScreenName='Privacy Policy')
begin
update Common.Template set TemplateContent=' <div class="h-[500px] overflow-auto mt-8">
          <div class="">
            <p class="text-centertext-base font-semibold text-subTextColor mb-1">Last Updated: <span class="font-normal text-paraColor">&nbsp; 05/02/2025</span></p>
            <p class="text-paraColor text-sm">
              At Rapidz Money, we respect your privacy and are committed to protecting your personal data. This Privacy Policy explains how we collect, use, and protect your information.
            </p>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">1. INFORMATION WE COLLECT</h2>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
              <li><span class="text-subTextColor font-semibold">Personal Information:</span>&nbsp; Name, email, phone number, address, government-issued identification.</li>
              <li><span class="text-subTextColor font-semibold">Financial Information:</span>&nbsp; Bank details, transaction history, payment data.</li>
              <li><span class="text-subTextColor font-semibold">Technical Data:</span>&nbsp; IP address, device information, browser type, and cookies.</li>
              <li><span class="text-subTextColor font-semibold">Usage Data:</span>&nbsp; Interactions with our platform, transaction activity.</li>
            </ul>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">2. HOW WE USE YOUR INFORMATION</h2>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
              <li>Providing and improving our services.</li>
              <li>Identity verification and fraud prevention.</li>
              <li>Processing transactions and payments.</li>
              <li>Compliance with legal and regulatory obligations.</li>
              <li>Customer support and communication.</li>
            </ul>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">3. SHARING OF INFORMATION</h2>
            <p class="mt-2 text-paraColor text-sm">We do not sell your personal data. However, we may share information with:</p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
              <li><span class="text-subTextColor font-semibold">Service Providers:</span>&nbsp; Payment processors, identity verification partners.</li>
              <li><span class="text-subTextColor font-semibold">Regulatory Authorities:</span>&nbsp; As required by law or legal processes.</li>
              <li><span class="text-subTextColor font-semibold">Business Partners:</span>&nbsp; For service integrations and collaborations.</li>
            </ul>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">4. DATA SECURITY</h2>
            <p class="mt-2 text-paraColor text-sm">
              We implement industry-standard security measures, including encryption and access controls, to protect your information from unauthorized access or misuse.
            </p>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">5. YOUR RIGHTS</h2>
            <p class="mt-2 text-paraColor text-sm">Depending on your jurisdiction, you may have rights such as:</p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
              <li>Accessing your personal data.</li>
              <li>Requesting corrections or deletions.</li>
              <li>Objecting to certain data processing.</li>
              <li>Withdrawing consent where applicable.</li>
            </ul>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">6. COOKIES & TRACKING TECHNOLOGIES</h2>
            <p class="mt-2 text-paraColor text-sm">
              We use cookies to enhance user experience and track website analytics. You can manage cookie preferences in your browser settings.
            </p>
          </div>
          <div class="py-4">
            <h2 class="font-bold text-lg">7. RETENTION OF DATA</h2>
            <p class="mt-2 text-paraColor text-sm">
              We retain personal data for as long as necessary to provide services, comply with legal obligations, and resolve disputes.
            </p>
          </div>
          <div class="py-4">
            <h2 class="text-subTextColor text-base font-semibold">8. CHANGES TO THIS POLICY</h2>
            <p class="mt-2 text-paraColor text-sm">
              We may update this Privacy Policy periodically. Continued use of our services constitutes acceptance of changes.
            </p>
          </div>

          <div class="py-4">
            <p class="text-paraColor text-sm">
              For any questions or requests, contact us at <a
                className="text-primaryColor hover:text-primaryColor"
                href={`mailto:support@rapidz.money`}
              >
                support@rapidz.money
              </a>.
            </p>
          </div>
        </div>' where ScreenName='Privacy Policy'
		end



if exists (select * from Common.Template where ScreenName='Aggrement')
begin
update Common.Template set TemplateContent=' <div class="h-[500px] overflow-auto mt-8">
          <div class="mb-3">
            <h1 class="text-base font-semibold text-subTextColor">
              Last Updated : <span class="font-normal">&nbsp;05/02/2025</span>
            </h1>
            <p class="text-sm text-paraColor">
              Welcome to Rapidz Money. By accessing or using our cryptocurrency-based services, you agree to be bound by this User Agreement ("Agreement"). If you do not agree, do not use our services.
            </p>
          </div>
          <hr class="border border-StrokeColor mb-3" />
          <div>
            <div>
              <h2 class="text-subTextColor text-base font-semibold">1. DEFINITIONS</h2>
              <ul class="mt-2 space-y-2 text-subTextColor text-sm list-disc pl-6">
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Platform: </span>&nbsp; The digital platform operated by the Company, including web and mobile applications.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">User:</span>&nbsp; Any person or entity using our services.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Fiat Currency:</span>&nbsp; Government-issued currency such as USD, EUR, etc.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Cryptocurrency:</span>&nbsp; Digital assets like Bitcoin, Ethereum, etc.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Vaults:</span>&nbsp; Digital wallets used for storing, depositing, and withdrawing fiat or cryptocurrency.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Exchange:</span>&nbsp; The feature that allows users to buy and sell cryptocurrencies.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Bank Module:</span>&nbsp; Services for fiat account creation, deposits, and withdrawals.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Payments Module:</span>&nbsp; Services for pay-ins, payouts, and batch payouts.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Cards:</span>&nbsp; Virtual or physical cards for top-ups, freezing/unfreezing, and transactions.</li>
              </ul>
            </div>

            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">2. ELIGIBILITY</h2>
              <p class="mt-2 text-sm text-paraColor">
                You must be at least 18 years old and comply with local laws to use our services. We may restrict access based on your jurisdiction.
              </p>
            </div>

            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">3. ACCOUNT REGISTRATION &amp; SECURITY</h2>
              <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>You must provide accurate information and keep it updated.</li>
                <li>You are responsible for maintaining the security of your account.</li>
                <li>You must notify us immediately of unauthorized access.</li>
                <li>We reserve the right to suspend or terminate accounts violating this Agreement.</li>
              </ul>
            </div>

            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">4. SERVICES PROVIDED</h2>
              <ul class="mt-2 space-y-2 text-subTextColor text-sm list-disc pl-6">
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Vaults:</span>&nbsp; Securely store and manage cryptocurrencies and fiat.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Exchange:</span>&nbsp; Buy and sell cryptocurrencies at market rates.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Banking:</span>&nbsp; Create fiat accounts, deposit, and withdraw funds.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Payments:</span>&nbsp; Send and receive funds via pay-ins, payouts, and batch processing.</li>
                <li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Cards:</span>&nbsp; Apply for, top up, freeze/unfreeze, and bind cards for transactions.</li>
              </ul>
            </div>

            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">5. FEES &amp; CHARGES</h2>
              <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>We charge fees for transactions, withdrawals, and certain services.</li>
                <li>Fees are disclosed prior to transactions and may change with notice.</li>
              </ul>
            </div>

            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">6. PROHIBITED ACTIVITIES</h2>
              <p class="mt-2 text-paraColor text-sm">Users must not:</p>
              <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>Engage in fraudulent or illegal activities.</li>
                <li>Use the platform for money laundering or terrorism financing.</li>
                <li>Attempt unauthorized access or security breaches.</li>
                <li>Violate applicable financial regulations.</li>
              </ul>
            </div>

            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">7. LIMITATION OF LIABILITY</h2>
              <p class="mt-2 text-paraColor text-sm">
                We do not guarantee uninterrupted service and are not liable for losses due to market fluctuations, hacking, or user negligence.
              </p>
            </div>

            <!-- Section 8: Termination & Suspension -->
            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">8. TERMINATION &amp; SUSPENSION</h2>
              <p class="mt-2 text-paraColor text-sm">
                We may suspend or terminate accounts violating our policies, without prior notice.
              </p>
            </div>

            <!-- Section 9: Governing Law & Dispute Resolution -->
            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">9. GOVERNING LAW &amp; DISPUTE RESOLUTION</h2>
              <p class="mt-2 text-paraColor text-sm">
                This Agreement is governed by government. Disputes will be resolved through arbitration in accordance with government rules.
              </p>
            </div>

            <!-- Section 10: Changes to This Agreement -->
            <div class="py-4">
              <h2 class="text-base font-semibold text-subTextColor">10. CHANGES TO THIS AGREEMENT</h2>
              <p class="mt-2 text-paraColor text-sm">
                We may update this Agreement periodically. Continued use constitutes acceptance of the revised terms.
              </p>
              <p class="mt-2 text-paraColor text-sm">
                For questions, contact us at <a
                  className="text-primaryColor hover:text-primaryColor"
                  href={`mailto:support@rapidz.money`}
                >
                  support@rapidz.money
                </a>.
              </p>
            </div>
          </div>
        </div>' where  ScreenName='Aggrement'
end

----29-09-2025------



IF NOT EXISTS (  SELECT 1 FROM sys.columns WHERE Name = N'BankAddress' AND Object_ID = Object_ID(N'Common.PayeeAccounts'))

BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD BankAddress NVARCHAR(512) NULL;
END
 
IF NOT EXISTS (SELECT 1  FROM sys.columns   WHERE Name = N'BankCity'AND Object_ID = Object_ID(N'Common.PayeeAccounts'))

BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD BankCity NVARCHAR(100) NULL;
END
 
IF NOT EXISTS (SELECT 1  FROM sys.columns WHERE Name = N'BankPostalCode' AND Object_ID = Object_ID(N'Common.PayeeAccounts'))

BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD BankPostalCode NVARCHAR(40) NULL;
END
 

 IF NOT EXISTS (SELECT 1  FROM sys.columns WHERE Name = N'Street' AND Object_ID = Object_ID(N'Common.PayeeAccounts'))

BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD Street NVARCHAR(100) NULL;
END

---------------------------

IF EXISTS (
    SELECT 1
    FROM [Common].[TenantConfigurations]
    WHERE Name = 'MinimumTransactionFee')
BEGIN
    UPDATE [Common].[TenantConfigurations]
    SET ValueorJson = '[{"TransactionType":"DepositCryptoMinFee","Value":"10"}]'
    WHERE Name = 'MinimumTransactionFee'
END


