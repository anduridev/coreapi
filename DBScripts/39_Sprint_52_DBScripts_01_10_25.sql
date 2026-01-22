IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = '[JsonList]'AND COLUMN_NAME = 'Remittance Purposes'
)
BEGIN

INSERT INTO [Common].[JsonList] (
    [Id], [ModuleName], [ScreenName], [Code], [Name], [JsonData], [CreatedDate], [Createdby]
)
VALUES (NEWID(), N'Payees',N'Payees','remittance_purpose',  N'RemittancePurposes',
    N'{
      "RemittancePurposes": [
        { "Name": "family_support",       "Code": "family_support",       "Recorder": 1 },
        { "Name": "education",            "Code": "education",            "Recorder": 2 },
        { "Name": "gift_and_donation",    "Code": "gift_and_donation",    "Recorder": 3 },
        { "Name": "maintenance_expenses", "Code": "maintenance_expenses", "Recorder": 4 },
        { "Name": "travel",               "Code": "travel",               "Recorder": 5 },
        { "Name": "construction_expenses","Code": "construction_expenses","Recorder": 6 },
        { "Name": "advisory_fees",        "Code": "advisory_fees",        "Recorder": 7 },
        { "Name": "business_insurance",   "Code": "business_insurance",   "Recorder": 8 },
        { "Name": "insurance_claims",     "Code": "insurance_claims",     "Recorder": 9 },
        { "Name": "exported_goods",       "Code": "exported_goods",       "Recorder": 10 },
        { "Name": "service_charges",      "Code": "service_charges",      "Recorder": 11 },
        { "Name": "loan_payment",         "Code": "loan_payment",         "Recorder": 12 },
        { "Name": "property_purchase",    "Code": "property_purchase",    "Recorder": 13 },
        { "Name": "property_rental",      "Code": "property_rental",      "Recorder": 14 },
        { "Name": "tax_payment",          "Code": "tax_payment",          "Recorder": 15 },
        { "Name": "utility_bills",        "Code": "utility_bills",        "Recorder": 16 },
        { "Name": "personal_transfer",    "Code": "personal_transfer",    "Recorder": 17 },
        { "Name": "salary_payment",       "Code": "salary_payment",       "Recorder": 18 },
        { "Name": "computer_services",    "Code": "computer_services",    "Recorder": 19 }
      ]
    }',
    SYSUTCDATETIME(),
    N'System'
);
END

----------------
EXEC sp_rename 'Common.PayeeAccounts.isbaas', 'StableCoinPayout', 'COLUMN';

IF NOT EXISTS (
    SELECT 1 FROM sys.columns WHERE Name = N'IsSupportedCurrency' AND Object_ID = Object_ID(N'Common.Countries')
)
BEGIN
    ALTER TABLE Common.Countries
    ADD IsSupportedCurrency INT NOT NULL DEFAULT 0;
END


IF EXISTS (SELECT 1  FROM Common.Countries   WHERE MestaCurrencySupport  IN (
              'GBP', 'USD', 'EUR', 'IDR', 'CNY', 'VND', 'KRW',
              'INR', 'PHP', 'AUD', 'MYR', 'SGD', 'BDT', 'PKR', 'LKR', 'THB'
          ))
BEGIN
   UPDATE Common.Countries
   SET IsSupportedCurrency = 1
   WHERE MestaCurrencySupport  IN (
       'GBP', 'USD', 'EUR', 'IDR', 'CNY', 'VND', 'KRW',
       'INR', 'PHP', 'AUD', 'MYR', 'SGD', 'BDT', 'PKR', 'LKR', 'THB'
   );
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'PayeeAccounts'AND COLUMN_NAME = 'RemittancePurpose')
BEGIN
    ALTER TABLE Common.PayeeAccounts
    ADD RemittancePurpose NVARCHAR(100) NULL;
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Deutsche Bank' and Country='Singapore') 
BEGIN
update Master.BankProviders set MestaBankCode = 1007 where Provider='Mesta' and BankName='Deutsche Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='DBS Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1008 where Provider='Mesta' and BankName='DBS Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='HL Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1009 where Provider='Mesta' and BankName='HL Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='OCBC Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1010 where Provider='Mesta' and BankName='OCBC Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Sumitomo Mitsui Banking Corporation' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1011 where Provider='Mesta' and BankName='Sumitomo Mitsui Banking Corporation' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Bank of China' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1189 where Provider='Mesta' and BankName='Bank of China' and Country='Singapore';
END
GO




IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='ANZ Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1190 where Provider='Mesta' and BankName='ANZ Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Mizuho Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1191 where Provider='Mesta' and BankName='Mizuho Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='BANK OF AMERICA' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1192 where Provider='Mesta' and BankName='BANK OF AMERICA' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Bank of Singapore' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1193 where Provider='Mesta' and BankName='Bank of Singapore' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='CIMB Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1194 where Provider='Mesta' and BankName='CIMB Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Far Eastern Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1195 where Provider='Mesta' and BankName='Far Eastern Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='POSB Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1197 where Provider='Mesta' and BankName='POSB Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='RHB Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1198 where Provider='Mesta' and BankName='RHB Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='Standard Chartered Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1199 where Provider='Mesta' and BankName='Standard Chartered Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='UOB Bank' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1200 where Provider='Mesta' and BankName='UOB Bank' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' and BankName='MITSUBISHI UFJ Bank  Ltd.' and Country='Singapore') 
BEGIN
    update Master.BankProviders set MestaBankCode = 1201 where Provider='Mesta' and BankName='MITSUBISHI UFJ Bank  Ltd.' and Country='Singapore';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='AFFIN BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1503 WHERE Provider='Mesta' AND BankName='AFFIN BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='AFFIN ISLAMIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1504 WHERE Provider='Mesta' AND BankName='AFFIN ISLAMIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='AL RAJHI BANK' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1505 WHERE Provider='Mesta' AND BankName='AL RAJHI BANK' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='ALKHAIR INTERNATIONAL ISLAMIC BANK BHD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1506 WHERE Provider='Mesta' AND BankName='ALKHAIR INTERNATIONAL ISLAMIC BANK BHD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='ALLIANCE BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1507 WHERE Provider='Mesta' AND BankName='ALLIANCE BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='ALLIANCE ISLAMIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1508 WHERE Provider='Mesta' AND BankName='ALLIANCE ISLAMIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='AMBANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1509 WHERE Provider='Mesta' AND BankName='AMBANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='AMBANK ISLAMIC BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1510 WHERE Provider='Mesta' AND BankName='AMBANK ISLAMIC BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANGKOK BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1511 WHERE Provider='Mesta' AND BankName='BANGKOK BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK ISLAM MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1512 WHERE Provider='Mesta' AND BankName='BANK ISLAM MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK KERJASAMA RAKYAT MALAYSIA' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1513 WHERE Provider='Mesta' AND BankName='BANK KERJASAMA RAKYAT MALAYSIA' AND Country='Malaysia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK KERJASAMA RAKYAT MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1514 WHERE Provider='Mesta' AND BankName='BANK KERJASAMA RAKYAT MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK MUAMALAT MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1515 WHERE Provider='Mesta' AND BankName='BANK MUAMALAT MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK OF AMERICA MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1516 WHERE Provider='Mesta' AND BankName='BANK OF AMERICA MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK OF CHINA MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1517 WHERE Provider='Mesta' AND BankName='BANK OF CHINA MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK PEMBANGUNAN MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1518 WHERE Provider='Mesta' AND BankName='BANK PEMBANGUNAN MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK PERTANIAN MALAYSIA BERHAD (AGROBANK)' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1519 WHERE Provider='Mesta' AND BankName='BANK PERTANIAN MALAYSIA BERHAD (AGROBANK)' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK PERUSAHAAN KECIL DAN SEDERHANA MALAYSIA BERHAD (SME BANK)' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1520 WHERE Provider='Mesta' AND BankName='BANK PERUSAHAAN KECIL DAN SEDERHANA MALAYSIA BERHAD (SME BANK)' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK SIMPANAN NASIONAL' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1521 WHERE Provider='Mesta' AND BankName='BANK SIMPANAN NASIONAL' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BANK SIMPANAN NASIONAL BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1522 WHERE Provider='Mesta' AND BankName='BANK SIMPANAN NASIONAL BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='BNP PARIBAS MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1523 WHERE Provider='Mesta' AND BankName='BNP PARIBAS MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='CHINA CONSTRUCTION BANK (MALAYSIA) BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1524 WHERE Provider='Mesta' AND BankName='CHINA CONSTRUCTION BANK (MALAYSIA) BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='CHINA CONSTRUCTION BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1525 WHERE Provider='Mesta' AND BankName='CHINA CONSTRUCTION BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='CIMB BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1526 WHERE Provider='Mesta' AND BankName='CIMB BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='CIMB ISLAMIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1527 WHERE Provider='Mesta' AND BankName='CIMB ISLAMIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='CITIBANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1528 WHERE Provider='Mesta' AND BankName='CITIBANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='DEUTSCHE BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1529 WHERE Provider='Mesta' AND BankName='DEUTSCHE BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='EXPORT-IMPORT BANK OF MALAYSIA (EXIM BANK)' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1530 WHERE Provider='Mesta' AND BankName='EXPORT-IMPORT BANK OF MALAYSIA (EXIM BANK)' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='HONG LEONG BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1531 WHERE Provider='Mesta' AND BankName='HONG LEONG BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='HONG LEONG ISLAMIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1532 WHERE Provider='Mesta' AND BankName='HONG LEONG ISLAMIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='HSBC AMANAH MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1533 WHERE Provider='Mesta' AND BankName='HSBC AMANAH MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='HSBC BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1534 WHERE Provider='Mesta' AND BankName='HSBC BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='INDIA INTERNATIONAL BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1535 WHERE Provider='Mesta' AND BankName='INDIA INTERNATIONAL BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='INDUSTRIAL AND COMMERCIAL BANK OF CHINA MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1536 WHERE Provider='Mesta' AND BankName='INDUSTRIAL AND COMMERCIAL BANK OF CHINA MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='JP MORGAN CHASE BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1537 WHERE Provider='Mesta' AND BankName='JP MORGAN CHASE BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='KUWAIT FINANCE HOUSE (MALAYSIA) BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1538 WHERE Provider='Mesta' AND BankName='KUWAIT FINANCE HOUSE (MALAYSIA) BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='KUWAIT FINANCE HOUSE MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1539 WHERE Provider='Mesta' AND BankName='KUWAIT FINANCE HOUSE MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='MALAYAN BANKING BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1540 WHERE Provider='Mesta' AND BankName='MALAYAN BANKING BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='Maybank' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1541 WHERE Provider='Mesta' AND BankName='Maybank' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='MAYBANK ISLAMIC BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1542 WHERE Provider='Mesta' AND BankName='MAYBANK ISLAMIC BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='MBSB BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1543 WHERE Provider='Mesta' AND BankName='MBSB BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='MIZUHO BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1544 WHERE Provider='Mesta' AND BankName='MIZUHO BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='MUFG BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1545 WHERE Provider='Mesta' AND BankName='MUFG BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='OCBC AL AMIN BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1546 WHERE Provider='Mesta' AND BankName='OCBC AL AMIN BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='OCBC BANK MALAYSIA' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1547 WHERE Provider='Mesta' AND BankName='OCBC BANK MALAYSIA' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='PUBLIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1548 WHERE Provider='Mesta' AND BankName='PUBLIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='PUBLIC ISLAMIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1549 WHERE Provider='Mesta' AND BankName='PUBLIC ISLAMIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='RHB BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1550 WHERE Provider='Mesta' AND BankName='RHB BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='RHB ISLAMIC BANK BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1551 WHERE Provider='Mesta' AND BankName='RHB ISLAMIC BANK BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='STANDARD CHARTERED BANK MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1552 WHERE Provider='Mesta' AND BankName='STANDARD CHARTERED BANK MALAYSIA BERHAD' AND Country='Malaysia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='STANDARD CHARTERED SAADIQ BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1553 WHERE Provider='Mesta' AND BankName='STANDARD CHARTERED SAADIQ BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='SUMITOMO MITSUI BANKING CORPORATION MALAYSIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1554 WHERE Provider='Mesta' AND BankName='SUMITOMO MITSUI BANKING CORPORATION MALAYSIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='THE BANK OF NOVA SCOTIA BERHAD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1555 WHERE Provider='Mesta' AND BankName='THE BANK OF NOVA SCOTIA BERHAD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider='Mesta' AND BankName='UNITED OVERSEAS BANK MALAYSIA BHD' AND Country='Malaysia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1556 WHERE Provider='Mesta' AND BankName='UNITED OVERSEAS BANK MALAYSIA BHD' AND Country='Malaysia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Pundi' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1000 WHERE Provider = 'Mesta' AND BankName = 'Bank Pundi' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Standard Chartered' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1001 WHERE Provider = 'Mesta' AND BankName = 'Standard Chartered' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Citibank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1002 WHERE Provider = 'Mesta' AND BankName = 'Citibank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Nagari' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1003 WHERE Provider = 'Mesta' AND BankName = 'Bank Nagari' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mutiara' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1004 WHERE Provider = 'Mesta' AND BankName = 'Bank Mutiara' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank DKI' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1005 WHERE Provider = 'Mesta' AND BankName = 'Bank DKI' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Rabobank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1006 WHERE Provider = 'Mesta' AND BankName = 'Rabobank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Commonwealth Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1027 WHERE Provider = 'Mesta' AND BankName = 'Commonwealth Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Anglomas International Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1028 WHERE Provider = 'Mesta' AND BankName = 'Anglomas International Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ANZ Banking Group Indonesia' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1029 WHERE Provider = 'Mesta' AND BankName = 'ANZ Banking Group Indonesia' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Artajasa' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1030 WHERE Provider = 'Mesta' AND BankName = 'Artajasa' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bak Agris' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1031 WHERE Provider = 'Mesta' AND BankName = 'Bak Agris' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bangkok Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1032 WHERE Provider = 'Mesta' AND BankName = 'Bangkok Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Aceh' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1033 WHERE Provider = 'Mesta' AND BankName = 'Bank Aceh' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Agris Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1034 WHERE Provider = 'Mesta' AND BankName = 'Bank Agris Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Amar Indonesia' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1035 WHERE Provider = 'Mesta' AND BankName = 'Bank Amar Indonesia' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK AMAR INDONESIA (FORMERLY ANGLOMAS INTERNATIONAL BANK)' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1036 WHERE Provider = 'Mesta' AND BankName = 'BANK AMAR INDONESIA (FORMERLY ANGLOMAS INTERNATIONAL BANK)' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Andara Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1037 WHERE Provider = 'Mesta' AND BankName = 'Bank Andara Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK ANTARDAERAH' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1038 WHERE Provider = 'Mesta' AND BankName = 'BANK ANTARDAERAH' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Arta Niaga Kencana Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1039 WHERE Provider = 'Mesta' AND BankName = 'Bank Arta Niaga Kencana Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Artha Graha Internasional Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1040 WHERE Provider = 'Mesta' AND BankName = 'Bank Artha Graha Internasional Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Artos' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1041 WHERE Provider = 'Mesta' AND BankName = 'Bank Artos' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Bali' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1042 WHERE Provider = 'Mesta' AND BankName = 'Bank Bali' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Bengkulu' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1043 WHERE Provider = 'Mesta' AND BankName = 'Bank Bengkulu' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Bisnis Internasional Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1044 WHERE Provider = 'Mesta' AND BankName = 'Bank Bisnis Internasional Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank BJB Syariah Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1045 WHERE Provider = 'Mesta' AND BankName = 'Bank BJB Syariah Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank BNP Paribas' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1046 WHERE Provider = 'Mesta' AND BankName = 'Bank BNP Paribas' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank BPR KS' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1047 WHERE Provider = 'Mesta' AND BankName = 'Bank BPR KS' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank BTPN' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1048 WHERE Provider = 'Mesta' AND BankName = 'Bank BTPN' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK BTPN TBK' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1049 WHERE Provider = 'Mesta' AND BankName = 'BANK BTPN TBK' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Bukopin' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1050 WHERE Provider = 'Mesta' AND BankName = 'Bank Bukopin' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Bumi Arta Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1051 WHERE Provider = 'Mesta' AND BankName = 'Bank Bumi Arta Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Bumiputera' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1052 WHERE Provider = 'Mesta' AND BankName = 'Bank Bumiputera' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Capital' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1053 WHERE Provider = 'Mesta' AND BankName = 'Bank Capital' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK CENTRAL ASIA' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1054 WHERE Provider = 'Mesta' AND BankName = 'BANK CENTRAL ASIA' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Central Asia (BCA) Syariah Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1055 WHERE Provider = 'Mesta' AND BankName = 'Bank Central Asia (BCA) Syariah Bank' AND Country='Indonesia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Central Asia Digital' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1056 WHERE Provider = 'Mesta' AND BankName = 'Bank Central Asia Digital' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Chinatrust Indonesia' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1057 WHERE Provider = 'Mesta' AND BankName = 'Bank Chinatrust Indonesia' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank CIMB Niaga' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1058 WHERE Provider = 'Mesta' AND BankName = 'Bank CIMB Niaga' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank CIMB Niaga UUS Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1059 WHERE Provider = 'Mesta' AND BankName = 'Bank CIMB Niaga UUS Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Danamon' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1060 WHERE Provider = 'Mesta' AND BankName = 'Bank Danamon' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Danamon UUS Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1061 WHERE Provider = 'Mesta' AND BankName = 'Bank Danamon UUS Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank DBS' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1062 WHERE Provider = 'Mesta' AND BankName = 'Bank DBS' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank DIY' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1063 WHERE Provider = 'Mesta' AND BankName = 'Bank DIY' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank DKI UUS Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1064 WHERE Provider = 'Mesta' AND BankName = 'Bank DKI UUS Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Ekonomi' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1066 WHERE Provider = 'Mesta' AND BankName = 'Bank Ekonomi' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Fama International Bank' AND Country='Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1067 WHERE Provider = 'Mesta' AND BankName = 'Bank Fama International Bank' AND Country='Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Ganesha' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1068 WHERE Provider = 'Mesta' AND BankName = 'Bank Ganesha' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Hana Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1069 WHERE Provider = 'Mesta' AND BankName = 'Bank Hana Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Harda Internasional Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1070 WHERE Provider = 'Mesta' AND BankName = 'Bank Harda Internasional Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Himpunan Saudara 1906 Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1071 WHERE Provider = 'Mesta' AND BankName = 'Bank Himpunan Saudara 1906 Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank ICBC Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1072 WHERE Provider = 'Mesta' AND BankName = 'Bank ICBC Indonesia Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Ina Perdana' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1073 WHERE Provider = 'Mesta' AND BankName = 'Bank Ina Perdana' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Index' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1074 WHERE Provider = 'Mesta' AND BankName = 'Bank Index' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Jabar Banten Syariah' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1075 WHERE Provider = 'Mesta' AND BankName = 'Bank Jabar Banten Syariah' AND Country = 'Indonesia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Jambi' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1076 WHERE Provider = 'Mesta' AND BankName = 'Bank Jambi' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Jasa Jakarta Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1077 WHERE Provider = 'Mesta' AND BankName = 'Bank Jasa Jakarta Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Jateng' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1078 WHERE Provider = 'Mesta' AND BankName = 'Bank Jateng' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Jatim' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1079 WHERE Provider = 'Mesta' AND BankName = 'Bank Jatim' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank JTrust Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1080 WHERE Provider = 'Mesta' AND BankName = 'Bank JTrust Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Kalbar' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1081 WHERE Provider = 'Mesta' AND BankName = 'Bank Kalbar' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Kalsel' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1082 WHERE Provider = 'Mesta' AND BankName = 'Bank Kalsel' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Kalteng' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1083 WHERE Provider = 'Mesta' AND BankName = 'Bank Kalteng' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Kaltim' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1084 WHERE Provider = 'Mesta' AND BankName = 'Bank Kaltim' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Kesawan' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1085 WHERE Provider = 'Mesta' AND BankName = 'Bank Kesawan' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Kesejahteraan Ekonomi' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1086 WHERE Provider = 'Mesta' AND BankName = 'Bank Kesejahteraan Ekonomi' AND Country = 'Indonesia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Lampung' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1087 WHERE Provider = 'Mesta' AND BankName = 'Bank Lampung' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Maluku' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1088 WHERE Provider = 'Mesta' AND BankName = 'Bank Maluku' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mandiri' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1089 WHERE Provider = 'Mesta' AND BankName = 'Bank Mandiri' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Maspion Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1090 WHERE Provider = 'Mesta' AND BankName = 'Bank Maspion Indonesia Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mayapada' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1091 WHERE Provider = 'Mesta' AND BankName = 'Bank Mayapada' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Maybank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1092 WHERE Provider = 'Mesta' AND BankName = 'Bank Maybank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mayora' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1093 WHERE Provider = 'Mesta' AND BankName = 'Bank Mayora' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mega' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1094 WHERE Provider = 'Mesta' AND BankName = 'Bank Mega' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mestika' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1095 WHERE Provider = 'Mesta' AND BankName = 'Bank Mestika' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mitra Niaga Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1096 WHERE Provider = 'Mesta' AND BankName = 'Bank Mitra Niaga Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Mizuho Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1097 WHERE Provider = 'Mesta' AND BankName = 'Bank Mizuho Indonesia Bank' AND Country = 'Indonesia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank MNC Internasional Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1098 WHERE Provider = 'Mesta' AND BankName = 'Bank MNC Internasional Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Muamalat' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1099 WHERE Provider = 'Mesta' AND BankName = 'Bank Muamalat' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Multi Arta Sentosa Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1100 WHERE Provider = 'Mesta' AND BankName = 'Bank Multi Arta Sentosa Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Negara Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1101 WHERE Provider = 'Mesta' AND BankName = 'Bank Negara Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank NTB' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1102 WHERE Provider = 'Mesta' AND BankName = 'Bank NTB' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank NTT' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1103 WHERE Provider = 'Mesta' AND BankName = 'Bank NTT' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Nusantara Parahyangan' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1104 WHERE Provider = 'Mesta' AND BankName = 'Bank Nusantara Parahyangan' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank OCBC' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1105 WHERE Provider = 'Mesta' AND BankName = 'Bank OCBC' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank OCBC NISP UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1106 WHERE Provider = 'Mesta' AND BankName = 'Bank OCBC NISP UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank of America Merill-Lynch Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1107 WHERE Provider = 'Mesta' AND BankName = 'Bank of America Merill-Lynch Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Of China Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1108 WHERE Provider = 'Mesta' AND BankName = 'Bank Of China Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank of Tokyo Mitsubishi UFJ Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1109 WHERE Provider = 'Mesta' AND BankName = 'Bank of Tokyo Mitsubishi UFJ Bank' AND Country = 'Indonesia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Oke Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1110 WHERE Provider = 'Mesta' AND BankName = 'Bank Oke Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Panin' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1111 WHERE Provider = 'Mesta' AND BankName = 'Bank Panin' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Panin Syariah' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1112 WHERE Provider = 'Mesta' AND BankName = 'Bank Panin Syariah' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Papua' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1113 WHERE Provider = 'Mesta' AND BankName = 'Bank Papua' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Permata' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1114 WHERE Provider = 'Mesta' AND BankName = 'Bank Permata' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Permata UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1115 WHERE Provider = 'Mesta' AND BankName = 'Bank Permata UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Rakyat Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1116 WHERE Provider = 'Mesta' AND BankName = 'Bank Rakyat Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Rakyat Indonesia Agro' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1117 WHERE Provider = 'Mesta' AND BankName = 'Bank Rakyat Indonesia Agro' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Resona Perdania Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1118 WHERE Provider = 'Mesta' AND BankName = 'Bank Resona Perdania Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Riau' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1119 WHERE Provider = 'Mesta' AND BankName = 'Bank Riau' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Royal Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1120 WHERE Provider = 'Mesta' AND BankName = 'Bank Royal Indonesia Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sahabat Sampoerna Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1121 WHERE Provider = 'Mesta' AND BankName = 'Bank Sahabat Sampoerna Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Saudara' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1122 WHERE Provider = 'Mesta' AND BankName = 'Bank Saudara' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank SBI Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1123 WHERE Provider = 'Mesta' AND BankName = 'Bank SBI Indonesia Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Shinhan Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1124 WHERE Provider = 'Mesta' AND BankName = 'Bank Shinhan Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sinarmas UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1125 WHERE Provider = 'Mesta' AND BankName = 'Bank Sinarmas UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sulsel' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1126 WHERE Provider = 'Mesta' AND BankName = 'Bank Sulsel' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sulteng' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1127 WHERE Provider = 'Mesta' AND BankName = 'Bank Sulteng' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sultra' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1128 WHERE Provider = 'Mesta' AND BankName = 'Bank Sultra' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sulut' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1129 WHERE Provider = 'Mesta' AND BankName = 'Bank Sulut' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sumitomo Mitsui Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1130 WHERE Provider = 'Mesta' AND BankName = 'Bank Sumitomo Mitsui Indonesia Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Sumut' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1132 WHERE Provider = 'Mesta' AND BankName = 'Bank Sumut' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Swadesi' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1133 WHERE Provider = 'Mesta' AND BankName = 'Bank Swadesi' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Bukopin Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1134 WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Bukopin Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Indonesia' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1135 WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Indonesia' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Mandiri' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1136 WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Mandiri' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Mega Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1137 WHERE Provider = 'Mesta' AND BankName = 'Bank Syariah Mega Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Tabungan Negara' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1138 WHERE Provider = 'Mesta' AND BankName = 'Bank Tabungan Negara' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Tabungan Negara (BTN) UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1139 WHERE Provider = 'Mesta' AND BankName = 'Bank Tabungan Negara (BTN) UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Tabungan Pensiunan NasionalBank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1140 WHERE Provider = 'Mesta' AND BankName = 'Bank Tabungan Pensiunan NasionalBank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank UOB' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1141 WHERE Provider = 'Mesta' AND BankName = 'Bank UOB' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Victoria Internasional Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1142 WHERE Provider = 'Mesta' AND BankName = 'Bank Victoria Internasional Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Victoria Syariah Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1143 WHERE Provider = 'Mesta' AND BankName = 'Bank Victoria Syariah Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK WINDU KENTJANA' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1144 WHERE Provider = 'Mesta' AND BankName = 'BANK WINDU KENTJANA' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Woori Indonesia Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1145 WHERE Provider = 'Mesta' AND BankName = 'Bank Woori Indonesia Bank' AND Country = 'Indonesia';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Woori Saudara' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1146 WHERE Provider = 'Mesta' AND BankName = 'Bank Woori Saudara' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Bank Yudha Bhakti Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1147 WHERE Provider = 'Mesta' AND BankName = 'Bank Yudha Bhakti Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Aceh UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1148 WHERE Provider = 'Mesta' AND BankName = 'BPD Aceh UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Banten' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1149 WHERE Provider = 'Mesta' AND BankName = 'BPD Banten' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Daerah Istimewa Yogyakarta (DIY) UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1150 WHERE Provider = 'Mesta' AND BankName = 'BPD Daerah Istimewa Yogyakarta (DIY) UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Jawa Tengah UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1151 WHERE Provider = 'Mesta' AND BankName = 'BPD Jawa Tengah UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Kalimantan Barat UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1152 WHERE Provider = 'Mesta' AND BankName = 'BPD Kalimantan Barat UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Kalimantan Selatan UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1154 WHERE Provider = 'Mesta' AND BankName = 'BPD Kalimantan Selatan UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Kalimantan Timur UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1155 WHERE Provider = 'Mesta' AND BankName = 'BPD Kalimantan Timur UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Riau Dan Kepri UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1156 WHERE Provider = 'Mesta' AND BankName = 'BPD Riau Dan Kepri UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Sulawesi Tengah Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1157 WHERE Provider = 'Mesta' AND BankName = 'BPD Sulawesi Tengah Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Sulselbar UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1158 WHERE Provider = 'Mesta' AND BankName = 'BPD Sulselbar UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Sumatera Barat Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1159 WHERE Provider = 'Mesta' AND BankName = 'BPD Sumatera Barat Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Sumsel Dan Babel UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1160 WHERE Provider = 'Mesta' AND BankName = 'BPD Sumsel Dan Babel UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BPD Sumut UUS Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1161 WHERE Provider = 'Mesta' AND BankName = 'BPD Sumut UUS Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Centratama Nasional Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1162 WHERE Provider = 'Mesta' AND BankName = 'Centratama Nasional Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Deutsche Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1163 WHERE Provider = 'Mesta' AND BankName = 'Deutsche Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Hongkong and Shanghai Bank Corporation (HSBC)UUS' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1164 WHERE Provider = 'Mesta' AND BankName = 'Hongkong and Shanghai Bank Corporation (HSBC)UUS' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HSBC' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1165 WHERE Provider = 'Mesta' AND BankName = 'HSBC' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'JP Morgan Chase Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1166 WHERE Provider = 'Mesta' AND BankName = 'JP Morgan Chase Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Mandiri Taspen Pos' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1167 WHERE Provider = 'Mesta' AND BankName = 'Mandiri Taspen Pos' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Nobubank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1168 WHERE Provider = 'Mesta' AND BankName = 'Nobubank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Prima Master Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1169 WHERE Provider = 'Mesta' AND BankName = 'Prima Master Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Royal Bank of Scotland (RBS) Bank' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1170 WHERE Provider = 'Mesta' AND BankName = 'Royal Bank of Scotland (RBS) Bank' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Telkomsel T-Cash' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1171 WHERE Provider = 'Mesta' AND BankName = 'Telkomsel T-Cash' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'TELKOMSEL TCASH' AND Country = 'Indonesia')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1172 WHERE Provider = 'Mesta' AND BankName = 'TELKOMSEL TCASH' AND Country = 'Indonesia';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'AB BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1614 WHERE Provider = 'Mesta' AND BankName = 'AB BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'AGRANI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1615 WHERE Provider = 'Mesta' AND BankName = 'AGRANI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'AL-ARAFAH ISLAMI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1616 WHERE Provider = 'Mesta' AND BankName = 'AL-ARAFAH ISLAMI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANGLADESH COMMERCE BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1617 WHERE Provider = 'Mesta' AND BankName = 'BANGLADESH COMMERCE BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANGLADESH KRISHI BANK' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1618 WHERE Provider = 'Mesta' AND BankName = 'BANGLADESH KRISHI BANK' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK AL-FALAH LTD' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1619 WHERE Provider = 'Mesta' AND BankName = 'BANK AL-FALAH LTD' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK ASIA LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1620 WHERE Provider = 'Mesta' AND BankName = 'BANK ASIA LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BASIC BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1621 WHERE Provider = 'Mesta' AND BankName = 'BASIC BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BRAC BANK LTD' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1622 WHERE Provider = 'Mesta' AND BankName = 'BRAC BANK LTD' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'CITI BANK N A' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1623 WHERE Provider = 'Mesta' AND BankName = 'CITI BANK N A' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'COMMERCIAL BANK OF CYLON' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1624 WHERE Provider = 'Mesta' AND BankName = 'COMMERCIAL BANK OF CYLON' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'COMMUNITY BANK BANGLADESH LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1625 WHERE Provider = 'Mesta' AND BankName = 'COMMUNITY BANK BANGLADESH LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'DHAKA BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1626 WHERE Provider = 'Mesta' AND BankName = 'DHAKA BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'DUTCH BANGLA BANK LTD' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1627 WHERE Provider = 'Mesta' AND BankName = 'DUTCH BANGLA BANK LTD' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'EASTERN BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1628 WHERE Provider = 'Mesta' AND BankName = 'EASTERN BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'EXIM BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1629 WHERE Provider = 'Mesta' AND BankName = 'EXIM BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'FIRST SECURITY ISLAMI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1630 WHERE Provider = 'Mesta' AND BankName = 'FIRST SECURITY ISLAMI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HABIB BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1631 WHERE Provider = 'Mesta' AND BankName = 'HABIB BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HONGKONG & SHANGHAI BANKING CORP.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1632 WHERE Provider = 'Mesta' AND BankName = 'HONGKONG & SHANGHAI BANKING CORP.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ICB ISLAMIC BANK LTD' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1633 WHERE Provider = 'Mesta' AND BankName = 'ICB ISLAMIC BANK LTD' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'IFIC BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1634 WHERE Provider = 'Mesta' AND BankName = 'IFIC BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ISLAMI BANK BANGLDESH LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1635 WHERE Provider = 'Mesta' AND BankName = 'ISLAMI BANK BANGLDESH LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'JAMUNA BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1636 WHERE Provider = 'Mesta' AND BankName = 'JAMUNA BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'JANATA BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1637 WHERE Provider = 'Mesta' AND BankName = 'JANATA BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MEGHNA BANK LIMITED' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1638 WHERE Provider = 'Mesta' AND BankName = 'MEGHNA BANK LIMITED' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MERCANTILE BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1639 WHERE Provider = 'Mesta' AND BankName = 'MERCANTILE BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MIDLAND BANK LIMITED' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1640 WHERE Provider = 'Mesta' AND BankName = 'MIDLAND BANK LIMITED' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MUTUAL TRUST BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1641 WHERE Provider = 'Mesta' AND BankName = 'MUTUAL TRUST BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NATIONAL BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1642 WHERE Provider = 'Mesta' AND BankName = 'NATIONAL BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NATIONAL BANK OF PAKISTAN' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1643 WHERE Provider = 'Mesta' AND BankName = 'NATIONAL BANK OF PAKISTAN' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NATIONAL CREDIT AND COMMERCE BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1644 WHERE Provider = 'Mesta' AND BankName = 'NATIONAL CREDIT AND COMMERCE BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NRB BANK LIMITED' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1645 WHERE Provider = 'Mesta' AND BankName = 'NRB BANK LIMITED' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NRB COMMERCIAL BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1646 WHERE Provider = 'Mesta' AND BankName = 'NRB COMMERCIAL BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ONE BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1647 WHERE Provider = 'Mesta' AND BankName = 'ONE BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'PADMA BANK LIMITED' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1648 WHERE Provider = 'Mesta' AND BankName = 'PADMA BANK LIMITED' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'PRIME BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1649 WHERE Provider = 'Mesta' AND BankName = 'PRIME BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'PUBALI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1650 WHERE Provider = 'Mesta' AND BankName = 'PUBALI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'RAJSHAHI KRISHI UNNAYAN BANK' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1651 WHERE Provider = 'Mesta' AND BankName = 'RAJSHAHI KRISHI UNNAYAN BANK' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'RUPALI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1652 WHERE Provider = 'Mesta' AND BankName = 'RUPALI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SBAC BANK LIMITED' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1653 WHERE Provider = 'Mesta' AND BankName = 'SBAC BANK LIMITED' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SHAHJALAL ISLAMI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1654 WHERE Provider = 'Mesta' AND BankName = 'SHAHJALAL ISLAMI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SHIMANTO BANK' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1655 WHERE Provider = 'Mesta' AND BankName = 'SHIMANTO BANK' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SOCIAL ISLAMI BANK LTD' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1656 WHERE Provider = 'Mesta' AND BankName = 'SOCIAL ISLAMI BANK LTD' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SONALI BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1657 WHERE Provider = 'Mesta' AND BankName = 'SONALI BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SOUTH EAST BANK LTD' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1658 WHERE Provider = 'Mesta' AND BankName = 'SOUTH EAST BANK LTD' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STANDARD BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1659 WHERE Provider = 'Mesta' AND BankName = 'STANDARD BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STANDARD CHARTERED BANK' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1660 WHERE Provider = 'Mesta' AND BankName = 'STANDARD CHARTERED BANK' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STATE BANK OF INDIA' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1661 WHERE Provider = 'Mesta' AND BankName = 'STATE BANK OF INDIA' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'THE CITY BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1662 WHERE Provider = 'Mesta' AND BankName = 'THE CITY BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'THE PREMIER BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1663 WHERE Provider = 'Mesta' AND BankName = 'THE PREMIER BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'TRUST BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1664 WHERE Provider = 'Mesta' AND BankName = 'TRUST BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'UNION BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1665 WHERE Provider = 'Mesta' AND BankName = 'UNION BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'UNITED COMMERCIAL BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1666 WHERE Provider = 'Mesta' AND BankName = 'UNITED COMMERCIAL BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'UTTARA BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1667 WHERE Provider = 'Mesta' AND BankName = 'UTTARA BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'WOORI BANK' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1668 WHERE Provider = 'Mesta' AND BankName = 'WOORI BANK' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANGLADESH DEVELOPMENT BANK LTD.' AND Country = 'Bangladesh')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1669 WHERE Provider = 'Mesta' AND BankName = 'BANGLADESH DEVELOPMENT BANK LTD.' AND Country = 'Bangladesh';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BARCLAYS BANK' AND Country = 'Pakistan') 
