IF NOT EXISTS (
    SELECT 1 
    FROM Common.TenantConfigurations 
    WHERE Name = 'KycKybRequirements'
)
BEGIN
    INSERT INTO Common.TenantConfigurations (
        Id,
        Name,
        ValueorJson,
        CreatedDate,
        CreatedBy,
        Status
    )
    VALUES (
        NEWID(),
        'KycKybRequirements',
        N'{
            "KycRequirements": {
                "PersonalRequirements": "PPFBEXDN,Selfie"
            },
            "KybRequirements": {
                "CompanyRequirements": "DRF,SRF,ICF,IAF,STRF",
                "UBORequirements": "PPFBEXDN",
                "DirectorsRequirements": "PPFBEXDN",
                "Shareholder": "PPFBEXDN",
                "Representative": "PPFBEXDN"
            }
        }',
        GETDATE(),
        'System',
        1
    );
END
    



IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'AddressIds'
      AND Object_ID = Object_ID(N'Kyc.CompanyInformation')
)
BEGIN
    ALTER TABLE Kyc.CompanyInformation
    ADD AddressIds NVARCHAR(250) NULL;
END

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE Name = N'AddressIds'
      AND Object_ID = Object_ID(N'Kyc.UserProfile')
)
BEGIN
    ALTER TABLE Kyc.UserProfile
    ADD AddressIds NVARCHAR(250) NULL;
END




IF NOT EXISTS (
    SELECT 1
    FROM Common.GridMetaData
    WHERE ScreenName = 'KycKyb'
      AND APIMethod = 'api/v1/admin/kycorkyb'
)
BEGIN
    INSERT INTO Common.GridMetaData
        (Id, UserId, ScreenName, Url, APIMethod, GridMetaData, CreatedBy, Status)
    VALUES
        (NEWID(),
         '00000000-0000-0000-0000-000000000000',
         'KycKyb',
         'https://stgcoreapi.rapidz.money/',
         'api/v1/admin/kycorkyb',
         '{\"columns\":[{"field":"cardName","title":"Name","filter":true,"width":240,"locked":true,"footerCell":"footerTitle","customCell":"RFP","show":true,"orderIndex":1,"originalIndex":1,"isFiltered":false},{\"field\":\"provider\",\"title\":\"Provider\",\"filter\":true,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"date\",\"title\":\"Date\",\"filter\":true,\"width\":220,\"filterType\":\"date\",\"isShowTime\":true,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false}],\"dataState\":{}}',
         'System',
         1);
END