BEGIN
UPDATE Master.BankProviders SET MestaBankCode = 1921 WHERE Provider = 'Mesta' AND BankName = 'BARCLAYS BANK' AND Country = 'Pakistan'; 
END 
GO 

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BURJ BANK LIMITED' AND Country = 'Pakistan')
BEGIN
UPDATE Master.BankProviders SET MestaBankCode = 1922 WHERE Provider = 'Mesta' AND BankName = 'BURJ BANK LIMITED' AND Country = 'Pakistan'; 
END 
GO 

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'AL BARAKA BANK LIMITED' AND Country = 'Pakistan')
BEGIN
UPDATE Master.BankProviders SET MestaBankCode = 1912 WHERE Provider = 'Mesta' AND BankName = 'AL BARAKA BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ALLIED BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1913 WHERE Provider = 'Mesta' AND BankName = 'ALLIED BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'APNA MICROFINANCE BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1914 WHERE Provider = 'Mesta' AND BankName = 'APNA MICROFINANCE BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ASKARI BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1915 WHERE Provider = 'Mesta' AND BankName = 'ASKARI BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK AL-HABIB LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1916 WHERE Provider = 'Mesta' AND BankName = 'BANK AL-HABIB LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK ALFALAH LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1917 WHERE Provider = 'Mesta' AND BankName = 'BANK ALFALAH LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK ISLAMI PAKISTAN LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1918 WHERE Provider = 'Mesta' AND BankName = 'BANK ISLAMI PAKISTAN LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK OF AZAD JAMMU AND KASHMIR' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1919 WHERE Provider = 'Mesta' AND BankName = 'BANK OF AZAD JAMMU AND KASHMIR' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK OF KHYBER' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1920 WHERE Provider = 'Mesta' AND BankName = 'BANK OF KHYBER' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'CITIBANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1923 WHERE Provider = 'Mesta' AND BankName = 'CITIBANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'DEUTSCHE BANK AG' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1924 WHERE Provider = 'Mesta' AND BankName = 'DEUTSCHE BANK AG' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'DUBAI ISLAMIC BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1925 WHERE Provider = 'Mesta' AND BankName = 'DUBAI ISLAMIC BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'FAYSAL BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1926 WHERE Provider = 'Mesta' AND BankName = 'FAYSAL BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'FINCA MICROFINANCE BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1927 WHERE Provider = 'Mesta' AND BankName = 'FINCA MICROFINANCE BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'FIRST WOMEN BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1928 WHERE Provider = 'Mesta' AND BankName = 'FIRST WOMEN BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HABIB BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1929 WHERE Provider = 'Mesta' AND BankName = 'HABIB BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HABIB METROPOLITAN BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1930 WHERE Provider = 'Mesta' AND BankName = 'HABIB METROPOLITAN BANK LIMITED' AND Country = 'Pakistan';
END
GO


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ICBC' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1931 WHERE Provider = 'Mesta' AND BankName = 'ICBC' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'JS BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1932 WHERE Provider = 'Mesta' AND BankName = 'JS BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'KASB BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1933 WHERE Provider = 'Mesta' AND BankName = 'KASB BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'KHUSHHALI BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1934 WHERE Provider = 'Mesta' AND BankName = 'KHUSHHALI BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MCB BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1935 WHERE Provider = 'Mesta' AND BankName = 'MCB BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MCB ISLAMIC BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1936 WHERE Provider = 'Mesta' AND BankName = 'MCB ISLAMIC BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MEEZAN BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1937 WHERE Provider = 'Mesta' AND BankName = 'MEEZAN BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MOBILINK MICROFINANCE BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1938 WHERE Provider = 'Mesta' AND BankName = 'MOBILINK MICROFINANCE BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NATIONAL BANK OF PAKISTAN LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1939 WHERE Provider = 'Mesta' AND BankName = 'NATIONAL BANK OF PAKISTAN LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NIB BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1940 WHERE Provider = 'Mesta' AND BankName = 'NIB BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NRSP' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1941 WHERE Provider = 'Mesta' AND BankName = 'NRSP' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SAMBA BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1942 WHERE Provider = 'Mesta' AND BankName = 'SAMBA BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SILK BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1943 WHERE Provider = 'Mesta' AND BankName = 'SILK BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SINDH BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1944 WHERE Provider = 'Mesta' AND BankName = 'SINDH BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SONERI BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1945 WHERE Provider = 'Mesta' AND BankName = 'SONERI BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STANDARD CHARTERED BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1946 WHERE Provider = 'Mesta' AND BankName = 'STANDARD CHARTERED BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SUMMIT BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1947 WHERE Provider = 'Mesta' AND BankName = 'SUMMIT BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'TAMEER BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1948 WHERE Provider = 'Mesta' AND BankName = 'TAMEER BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'THE BANK OF PUNJAB' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1949 WHERE Provider = 'Mesta' AND BankName = 'THE BANK OF PUNJAB' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'U MICROFINANCE BANK' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1950 WHERE Provider = 'Mesta' AND BankName = 'U MICROFINANCE BANK' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'UNITED BANK LIMITED' AND Country = 'Pakistan')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1951 WHERE Provider = 'Mesta' AND BankName = 'UNITED BANK LIMITED' AND Country = 'Pakistan';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'BANK OF CEYLON' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1722 WHERE Provider = 'Mesta' AND BankName = 'BANK OF CEYLON' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STANDARD CHARTERED BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1723 WHERE Provider = 'Mesta' AND BankName = 'STANDARD CHARTERED BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'CITIBANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1724 WHERE Provider = 'Mesta' AND BankName = 'CITIBANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HABIB BANK LAKE VIEW' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1725 WHERE Provider = 'Mesta' AND BankName = 'HABIB BANK LAKE VIEW' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HATTON NATIONAL BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1726 WHERE Provider = 'Mesta' AND BankName = 'HATTON NATIONAL BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HONGKONG SHANGHAI BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1727 WHERE Provider = 'Mesta' AND BankName = 'HONGKONG SHANGHAI BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'INDIAN BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1728 WHERE Provider = 'Mesta' AND BankName = 'INDIAN BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'INDIAN OVERSEAS BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1729 WHERE Provider = 'Mesta' AND BankName = 'INDIAN OVERSEAS BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'PEOPLES BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1730 WHERE Provider = 'Mesta' AND BankName = 'PEOPLES BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STATE BANK OF INDIA' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1731 WHERE Provider = 'Mesta' AND BankName = 'STATE BANK OF INDIA' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NATIONS TRUST BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1732 WHERE Provider = 'Mesta' AND BankName = 'NATIONS TRUST BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'DEUTSCHE BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1733 WHERE Provider = 'Mesta' AND BankName = 'DEUTSCHE BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'National Development BANK PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1734 WHERE Provider = 'Mesta' AND BankName = 'National Development BANK PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'MCB BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1735 WHERE Provider = 'Mesta' AND BankName = 'MCB BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SEYLAN BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1736 WHERE Provider = 'Mesta' AND BankName = 'SEYLAN BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'PUBLIC BANK BERHAD' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1737 WHERE Provider = 'Mesta' AND BankName = 'PUBLIC BANK BERHAD' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'UNION BANK - COLOMBO' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1738 WHERE Provider = 'Mesta' AND BankName = 'UNION BANK - COLOMBO' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'PAN ASIA BANK LTD' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1739 WHERE Provider = 'Mesta' AND BankName = 'PAN ASIA BANK LTD' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'KOREA EXCHANGE BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1740 WHERE Provider = 'Mesta' AND BankName = 'KOREA EXCHANGE BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SOCIETE GENERALE' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1741 WHERE Provider = 'Mesta' AND BankName = 'SOCIETE GENERALE' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'ICICI BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1742 WHERE Provider = 'Mesta' AND BankName = 'ICICI BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SCOTIA BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1743 WHERE Provider = 'Mesta' AND BankName = 'SCOTIA BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'DFCC VARDHANA BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1744 WHERE Provider = 'Mesta' AND BankName = 'DFCC VARDHANA BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'AMANA BANK LIMITED' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1745 WHERE Provider = 'Mesta' AND BankName = 'AMANA BANK LIMITED' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'AXIS BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1746 WHERE Provider = 'Mesta' AND BankName = 'AXIS BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'REGIONAL RURAL DEV. BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1747 WHERE Provider = 'Mesta' AND BankName = 'REGIONAL RURAL DEV. BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'NATIONAL SAVINGS BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1748 WHERE Provider = 'Mesta' AND BankName = 'NATIONAL SAVINGS BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'SANASA DEVELOPMENT BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1749 WHERE Provider = 'Mesta' AND BankName = 'SANASA DEVELOPMENT BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HDFC BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1750 WHERE Provider = 'Mesta' AND BankName = 'HDFC BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'CITIZENS DEV BUSINESS FINANCE' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1751 WHERE Provider = 'Mesta' AND BankName = 'CITIZENS DEV BUSINESS FINANCE' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'REGIONAL DEVELOPMENT BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1752 WHERE Provider = 'Mesta' AND BankName = 'REGIONAL DEVELOPMENT BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'STATE MORTGAGE and INVESTMENT BANK' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1753 WHERE Provider = 'Mesta' AND BankName = 'STATE MORTGAGE and INVESTMENT BANK' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Cargills Bank Limited' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1754 WHERE Provider = 'Mesta' AND BankName = 'Cargills Bank Limited' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'LB Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1755 WHERE Provider = 'Mesta' AND BankName = 'LB Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Senkadagala Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1756 WHERE Provider = 'Mesta' AND BankName = 'Senkadagala Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Commercial Leasing and Finance' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1757 WHERE Provider = 'Mesta' AND BankName = 'Commercial Leasing and Finance' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Vallibel Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1758 WHERE Provider = 'Mesta' AND BankName = 'Vallibel Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Central Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1759 WHERE Provider = 'Mesta' AND BankName = 'Central Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Kanrich Finance Limited' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1760 WHERE Provider = 'Mesta' AND BankName = 'Kanrich Finance Limited' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Lanka Orix Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1761 WHERE Provider = 'Mesta' AND BankName = 'Lanka Orix Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Central Bank of Sri Lanka' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1762 WHERE Provider = 'Mesta' AND BankName = 'Central Bank of Sri Lanka' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Sampath Bank PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1763 WHERE Provider = 'Mesta' AND BankName = 'Sampath Bank PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Commercial Bank PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1764 WHERE Provider = 'Mesta' AND BankName = 'Commercial Bank PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Alliance Finance Company PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1765 WHERE Provider = 'Mesta' AND BankName = 'Alliance Finance Company PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Merchant Bank of Sri Lanka & Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1766 WHERE Provider = 'Mesta' AND BankName = 'Merchant Bank of Sri Lanka & Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'HNB Grameen Finance Limited' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1767 WHERE Provider = 'Mesta' AND BankName = 'HNB Grameen Finance Limited' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Mercantile Investment and Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1768 WHERE Provider = 'Mesta' AND BankName = 'Mercantile Investment and Finance PLC' AND Country = 'Sri Lanka';
END
GO

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND BankName = 'Peoples Leasing & Finance PLC' AND Country = 'Sri Lanka')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = 1769 WHERE Provider = 'Mesta' AND BankName = 'Peoples Leasing & Finance PLC' AND Country = 'Sri Lanka';
END
GO



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'AXIS BANK' AND Provider = 'mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1205' WHERE Country = 'India'  AND BankName = 'AXIS BANK'  AND Provider = 'mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE JALGAON PEOPELS COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1289' WHERE Country = 'India'  AND BankName = 'THE JALGAON PEOPELS COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END


IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'AUSTRALIA AND NEW ZEALAND BANKING GROUP LIMITED' AND Provider = 'Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1290' WHERE Country = 'India'  AND BankName = 'AUSTRALIA AND NEW ZEALAND BANKING GROUP LIMITED'  AND Provider = 'Mesta, Easylink';
END


IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'DEOGIRI NAGARI SAHAKARI BANK LTD. AURANGABAD' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1291' WHERE Country = 'India'  AND BankName = 'DEOGIRI NAGARI SAHAKARI BANK LTD. AURANGABAD'  AND Provider = 'Mesta';
END




IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'SURYODAY SMALL FINANCE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1292' WHERE Country = 'India'  AND BankName = 'SURYODAY SMALL FINANCE BANK LIMITED'  AND Provider = 'Mesta';
END



IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE MUMBAI DISTRICT CENTRAL COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1293' WHERE Country = 'India'  AND BankName = 'THE MUMBAI DISTRICT CENTRAL COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END



IF EXISTS ( SELECT 1  FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'BANDHAN BANK LIMITED' AND Provider = 'Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1294' WHERE Country = 'India'  AND BankName = 'BANDHAN BANK LIMITED'  AND Provider = 'Mesta, Easylink';
END


IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'IDBI Bank' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1295' WHERE Country = 'India'  AND BankName = 'IDBI Bank'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE A.P. MAHESH COOPERATIVE URBAN BANK LIMITED' AND Provider = 'Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1296' WHERE Country = 'India'  AND BankName = 'THE A.P. MAHESH COOPERATIVE URBAN BANK LIMITED'  AND Provider = 'Mesta, Easylink';
END


IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE KANGRA CENTRAL COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1297' WHERE Country = 'India'  AND BankName = 'THE KANGRA CENTRAL COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'SOCIETE GENERALE' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1298' WHERE Country = 'India'  AND BankName = 'SOCIETE GENERALE'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'FIRSTRAND BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1299' WHERE Country = 'India'  AND BankName = 'FIRSTRAND BANK LIMITED'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'INDUSTRIAL BANK OF KOREA' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1300' WHERE Country = 'India'  AND BankName = 'INDUSTRIAL BANK OF KOREA'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Shivalik Small Finance Bank Limited' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1301' WHERE Country = 'India'  AND BankName = 'Shivalik Small Finance Bank Limited'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'CREDIT AGRICOLE CORPORATE AND INVESTMENT BANK' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1302' WHERE Country = 'India'  AND BankName = 'CREDIT AGRICOLE CORPORATE AND INVESTMENT BANK'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Karnataka Bank Ltd' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1303' WHERE Country = 'India'  AND BankName = 'Karnataka Bank Ltd'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Shamrao Vitthal Co-operative Bank' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1304' WHERE Country = 'India'  AND BankName = 'Shamrao Vitthal Co-operative Bank'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Ujjivan Small Finance Bank Limited' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1305' WHERE Country = 'India'  AND BankName = 'Ujjivan Small Finance Bank Limited'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'NUTAN NAGARIK SAHAKARI BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1306' WHERE Country = 'India'  AND BankName = 'NUTAN NAGARIK SAHAKARI BANK LIMITED'  AND Provider = 'Mesta';
END



IF EXISTS ( SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'SAMARTH SAHAKARI BANK LTD' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1307' WHERE Country = 'India'  AND BankName = 'SAMARTH SAHAKARI BANK LTD'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE VARACHHA COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1308' WHERE Country = 'India'  AND BankName = 'THE VARACHHA COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'KARNATAKA GRAMIN BANK' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1309' WHERE Country = 'India'  AND BankName = 'KARNATAKA GRAMIN BANK'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'The Malkapur Urban Co Operative Bank Ltd Malkapur' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1310' WHERE Country = 'India'  AND BankName = 'The Malkapur Urban Co Operative Bank Ltd Malkapur'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Rajnandgaon District Central Co-operative Bank Ltd' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1311' WHERE Country = 'India'  AND BankName = 'Rajnandgaon District Central Co-operative Bank Ltd'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'SUMITOMO MITSUI BANKING CORPORATION' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1312' WHERE Country = 'India'  AND BankName = 'SUMITOMO MITSUI BANKING CORPORATION'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'IndusInd Bank' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1313' WHERE Country = 'India'  AND BankName = 'IndusInd Bank'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'NAGAR URBAN CO OPERATIVE BANK' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1314' WHERE Country = 'India'  AND BankName = 'NAGAR URBAN CO OPERATIVE BANK'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'GS Mahanagar Co-operative Bank Limited, Mumbai' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1315' WHERE Country = 'India'  AND BankName = 'GS Mahanagar Co-operative Bank Limited, Mumbai'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE RAJASTHAN STATE COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1316' WHERE Country = 'India'  AND BankName = 'THE RAJASTHAN STATE COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'BHARAT COOPERATIVE BANK MUMBAI LIMITED' AND Provider = 'Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1317' WHERE Country = 'India'  AND BankName = 'BHARAT COOPERATIVE BANK MUMBAI LIMITED'  AND Provider = 'Mesta, Easylink';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'NSDL Payments Bank Limited' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1318' WHERE Country = 'India'  AND BankName = 'NSDL Payments Bank Limited'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Union Bank of India' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1319' WHERE Country = 'India'  AND BankName = 'Union Bank of India'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE SURAT DISTRICT COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1320' WHERE Country = 'India'  AND BankName = 'THE SURAT DISTRICT COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'THE GREATER BOMBAY COOPERATIVE BANK LIMITED' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1321' WHERE Country = 'India'  AND BankName = 'THE GREATER BOMBAY COOPERATIVE BANK LIMITED'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'Punjab National Bank' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1322' WHERE Country = 'India'  AND BankName = 'Punjab National Bank'  AND Provider = 'Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country = 'India' AND BankName = 'UTKARSH SMALL FINANCE BANK' AND Provider = 'Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode = '1323' WHERE Country = 'India'  AND BankName = 'UTKARSH SMALL FINANCE BANK'  AND Provider = 'Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='PAYTM PAYMENTS BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1324' WHERE Country='India' AND BankName='PAYTM PAYMENTS BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='FINCARE SMALL FINANCE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1325' WHERE Country='India' AND BankName='FINCARE SMALL FINANCE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE GUJARAT STATE COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1326' WHERE Country='India' AND BankName='THE GUJARAT STATE COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='VASAI JANATA SAHAKARI BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1327' WHERE Country='India' AND BankName='VASAI JANATA SAHAKARI BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='CAPITAL SMALL FINANCE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1328' WHERE Country='India' AND BankName='CAPITAL SMALL FINANCE BANK LIMITED' AND Provider='Mesta, Easylink';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='RAJGURUNAGAR SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1329' WHERE Country='India' AND BankName='RAJGURUNAGAR SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE TAMIL NADU STATE APEX COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1330' WHERE Country='India' AND BankName='THE TAMIL NADU STATE APEX COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='NORTH EAST SMALL FINANCE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1331' WHERE Country='India' AND BankName='NORTH EAST SMALL FINANCE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Yes Bank Ltd' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1332' WHERE Country='India' AND BankName='Yes Bank Ltd' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE WEST BENGAL STATE COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1333' WHERE Country='India' AND BankName='THE WEST BENGAL STATE COOPERATIVE BANK' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SUTEX COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1334' WHERE Country='India' AND BankName='SUTEX COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='AIRTEL PAYMENTS BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1335' WHERE Country='India' AND BankName='AIRTEL PAYMENTS BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DOMBIVLI NAGARI SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1336' WHERE Country='India' AND BankName='DOMBIVLI NAGARI SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='PUNJAB AND SIND BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1337' WHERE Country='India' AND BankName='PUNJAB AND SIND BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ING Vysya Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1338' WHERE Country='India' AND BankName='ING Vysya Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE NASIK MERCHANTS COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1339' WHERE Country='India' AND BankName='THE NASIK MERCHANTS COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END



IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SHIKSHAK SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1340' WHERE Country='India' AND BankName='SHIKSHAK SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DENA BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1341' WHERE Country='India' AND BankName='DENA BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='CTBC BANK CO LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1342' WHERE Country='India' AND BankName='CTBC BANK CO LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Irinjalakuda Town Co-Operative Bank Ltd' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1343' WHERE Country='India' AND BankName='Irinjalakuda Town Co-Operative Bank Ltd' AND Provider='Mesta';
END





IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='HDFC BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1344' WHERE Country='India' AND BankName='HDFC BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='RABOBANK INTERNATIONAL' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1345' WHERE Country='India' AND BankName='RABOBANK INTERNATIONAL' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='EMIRATES NBD BANK P J S C' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1346' WHERE Country='India' AND BankName='EMIRATES NBD BANK P J S C' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Tamilnad Mercantile Bank Ltd.' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1347' WHERE Country='India' AND BankName='Tamilnad Mercantile Bank Ltd.' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='CSB BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1348' WHERE Country='India' AND BankName='CSB BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DURGAPUR STEEL PEOPLES CO-OPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1349' WHERE Country='India' AND BankName='DURGAPUR STEEL PEOPLES CO-OPERATIVE BANK LTD' AND Provider='Mesta';
END




IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SBM BANK INDIA LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1350' WHERE Country='India' AND BankName='SBM BANK INDIA LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE ANDHRA PRADESH STATE COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1351' WHERE Country='India' AND BankName='THE ANDHRA PRADESH STATE COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='MAHARASHTRA STATE COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1352' WHERE Country='India' AND BankName='MAHARASHTRA STATE COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='RAJARAMBAPU SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1353' WHERE Country='India' AND BankName='RAJARAMBAPU SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BANK OF CEYLON' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1354' WHERE Country='India' AND BankName='BANK OF CEYLON' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='HSBC BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1355' WHERE Country='India' AND BankName='HSBC BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BARCLAYS BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1356' WHERE Country='India' AND BankName='BARCLAYS BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE BARAMATI SAHAKARI BANK LTD' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1357' WHERE Country='India' AND BankName='THE BARAMATI SAHAKARI BANK LTD' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Bank of Baroda' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1358' WHERE Country='India' AND BankName='Bank of Baroda' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SANT SOPANKAKA SAHAKARI BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1359' WHERE Country='India' AND BankName='SANT SOPANKAKA SAHAKARI BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE NAINITAL BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1360' WHERE Country='India' AND BankName='THE NAINITAL BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='CITIZEN CREDIT COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1361' WHERE Country='India' AND BankName='CITIZEN CREDIT COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='STANDARD CHARTERED BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1362' WHERE Country='India' AND BankName='STANDARD CHARTERED BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Syndicate Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1363' WHERE Country='India' AND BankName='Syndicate Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BASSEIN CATHOLIC COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1364' WHERE Country='India' AND BankName='BASSEIN CATHOLIC COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SOLAPUR JANATA SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1365' WHERE Country='India' AND BankName='SOLAPUR JANATA SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='INDUSTRIAL AND COMMERCIAL BANK OF CHINA LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1366' WHERE Country='India' AND BankName='INDUSTRIAL AND COMMERCIAL BANK OF CHINA LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Laxmi Vilas Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1367' WHERE Country='India' AND BankName='Laxmi Vilas Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='NATIONAL BANK FOR AGRICULTURE AND RURAL DEVELOPMENT' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1368' WHERE Country='India' AND BankName='NATIONAL BANK FOR AGRICULTURE AND RURAL DEVELOPMENT' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='TELANGANA STATE COOP APEX BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1369' WHERE Country='India' AND BankName='TELANGANA STATE COOP APEX BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='HARYANA STATE COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1370' WHERE Country='India' AND BankName='HARYANA STATE COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KOOKMIN BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1371' WHERE Country='India' AND BankName='KOOKMIN BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='RBL Bank Limited' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1372' WHERE Country='India' AND BankName='RBL Bank Limited' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE KURMANCHAL NAGAR SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1373' WHERE Country='India' AND BankName='THE KURMANCHAL NAGAR SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='IDUKKI DISTRICT CO OPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1374' WHERE Country='India' AND BankName='IDUKKI DISTRICT CO OPERATIVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KALLAPPANNA AWADE ICHALKARANJI JANATA SAHAKARI BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1375' WHERE Country='India' AND BankName='KALLAPPANNA AWADE ICHALKARANJI JANATA SAHAKARI BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Karur Vysya Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1376' WHERE Country='India' AND BankName='Karur Vysya Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SARASWAT COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1377' WHERE Country='India' AND BankName='SARASWAT COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE UDAIPUR URBAN CO OPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1378' WHERE Country='India' AND BankName='THE UDAIPUR URBAN CO OPERATIVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='UNITED OVERSEAS BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1379' WHERE Country='India' AND BankName='UNITED OVERSEAS BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DOHA BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1380' WHERE Country='India' AND BankName='DOHA BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ESAF SMALL FINANCE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1381' WHERE Country='India' AND BankName='ESAF SMALL FINANCE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE THANE DISTRICT CENTRAL COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1382' WHERE Country='India' AND BankName='THE THANE DISTRICT CENTRAL COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ABHYUDAYA COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1383' WHERE Country='India' AND BankName='ABHYUDAYA COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Jammu and Kashmir Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1384' WHERE Country='India' AND BankName='Jammu and Kashmir Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='FIRST ABU DHABI BANK PJSC' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1385' WHERE Country='India' AND BankName='FIRST ABU DHABI BANK PJSC' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE DELHI STATE COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1386' WHERE Country='India' AND BankName='THE DELHI STATE COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='AMBARNATH JAIHIND COOP BANK LTD AMBARNATH' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1387' WHERE Country='India' AND BankName='AMBARNATH JAIHIND COOP BANK LTD AMBARNATH' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='AKOLA JANATA COMMERCIAL COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1388' WHERE Country='India' AND BankName='AKOLA JANATA COMMERCIAL COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Allahabad Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1389' WHERE Country='India' AND BankName='Allahabad Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Deutsche Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1390' WHERE Country='India' AND BankName='Deutsche Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='PT BANK MAYBANK INDONESIA TBK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1391' WHERE Country='India' AND BankName='PT BANK MAYBANK INDONESIA TBK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE PANDHARPUR URBAN CO OP. BANK LTD. PANDHARPUR' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1392' WHERE Country='India' AND BankName='THE PANDHARPUR URBAN CO OP. BANK LTD. PANDHARPUR' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='United Bank of India' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1393' WHERE Country='India' AND BankName='United Bank of India' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Vijaya Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1394' WHERE Country='India' AND BankName='Vijaya Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='South Indian Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1395' WHERE Country='India' AND BankName='South Indian Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='GURGAON GRAMIN BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1396' WHERE Country='India' AND BankName='GURGAON GRAMIN BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JANASEVA SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1397' WHERE Country='India' AND BankName='JANASEVA SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='MASHREQBANK PSC' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1398' WHERE Country='India' AND BankName='MASHREQBANK PSC' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DCB BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1399' WHERE Country='India' AND BankName='DCB BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE THANE BHARAT SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1400' WHERE Country='India' AND BankName='THE THANE BHARAT SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE ZOROASTRIAN COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1401' WHERE Country='India' AND BankName='THE ZOROASTRIAN COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='MIZUHO BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1402' WHERE Country='India' AND BankName='MIZUHO BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='B N P PARIBAS' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1403' WHERE Country='India' AND BankName='B N P PARIBAS' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SHRI CHHATRAPATI RAJASHRI SHAHU URBAN COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1404' WHERE Country='India' AND BankName='SHRI CHHATRAPATI RAJASHRI SHAHU URBAN COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='VASAI VIKAS SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1405' WHERE Country='India' AND BankName='VASAI VIKAS SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='STATE BANK OF TRAVANCORE' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1406' WHERE Country='India' AND BankName='STATE BANK OF TRAVANCORE' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='The Pusad Urban Cooperative Bank Ltd Pusad' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1407' WHERE Country='India' AND BankName='The Pusad Urban Cooperative Bank Ltd Pusad' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KEB Hana Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1408' WHERE Country='India' AND BankName='KEB Hana Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='IDFC First Bank Ltd' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1409' WHERE Country='India' AND BankName='IDFC First Bank Ltd' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SBER BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1410' WHERE Country='India' AND BankName='SBER BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='QATAR NATIONAL BANK SAQ' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1411' WHERE Country='India' AND BankName='QATAR NATIONAL BANK SAQ' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Bank of India' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1412' WHERE Country='India' AND BankName='Bank of India' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ANDHRA PRADESH GRAMEENA VIKAS BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1413' WHERE Country='India' AND BankName='ANDHRA PRADESH GRAMEENA VIKAS BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DBS BANK INDIA LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1414' WHERE Country='India' AND BankName='DBS BANK INDIA LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Oriental Bank of Commerce' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1415' WHERE Country='India' AND BankName='Oriental Bank of Commerce' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='CREDIT SUISEE AG' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1416' WHERE Country='India' AND BankName='CREDIT SUISEE AG' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JIO PAYMENTS BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1417' WHERE Country='India' AND BankName='JIO PAYMENTS BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='CITI BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1418' WHERE Country='India' AND BankName='CITI BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JP MORGAN BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1419' WHERE Country='India' AND BankName='JP MORGAN BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='NKGSB COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1420' WHERE Country='India' AND BankName='NKGSB COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Dhanlaxmi Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1421' WHERE Country='India' AND BankName='Dhanlaxmi Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ANDHRA PRAGATHI GRAMEENA BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1422' WHERE Country='India' AND BankName='ANDHRA PRAGATHI GRAMEENA BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Indian Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1423' WHERE Country='India' AND BankName='Indian Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Federal Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1424' WHERE Country='India' AND BankName='Federal Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE SURATH PEOPLES COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1425' WHERE Country='India' AND BankName='THE SURATH PEOPLES COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KOZHIKODE DISTRICT COOPERATIAVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1426' WHERE Country='India' AND BankName='KOZHIKODE DISTRICT COOPERATIAVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='AU SMALL FINANCE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1427' WHERE Country='India' AND BankName='AU SMALL FINANCE BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='TJSB SAHAKARI BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1428' WHERE Country='India' AND BankName='TJSB SAHAKARI BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='The Vijay Co Operative Bank Limited' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1429' WHERE Country='India' AND BankName='The Vijay Co Operative Bank Limited' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='INDIA POST PAYMENT BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1430' WHERE Country='India' AND BankName='INDIA POST PAYMENT BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ZILA SAHAKRI BANK LIMITED GHAZIABAD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1431' WHERE Country='India' AND BankName='ZILA SAHAKRI BANK LIMITED GHAZIABAD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE KARAD URBAN COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1432' WHERE Country='India' AND BankName='THE KARAD URBAN COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='UCO Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1433' WHERE Country='India' AND BankName='UCO Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='City Union Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1434' WHERE Country='India' AND BankName='City Union Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='TUMKUR GRAIN MERCHANTS COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1435' WHERE Country='India' AND BankName='TUMKUR GRAIN MERCHANTS COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JANAKALYAN SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1436' WHERE Country='India' AND BankName='JANAKALYAN SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE SINDHUDURG DISTRICT CENTRAL COOP BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1437' WHERE Country='India' AND BankName='THE SINDHUDURG DISTRICT CENTRAL COOP BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Andhra Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1438' WHERE Country='India' AND BankName='Andhra Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JANATA SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1439' WHERE Country='India' AND BankName='JANATA SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SHINHAN BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1440' WHERE Country='India' AND BankName='SHINHAN BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='HIMACHAL PRADESH STATE COOPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1441' WHERE Country='India' AND BankName='HIMACHAL PRADESH STATE COOPERATIVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='RESERVE BANK OF INDIA' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1442' WHERE Country='India' AND BankName='RESERVE BANK OF INDIA' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='NEW INDIA COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1443' WHERE Country='India' AND BankName='NEW INDIA COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='PRIME COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1444' WHERE Country='India' AND BankName='PRIME COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KAPOL COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1445' WHERE Country='India' AND BankName='KAPOL COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='The Muslim Co-operative Bank Ltd' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1446' WHERE Country='India' AND BankName='The Muslim Co-operative Bank Ltd' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BHAGINI NIVEDITA SAHAKARI BANK LTD PUNE' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1447' WHERE Country='India' AND BankName='BHAGINI NIVEDITA SAHAKARI BANK LTD PUNE' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DMK JAOLI BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1448' WHERE Country='India' AND BankName='DMK JAOLI BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='DEPOSIT INSURANCE AND CREDIT GUARANTEE CORPORATION' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1449' WHERE Country='India' AND BankName='DEPOSIT INSURANCE AND CREDIT GUARANTEE CORPORATION' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KOTAK MAHINDRA BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1450' WHERE Country='India' AND BankName='KOTAK MAHINDRA BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE ROYAL BANK OF SCOTLAND N V' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1451' WHERE Country='India' AND BankName='THE ROYAL BANK OF SCOTLAND N V' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ALMORA URBAN COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1452' WHERE Country='India' AND BankName='ALMORA URBAN COOPERATIVE BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='NAGPUR NAGARIK SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1453' WHERE Country='India' AND BankName='NAGPUR NAGARIK SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE URBAN CO OPERATIVE BANK Ltd No ONE SEVEN FIVE EIGHT PERINTHA' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1454' WHERE Country='India' AND BankName='THE URBAN CO OPERATIVE BANK Ltd No ONE SEVEN FIVE EIGHT PERINTHA' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='The Kerala State Co Operative Bank Ltd' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1455' WHERE Country='India' AND BankName='The Kerala State Co Operative Bank Ltd' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='State Bank of India' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1456' WHERE Country='India' AND BankName='State Bank of India' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THRISSUR DISTRICT CO-OPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1457' WHERE Country='India' AND BankName='THRISSUR DISTRICT CO-OPERATIVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KALUPUR COMMERCIAL COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1458' WHERE Country='India' AND BankName='KALUPUR COMMERCIAL COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='AHMEDABAD MERCANTILE COOPERATIVE BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1459' WHERE Country='India' AND BankName='AHMEDABAD MERCANTILE COOPERATIVE BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ICICI Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1460' WHERE Country='India' AND BankName='ICICI Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='MUFG BANK, LTD' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1461' WHERE Country='India' AND BankName='MUFG BANK, LTD' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE NAVNIRMAN CO-OPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1462' WHERE Country='India' AND BankName='THE NAVNIRMAN CO-OPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE COSMOS CO OPERA0TIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1463' WHERE Country='India' AND BankName='THE COSMOS CO OPERA0TIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KARNATAKA VIKAS GRAMEENA BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1464' WHERE Country='India' AND BankName='KARNATAKA VIKAS GRAMEENA BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE ODISHA STATE CO-OPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1465' WHERE Country='India' AND BankName='THE ODISHA STATE CO-OPERATIVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='AHMEDNAGAR MERCHANTS CO-OP BANK LTD' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1466' WHERE Country='India' AND BankName='AHMEDNAGAR MERCHANTS CO-OP BANK LTD' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JALGAON JANATA SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1467' WHERE Country='India' AND BankName='JALGAON JANATA SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Bank of Maharashtra' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1468' WHERE Country='India' AND BankName='Bank of Maharashtra' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='RAJKOT NAGRIK SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1469' WHERE Country='India' AND BankName='RAJKOT NAGRIK SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Maharashtra Gramin Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1470' WHERE Country='India' AND BankName='Maharashtra Gramin Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SURAT NATIONAL COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1471' WHERE Country='India' AND BankName='SURAT NATIONAL COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Corporation Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1472' WHERE Country='India' AND BankName='Corporation Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BANK OF BAHARAIN AND KUWAIT BSC' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1473' WHERE Country='India' AND BankName='BANK OF BAHARAIN AND KUWAIT BSC' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Saraspur Nagrik Co operative Bank Ltd Saraspur' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1474' WHERE Country='India' AND BankName='Saraspur Nagrik Co operative Bank Ltd Saraspur' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Canara Bank' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1475' WHERE Country='India' AND BankName='Canara Bank' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Indian Overseas Bank' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1476' WHERE Country='India' AND BankName='Indian Overseas Bank' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE MEHSANA URBAN COOPERATIVE BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1477' WHERE Country='India' AND BankName='THE MEHSANA URBAN COOPERATIVE BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='EQUITAS SMALL FINANCE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1478' WHERE Country='India' AND BankName='EQUITAS SMALL FINANCE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE SEVA VIKAS COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1479' WHERE Country='India' AND BankName='THE SEVA VIKAS COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='EXPORT IMPORT BANK OF INDIA' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1480' WHERE Country='India' AND BankName='EXPORT IMPORT BANK OF INDIA' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE KALYAN JANATA SAHAKARI BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1481' WHERE Country='India' AND BankName='THE KALYAN JANATA SAHAKARI BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE MUNICIPAL COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1482' WHERE Country='India' AND BankName='THE MUNICIPAL COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BANK OF AMERICA' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1483' WHERE Country='India' AND BankName='BANK OF AMERICA' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Central Bank of India' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1484' WHERE Country='India' AND BankName='Central Bank of India' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='ABU DHABI COMMERCIAL BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1485' WHERE Country='India' AND BankName='ABU DHABI COMMERCIAL BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE AKOLA DISTRICT CENTRAL COOPERATIVE BANK' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1486' WHERE Country='India' AND BankName='THE AKOLA DISTRICT CENTRAL COOPERATIVE BANK' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE GADCHIROLI DISTRICT CENTRAL COOPERATIVE BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1487' WHERE Country='India' AND BankName='THE GADCHIROLI DISTRICT CENTRAL COOPERATIVE BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='KERALA GRAMIN BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1488' WHERE Country='India' AND BankName='KERALA GRAMIN BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='Shri Veershaiv Co Op Bank Ltd' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1489' WHERE Country='India' AND BankName='Shri Veershaiv Co Op Bank Ltd' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='APNA SAHAKARI BANK LIMITED' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1490' WHERE Country='India' AND BankName='APNA SAHAKARI BANK LIMITED' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='FINO PAYMENTS BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1491' WHERE Country='India' AND BankName='FINO PAYMENTS BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JANASEVA SAHAKARI BANK BORIVLI LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1492' WHERE Country='India' AND BankName='JANASEVA SAHAKARI BANK BORIVLI LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE KARANATAKA STATE COOPERATIVE APEX BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1493' WHERE Country='India' AND BankName='THE KARANATAKA STATE COOPERATIVE APEX BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='JANA SMALL FINANCE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1494' WHERE Country='India' AND BankName='JANA SMALL FINANCE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='SIR M VISVESVARAYA CO OPERATIVE BANK LTD' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1495' WHERE Country='India' AND BankName='SIR M VISVESVARAYA CO OPERATIVE BANK LTD' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='HDFC BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1496' WHERE Country='India' AND BankName='HDFC BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='G P PARSIK BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1497' WHERE Country='India' AND BankName='G P PARSIK BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE VISHWESHWAR SAHAKARI BANK LIMITED' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1498' WHERE Country='India' AND BankName='THE VISHWESHWAR SAHAKARI BANK LIMITED' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='BOMBAY MERCANTILE COOPERATIVE BANK LTD' AND Provider='Mesta, Easylink')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1499' WHERE Country='India' AND BankName='BOMBAY MERCANTILE COOPERATIVE BANK LTD' AND Provider='Mesta, Easylink';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='WOORI BANK' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1500' WHERE Country='India' AND BankName='WOORI BANK' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='THE BANK OF NOVA SCOTIA' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1501' WHERE Country='India' AND BankName='THE BANK OF NOVA SCOTIA' AND Provider='Mesta';
END

IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='India' AND BankName='All banks India' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1502' WHERE Country='India' AND BankName='All banks India' AND Provider='Mesta';
END





IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='BANGKOK BANK PUBLIC COMPANY LIMITED (BBL)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1202' WHERE Country='Thailand' AND BankName='BANGKOK BANK PUBLIC COMPANY LIMITED (BBL)' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='BANK OF AYUDHYA PUBLIC COMPANY LIMITED (BAY)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1203' WHERE Country='Thailand' AND BankName='BANK OF AYUDHYA PUBLIC COMPANY LIMITED (BAY)' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='CIMB THAI BANK PUBLIC COMPANY LIMITED (CIMBT)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1204' WHERE Country='Thailand' AND BankName='CIMB THAI BANK PUBLIC COMPANY LIMITED (CIMBT)' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='KASIKORNBANK PUBLIC COMPANY LIMITED (KBANK)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1206' WHERE Country='Thailand' AND BankName='KASIKORNBANK PUBLIC COMPANY LIMITED (KBANK)' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='KIATNAKIN BANK PUBLIC COMPANY LIMITED (KK)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1207' WHERE Country='Thailand' AND BankName='KIATNAKIN BANK PUBLIC COMPANY LIMITED (KK)' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='KRUNG THAI BANK PUBLIC COMPANY LIMITED (KTB)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1208' WHERE Country='Thailand' AND BankName='KRUNG THAI BANK PUBLIC COMPANY LIMITED (KTB)' AND Provider='Mesta';
END


IF EXISTS (SELECT 1 FROM Master.BankProviders WHERE Country='Thailand' AND BankName='SIAM COMMERCIAL BANK PUBLIC COMPANY LIMITED (SCB)' AND Provider='Mesta')
BEGIN
    UPDATE Master.BankProviders SET MestaBankCode='1209' WHERE Country='Thailand' AND BankName='SIAM COMMERCIAL BANK PUBLIC COMPANY LIMITED (SCB)' AND Provider='Mesta';
END






--------------------------------------------------------Security.RolePermission------------------------

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Security' AND TABLE_NAME = 'RolePermission' AND COLUMN_NAME = 'IsEnableHelpLink')
BEGIN
    ALTER TABLE Security.RolePermission ADD IsEnableHelpLink BIT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Security' AND TABLE_NAME = 'RolePermission' AND COLUMN_NAME = 'HelpLinkURL')
BEGIN
    ALTER TABLE Security.RolePermission ADD HelpLinkURL NVARCHAR(100) NULL;
END
GO

IF EXISTS (SELECT 1 FROM [Security].[RolePermission] rp WHERE rp.RoleId IN (SELECT r.Id FROM [Security].[Role] as r))
BEGIN
    UPDATE [Security].[RolePermission] SET IsEnableHelpLink = 0 WHERE RoleId IN (SELECT Id FROM [Security].[Role]);
END
GO


IF EXISTS (SELECT 1 FROM Master.Products WHERE Type = 'BankFiat')
BEGIN
    UPDATE Master.Products
    SET Remarks = '[{"Type":"Deposit","Note":"We currently allow only first-party deposits (from accounts in your name)."},{"Type":"Withdraw","Note":"We currently allow only 1st Party payments (to your own accounts)."}]'
    WHERE Type = 'BankFiat';
END

IF EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'Admin' AND FeatureName = 'Transactions' AND ScreenName = 'Transactions'  AND PermissionKey = 'Admin_Transactions')
BEGIN
    UPDATE Security.RolePermission SET Permissions = '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"DepositFiat Add","isEnabled":true,"icon":"add-icon"},{"name":"DepositFiat Edit","isEnabled":true,"icon":"add-icon"},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"}],"tabs":[]}' WHERE AppName = 'Admin' AND FeatureName = 'Transactions' AND ScreenName = 'Transactions'
      AND PermissionKey = 'Admin_Transactions';
END

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName='Banks' and Name='BankPaymentSchemes')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, Status)
    VALUES (NEWID(), 'Banks', 'Withdraw', 'Withdraw', 'BankPaymentSchemes', '{"BankPaymentSchemes":[{"Name":"ACH","Code":"ACH","Recorder":1},{"Name":"ACH_SAME_DAY","Code":"ACH_SAME_DAY","Recorder":2},{"Name":"DOMESTIC_WIRE","Code":"DOMESTIC_WIRE","Recorder":3},{"Name":"INTERNATIONAL_WIRE","Code":"INTERNATIONAL_WIRE","Recorder":4}]}', GETUTCDATE(), 'System', 1)
END

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName='Payments' and Name='PayOutCryptoPaymentSchemes')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, Status)
    VALUES (NEWID(), 'Payments', 'PayOutCrypto', 'PayOutCrypto', 'PayOutCryptoPaymentSchemes', '{"PayOutCryptoPaymentSchemes":[{"Name":"ach","Code":"ach","Recorder":1},{"Name":"rtp","Code":"rtp","Recorder":2},{"Name":"wire","Code":"wire","Recorder":3},{"Name":"swift","Code":"swift","Recorder":4}]}', GETUTCDATE(), 'System', 1)
END


IF EXISTS (SELECT 1 FROM Master.Products WHERE Type = 'BANKFIAT')
BEGIN
    UPDATE Master.Products
    SET TransactionAdditionalFields = 
        '[{"label":"Payment Scheme","key":"paymentscheme","isMandatory":"true","fieldType":"dropdown","url":"paymentscheme/lookup"}]'
    WHERE Type = 'BANKFIAT';
END


IF EXISTS (
    SELECT 1
    FROM Master.Products
    WHERE Type = 'CRYPTO'
      AND SupportedActions LIKE '%payoutcrypto%'
)
BEGIN
    UPDATE Master.Products
    SET TransactionAdditionalFields =
        '[{"label":"Payment Scheme","key":"paymentscheme","isMandatory":"true","fieldType":"dropdown","url":"paymentscheme/lookup"}]'
    WHERE Type = 'CRYPTO'
      AND SupportedActions LIKE '%payoutcrypto%';
END
GO

IF NOT EXISTS (SELECT 1 FROM [Common].[Template] WHERE [Code] = 'Help Center')
BEGIN
INSERT INTO [Common].[Template] (Id, Code, Subject, TemplateContent, Status, Type) VALUES (NEWID(), 'Help Center', 'Help Center', '<!DOCTYPE html><html lang="en"><head><meta http-equiv="Content-Type" content="text/html; charset=utf-8"><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=Plus+Jakarta+Sans:wght@400;500;600;700&display=swap" rel="stylesheet"><style type="text/css">:root{color-scheme:light dark;supported-color-schemes:light dark}body{font-size:16px;padding:16px;background:#000;font-family:"Plus Jakarta Sans",Arial,sans-serif;font-optical-sizing:auto}</style></head><body><table style="border-style:none;font-family:Arial,Helvetica,sans-serif;margin:auto;width:100%;height:100%" cellpadding="0" cellspacing="0"><tbody><tr></tr><tr><td style="margin:auto"><img src="https://rapidzstoragespacetst.blob.core.windows.net/images/callcenter.png" alt="Customer Support"></td></tr><td><p style="font-size:18px;color:#6B7280;font-weight:500;text-align:center">Support Center</p></td><tr><td><p style="font-size:14px;color:#6B7280;font-weight:400;text-align:center;margin:0">We’re here to help you with any questions or issues. Browse our FAQs, explore guides, or reach out to our support team for quick assistance.</p></td></tr><tr><td style="padding:20px;padding-bottom:0;text-align:center"><a href="mailto:support@rapidz.money" style="text-decoration:none;display:inline-flex;align-items:center;justify-content:center;gap:8px;"><img style="width:24px;vertical-align:middle;" src="https://img.icons8.com/ios-filled/50/007BFF/new-post.png" alt="Mail Icon"><span style="font-size:16px;color:#007BFF;font-weight:600;">support@rapidz.money</span></a></td></tr></tbody></table></body></html>', 1, 'Help Center')
END
GO

IF NOT EXISTS (SELECT 1 FROM [Common].[TenantConfigurations] WHERE Name = 'CoinGekoFiatQuery')
BEGIN
   INSERT INTO [Common].[TenantConfigurations] (Id, Name, ValueorJson, CreatedDate, Createdby, Status) VALUES (NEWID(), 'CoinGekoFiatQuery', 'AUD,BDT,GBP,INR,KRW,LKR,MYR,PHP,PKR,SGD,THB,VND,IDR,USD,EUR', GETDATE(), 'System', 1)
END
GO

----01-10-2025---- For Customer table

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'KycRemarks')
BEGIN
    ALTER TABLE Member.Customer ADD KycRemarks NVARCHAR(1000) NULL;
END
GO

----01-10-2025---- For Customer table

---------------------Payments payout fiat scripts 

 IF NOT EXISTS ( SELECT * FROM master.ProductPairs  WHERE [Pair] = 'IDR' AND [PairName] = 'IDR/IDR'  AND Action='PAYOUTFIAT' AND ProductId = (SELECT Id FROM master.Products   WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'))
BEGIN
    INSERT INTO master.ProductPairs ( Id, ProductId, Provider, Pair, PairName,Network, Explorer, Status, GasCoinNetworkId, Logo,Action,PayeeAccountTypes)
    VALUES (NEWID(), (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'PAYMENTFIAT'  AND Name = 'IDR' AND Code = 'IDR'), 'Easylink', 'IDR', 'IDR/IDR', NULL ,NULL, 1, NULL, NULL ,'PAYOUTFIAT','Business,Personal');	 
END;


DECLARE @MembershipId   UNIQUEIDENTIFIER;
DECLARE @MembershipType NVARCHAR(100);

DECLARE cm_cursor CURSOR FOR
SELECT Id, Name
FROM common.commissionsMaster;

OPEN cm_cursor;
FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;

WHILE @@FETCH_STATUS = 0
BEGIN
    DECLARE @ProductId    UNIQUEIDENTIFIER;
    DECLARE @Currency     NVARCHAR(50);
    DECLARE @CurrencyType NVARCHAR(50);

    DECLARE pr_cursor CURSOR FOR
    SELECT p.Id, pp.Pair AS Currency, p.CurrencyType AS CurrencyType FROM master.Products AS p JOIN master.ProductPairs AS pp  ON pp.ProductId = p.Id  WHERE pp.Action = 'PAYOUTFIAT';

    OPEN pr_cursor;
    FETCH NEXT FROM pr_cursor INTO @ProductId, @Currency, @CurrencyType;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF NOT EXISTS (
            SELECT 1
            FROM Common.Commissions c
            WHERE c.CommissionsMasterId = @MembershipId
              AND c.ProductId          = @ProductId
              AND c.Action             = 'PAYOUTFIAT'
              AND c.Currency           = @Currency
        )
        BEGIN
            INSERT INTO common.commissions
            (
                Id, ProductId, MembershipType, AppName, Action, Currency, CurrencyType,
                IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, CreatedDate, UserCreated,
                Status, RecOrder, CommissionsMasterId,
                PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee
            )
            VALUES
            (
                NEWID(), @ProductId, @MembershipType, 'PAYMENTS', 'PAYOUTFIAT', @Currency, @CurrencyType,
                1, 10, 1, 1, 2, GETDATE(), 'System',
                1, 1, @MembershipId,
                10, 1, 200000, 200000, 10000000, 10000000, 2
            );
        END

        FETCH NEXT FROM pr_cursor INTO @ProductId, @Currency, @CurrencyType;
    END

    CLOSE pr_cursor;
    DEALLOCATE pr_cursor;

    FETCH NEXT FROM cm_cursor INTO @MembershipId, @MembershipType;
END

CLOSE cm_cursor;
DEALLOCATE cm_cursor;


------------------ProviderGasCoinId scripts

IF NOT EXISTS (SELECT 1  FROM sys.columns   WHERE Name = N'ProviderGasCoinId' AND Object_ID = Object_ID(N'master.WalletConfigurations'))
BEGIN
    ALTER TABLE master.WalletConfigurations
    ADD ProviderGasCoinId NVARCHAR(100) NULL;
END

if exists (select * from master.WalletConfigurations where Network='TRC-20')
begin
	update master.WalletConfigurations set ProviderGasCoinId ='TRX_TEST' where Network='TRC-20'
end
if exists (select * from master.WalletConfigurations where Network='ERC-20')
begin
	update master.WalletConfigurations set ProviderGasCoinId ='TRX_TEST' where Network='ERC-20'
end
if exists (select * from master.WalletConfigurations where Network='Arbitrum')
begin
	update master.WalletConfigurations set ProviderGasCoinId ='ETH-AETH_RIN' where Network='Arbitrum'
end


--Cases Script Documents---
IF EXISTS (SELECT 1 FROM Common.JsonList WHERE ScreenName='Documents' and ModuleName='Documents')
BEGIN
   update Common.JsonList set JsonData='{"Documents":[{"Name":"Trade/Import/Export Documentation","Code":"Trade/Import/Export Documentation","Recorder":1},{"Name":"Tax Identification Document","Code":"Tax Identification Document","Recorder":2},{"Name":"Source of Wealth (SOW)","Code":"Source of Wealth (SOW)","Recorder":3},{"Name":"Source of Funds (SOF)","Code":"Source of Funds (SOF)","Recorder":4},{"Name":"Relationship Proof with Payee","Code":"Relationship Proof with Payee","Recorder":5},{"Name":"Regulatory Permit or License","Code":"Regulatory Permit or License","Recorder":6},{"Name":"Proof of Transaction Purpose","Code":"Proof of Transaction Purpose","Recorder":7},{"Name":"Proof of Identity","Code":"Proof of Identity","Recorder":8},{"Name":"Proof of Address","Code":"Proof of Address","Recorder":9},{"Name":"Payment Receipt","Code":"Payment Receipt","Recorder":10},{"Name":"KYC Questionnaire/Form","Code":"KYC Questionnaire/Form","Recorder":11},{"Name":"Employment Verification","Code":"Employment Verification","Recorder":12},{"Name":"Business Registration Document","Code":"Business Registration Document","Recorder":13},{"Name":"Beneficial Ownership Declaration","Code":"Beneficial Ownership Declaration","Recorder":14},{"Name":"Bank Account Verification","Code":"Bank Account Verification","Recorder":15}]}' WHERE ScreenName='Documents' and ModuleName='Documents'
END
GO