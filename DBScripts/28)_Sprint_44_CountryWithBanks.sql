
IF NOT EXISTS (
    SELECT * 
    FROM INFORMATION_SCHEMA.TABLES 
    WHERE TABLE_NAME = 'BankProviders' AND TABLE_SCHEMA = 'Master'
)
BEGIN
    CREATE TABLE Master.BankProviders (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
		Provider NVARCHAR(200) NULL,
        Country NVARCHAR(100) NULL,
        Status INT NULL,
        BankName NVARCHAR(200) NULL,
        BranchName NVARCHAR(200) NULL,
        MestaBankCode NVARCHAR(200) NULL,
        EasyLinkBankCode NVARCHAR(200) NULL, 
        MestaBranchCode NVARCHAR(200) NULL,   
        EasyLinkBranchCode NVARCHAR(200) NULL,
        CreatedDate DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL,
        ModifiedBy NVARCHAR(100) NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'AB BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'AB BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'AGRANI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'AGRANI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'AL-ARAFAH ISLAMI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'AL-ARAFAH ISLAMI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BANGLADESH COMMERCE BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BANGLADESH COMMERCE BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BANGLADESH KRISHI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BANGLADESH KRISHI BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BANK AL-FALAH LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BANK AL-FALAH LTD',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BANK ASIA LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BANK ASIA LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BASIC BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BASIC BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BRAC BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BRAC BANK LTD',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'CITI BANK N A'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'CITI BANK N A',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'COMMERCIAL BANK OF CYLON'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'COMMERCIAL BANK OF CYLON',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'COMMUNITY BANK BANGLADESH LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'COMMUNITY BANK BANGLADESH LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'DHAKA BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'DHAKA BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'DUTCH BANGLA BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'DUTCH BANGLA BANK LTD',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'EASTERN BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'EASTERN BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'EXIM BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'EXIM BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'FIRST SECURITY ISLAMI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'FIRST SECURITY ISLAMI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'HABIB BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'HABIB BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'HONGKONG & SHANGHAI BANKING CORP.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'HONGKONG & SHANGHAI BANKING CORP.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'ICB ISLAMIC BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'ICB ISLAMIC BANK LTD',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'IFIC BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'IFIC BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'ISLAMI BANK BANGLDESH LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'ISLAMI BANK BANGLDESH LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'JAMUNA BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'JAMUNA BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'JANATA BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'JANATA BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'MEGHNA BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'MEGHNA BANK LIMITED',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'MERCANTILE BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'MERCANTILE BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'MIDLAND BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'MIDLAND BANK LIMITED',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'MUTUAL TRUST BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'MUTUAL TRUST BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'NATIONAL BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'NATIONAL BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'NATIONAL BANK OF PAKISTAN'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'NATIONAL BANK OF PAKISTAN',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'NATIONAL CREDIT AND COMMERCE BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'NATIONAL CREDIT AND COMMERCE BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'NRB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'NRB BANK LIMITED',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'NRB COMMERCIAL BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'NRB COMMERCIAL BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'ONE BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'ONE BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'PADMA BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'PADMA BANK LIMITED',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'PRIME BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'PRIME BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'PUBALI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'PUBALI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'RAJSHAHI KRISHI UNNAYAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'RAJSHAHI KRISHI UNNAYAN BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'RUPALI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'RUPALI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'SBAC BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'SBAC BANK LIMITED',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'SHAHJALAL ISLAMI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'SHAHJALAL ISLAMI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'SHIMANTO BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'SHIMANTO BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'SOCIAL ISLAMI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'SOCIAL ISLAMI BANK LTD',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'SONALI BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'SONALI BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'SOUTH EAST BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'SOUTH EAST BANK LTD',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'STANDARD BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'STANDARD BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'STANDARD CHARTERED BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'STANDARD CHARTERED BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'STATE BANK OF INDIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'STATE BANK OF INDIA',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'THE CITY BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'THE CITY BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'THE PREMIER BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'THE PREMIER BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'TRUST BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'TRUST BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'UNION BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'UNION BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'UNITED COMMERCIAL BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'UNITED COMMERCIAL BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'UTTARA BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'UTTARA BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'WOORI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'WOORI BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Bangladesh'
      AND BankName = 'BANGLADESH DEVELOPMENT BANK LTD.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Bangladesh',
        1,
        'BANGLADESH DEVELOPMENT BANK LTD.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Canada'
      AND BankName = 'All banks Canada'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Canada',
        1,
        'All banks Canada',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco J.P. Morgan Colombia S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco J.P. Morgan Colombia S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Rappipay'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Rappipay',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Cootrafa Cooperativa Financiera'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Cootrafa Cooperativa Financiera',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Iris'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Iris',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Lulo Bank S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Lulo Bank S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Jfk Cooperativa Financiera'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Jfk Cooperativa Financiera',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Uala'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Uala',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Btg Pactual'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Btg Pactual',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'NU Colombia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'NU Colombia',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco De Bogotá'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco De Bogotá',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Popular'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Popular',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Itaú'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Itaú',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Bancolombia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Bancolombia',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Citibank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Citibank',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Gnb Sudameris'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Gnb Sudameris',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Bbva Colombia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Bbva Colombia',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Scotiabank Colpatria S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Scotiabank Colpatria S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco De Occidente'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco De Occidente',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Caja Social Bcsc S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Caja Social Bcsc S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Agrario'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Agrario',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Mundo Mujer'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Mundo Mujer',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Davivienda Sa'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Davivienda Sa',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Av Villas'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Av Villas',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco W S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco W S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Bancamia S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Bancamia S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Pichincha'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Pichincha',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Bancoomeva'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Bancoomeva',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Falabella S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Falabella S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Finandina S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Finandina S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Santander De Negocios Colombia S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Santander De Negocios Colombia S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Cooperativo Coopcentral'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Cooperativo Coopcentral',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Banco Serfinanza S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Banco Serfinanza S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Financiera Juriscoop S.A. Compañía De Financiamiento'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Financiera Juriscoop S.A. Compañía De Financiamiento',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Cooperativa Financiera De Antioquia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Cooperativa Financiera De Antioquia',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Confiar Cooperativa Financiera'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Confiar Cooperativa Financiera',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Coltefinanciera S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Coltefinanciera S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Nequi'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Nequi',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'MIBANCO S.A.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'MIBANCO S.A.',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'BANCO UNION S.A'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'BANCO UNION S.A',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'BAN100 S.A'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'BAN100 S.A',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Alianza fiduciaria'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Alianza fiduciaria',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Colombia'
      AND BankName = 'Crezcamos'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'Colombia',
        1,
        'Crezcamos',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'CREDIT AGRICOLE CORPORATE AND INVESTMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'CREDIT AGRICOLE CORPORATE AND INVESTMENT BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Karnataka Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'Karnataka Bank Ltd',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Shamrao Vitthal Co-operative Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'Shamrao Vitthal Co-operative Bank',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Ujjivan Small Finance Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'Ujjivan Small Finance Bank Limited',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NUTAN NAGARIK SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'NUTAN NAGARIK SAHAKARI BANK LIMITED',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SAMARTH SAHAKARI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'SAMARTH SAHAKARI BANK LTD',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE VARACHHA COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'THE VARACHHA COOPERATIVE BANK LIMITED',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KARNATAKA GRAMIN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'KARNATAKA GRAMIN BANK',
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'The Malkapur Urban Co Operative Bank Ltd Malkapur'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'The Malkapur Urban Co Operative Bank Ltd Malkapur',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Rajnandgaon District Central Co-operative Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Rajnandgaon District Central Co-operative Bank Ltd',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SUMITOMO MITSUI BANKING CORPORATION'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SUMITOMO MITSUI BANKING CORPORATION',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'IndusInd Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'IndusInd Bank',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NAGAR URBAN CO OPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NAGAR URBAN CO OPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'GS Mahanagar Co-operative Bank Limited, Mumbai'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'GS Mahanagar Co-operative Bank Limited, Mumbai',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE RAJASTHAN STATE COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE RAJASTHAN STATE COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BHARAT COOPERATIVE BANK MUMBAI LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BHARAT COOPERATIVE BANK MUMBAI LIMITED',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NSDL Payments Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NSDL Payments Bank Limited',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Union Bank of India'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Union Bank of India',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE SURAT DISTRICT COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE SURAT DISTRICT COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE GREATER BOMBAY COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE GREATER BOMBAY COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Punjab National Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Punjab National Bank',
        NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'UTKARSH SMALL FINANCE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id,
        Provider,
        Country,
        Status,
        BankName,
        BranchName,
        MestaBankCode,
        EasyLinkBankCode,
        MestaBranchCode,
        EasyLinkBranchCode,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy
    )
    VALUES (
        NEWID(),
        'Mesta',
        'India',
        1,
        'UTKARSH SMALL FINANCE BANK',
        null,
        null,
        null,
        null,
        null,
        GETUTCDATE(),
        'System',
        NULL,
        NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'PAYTM PAYMENTS BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'PAYTM PAYMENTS BANK LTD',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'FINCARE SMALL FINANCE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'FINCARE SMALL FINANCE BANK LTD',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE GUJARAT STATE COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE GUJARAT STATE COOPERATIVE BANK LIMITED',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'VASAI JANATA SAHAKARI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'VASAI JANATA SAHAKARI BANK LTD',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'CAPITAL SMALL FINANCE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'CAPITAL SMALL FINANCE BANK LIMITED',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'RAJGURUNAGAR SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'RAJGURUNAGAR SAHAKARI BANK LIMITED',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE TAMIL NADU STATE APEX COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE TAMIL NADU STATE APEX COOPERATIVE BANK',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NORTH EAST SMALL FINANCE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NORTH EAST SMALL FINANCE BANK LIMITED',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Yes Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Yes Bank Ltd',
        null, null, null, null, null,
        GETUTCDATE(), 'System', NULL, NULL
    );
END




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE WEST BENGAL STATE COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE WEST BENGAL STATE COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SUTEX COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SUTEX COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AIRTEL PAYMENTS BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AIRTEL PAYMENTS BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'DOMBIVLI NAGARI SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DOMBIVLI NAGARI SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'PUNJAB AND SIND BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'PUNJAB AND SIND BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ING Vysya Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ING Vysya Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE NASIK MERCHANTS COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE NASIK MERCHANTS COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SHIKSHAK SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SHIKSHAK SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'DENA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DENA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'CTBC BANK CO LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'CTBC BANK CO LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Irinjalakuda Town Co-Operative Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Irinjalakuda Town Co-Operative Bank Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'HDFC BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'HDFC BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'RABOBANK INTERNATIONAL'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'RABOBANK INTERNATIONAL',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'EMIRATES NBD BANK P J S C'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'EMIRATES NBD BANK P J S C',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Tamilnad Mercantile Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Tamilnad Mercantile Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NATIONAL BANK FOR AGRICULTURE AND RURAL DEVELOPMENT'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NATIONAL BANK FOR AGRICULTURE AND RURAL DEVELOPMENT',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'CSB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'CSB BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'DURGAPUR STEEL PEOPLES CO-OPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DURGAPUR STEEL PEOPLES CO-OPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SBM BANK INDIA LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SBM BANK INDIA LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE ANDHRA PRADESH STATE COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE ANDHRA PRADESH STATE COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'MAHARASHTRA STATE COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'MAHARASHTRA STATE COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'RAJARAMBAPU SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'RAJARAMBAPU SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BANK OF CEYLON'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BANK OF CEYLON',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'HSBC BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'HSBC BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BARCLAYS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BARCLAYS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE BARAMATI SAHAKARI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE BARAMATI SAHAKARI BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Bank of Baroda'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Bank of Baroda',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SANT SOPANKAKA SAHAKARI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SANT SOPANKAKA SAHAKARI BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE NAINITAL BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE NAINITAL BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'CITIZEN CREDIT COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'CITIZEN CREDIT COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'STANDARD CHARTERED BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'STANDARD CHARTERED BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Syndicate Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Syndicate Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BASSEIN CATHOLIC COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BASSEIN CATHOLIC COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SOLAPUR JANATA SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SOLAPUR JANATA SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Laxmi Vilas Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Laxmi Vilas Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'TELANGANA STATE COOP APEX BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'TELANGANA STATE COOP APEX BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'HARYANA STATE COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'HARYANA STATE COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KOOKMIN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KOOKMIN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'RBL Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'RBL Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE KURMANCHAL NAGAR SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE KURMANCHAL NAGAR SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'IDUKKI DISTRICT CO OPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'IDUKKI DISTRICT CO OPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KALLAPPANNA AWADE ICHALKARANJI JANATA SAHAKARI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KALLAPPANNA AWADE ICHALKARANJI JANATA SAHAKARI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Karur Vysya Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Karur Vysya Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SARASWAT COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SARASWAT COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE UDAIPUR URBAN CO OPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE UDAIPUR URBAN CO OPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'UNITED OVERSEAS BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'UNITED OVERSEAS BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'DOHA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DOHA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ESAF SMALL FINANCE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ESAF SMALL FINANCE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE THANE DISTRICT CENTRAL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE THANE DISTRICT CENTRAL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ABHYUDAYA COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ABHYUDAYA COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Jammu and Kashmir Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Jammu and Kashmir Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'FIRST ABU DHABI BANK PJSC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'FIRST ABU DHABI BANK PJSC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE DELHI STATE COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE DELHI STATE COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AMBARNATH JAIHIND COOP BANK LTD AMBARNATH'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AMBARNATH JAIHIND COOP BANK LTD AMBARNATH',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AKOLA JANATA COMMERCIAL COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AKOLA JANATA COMMERCIAL COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Allahabad Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Allahabad Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'Deutsche Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Deutsche Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'PT BANK MAYBANK INDONESIA TBK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'PT BANK MAYBANK INDONESIA TBK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'THE PANDHARPUR URBAN CO OP. BANK LTD. PANDHARPUR'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE PANDHARPUR URBAN CO OP. BANK LTD. PANDHARPUR',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'United Bank of India'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'United Bank of India',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'Vijaya Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Vijaya Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'South Indian Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'South Indian Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'GURGAON GRAMIN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'GURGAON GRAMIN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'JANASEVA SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JANASEVA SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'MASHREQBANK PSC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'MASHREQBANK PSC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'DCB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DCB BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;






IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE THANE BHARAT SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE THANE BHARAT SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE ZOROASTRIAN COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE ZOROASTRIAN COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'MIZUHO BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'MIZUHO BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'B N P PARIBAS'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'B N P PARIBAS',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SHRI CHHATRAPATI RAJASHRI SHAHU URBAN COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SHRI CHHATRAPATI RAJASHRI SHAHU URBAN COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'VASAI VIKAS SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'VASAI VIKAS SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'STATE BANK OF TRAVANCORE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'STATE BANK OF TRAVANCORE',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'The Pusad Urban Cooperative Bank Ltd Pusad'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'The Pusad Urban Cooperative Bank Ltd Pusad',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KEB Hana Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KEB Hana Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'IDFC First Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'IDFC First Bank Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'SBER BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SBER BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'QATAR NATIONAL BANK SAQ'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'QATAR NATIONAL BANK SAQ',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'Bank of India'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Bank of India',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'ANDHRA PRADESH GRAMEENA VIKAS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ANDHRA PRADESH GRAMEENA VIKAS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'DBS BANK INDIA LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DBS BANK INDIA LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'Oriental Bank of Commerce'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Oriental Bank of Commerce',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'CREDIT SUISEE AG'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'CREDIT SUISEE AG',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'JIO PAYMENTS BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JIO PAYMENTS BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'CITI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'CITI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'JP MORGAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JP MORGAN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NKGSB COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NKGSB COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Dhanlaxmi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Dhanlaxmi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ANDHRA PRAGATHI GRAMEENA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ANDHRA PRAGATHI GRAMEENA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Indian Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Indian Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Federal Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Federal Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE SURATH PEOPLES COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE SURATH PEOPLES COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KOZHIKODE DISTRICT COOPERATIAVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KOZHIKODE DISTRICT COOPERATIAVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AU SMALL FINANCE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AU SMALL FINANCE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'TJSB SAHAKARI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'TJSB SAHAKARI BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'The Vijay Co Operative Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'The Vijay Co Operative Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'INDIA POST PAYMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'INDIA POST PAYMENT BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ZILA SAHAKRI BANK LIMITED GHAZIABAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ZILA SAHAKRI BANK LIMITED GHAZIABAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE KARAD URBAN COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE KARAD URBAN COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'UCO Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'UCO Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'City Union Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'City Union Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'TUMKUR GRAIN MERCHANTS COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'TUMKUR GRAIN MERCHANTS COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'JANAKALYAN SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JANAKALYAN SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE SINDHUDURG DISTRICT CENTRAL COOP BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE SINDHUDURG DISTRICT CENTRAL COOP BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Andhra Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Andhra Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'JANATA SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JANATA SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'SHINHAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SHINHAN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'HIMACHAL PRADESH STATE COOPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'HIMACHAL PRADESH STATE COOPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'RESERVE BANK OF INDIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'RESERVE BANK OF INDIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'NEW INDIA COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NEW INDIA COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'PRIME COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'PRIME COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'KAPOL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KAPOL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'The Muslim Co-operative Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'The Muslim Co-operative Bank Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'BHAGINI NIVEDITA SAHAKARI BANK LTD PUNE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BHAGINI NIVEDITA SAHAKARI BANK LTD PUNE',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'DMK JAOLI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DMK JAOLI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India' 
      AND BankName = 'DEPOSIT INSURANCE AND CREDIT GUARANTEE CORPORATION'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DEPOSIT INSURANCE AND CREDIT GUARANTEE CORPORATION',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KOTAK MAHINDRA BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KOTAK MAHINDRA BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE ROYAL BANK OF SCOTLAND N V'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE ROYAL BANK OF SCOTLAND N V',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ALMORA URBAN COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ALMORA URBAN COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'NAGPUR NAGARIK SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'NAGPUR NAGARIK SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'JANASEVA SAHAKARI BANK BORIVLI LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JANASEVA SAHAKARI BANK BORIVLI LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE KARANATAKA STATE COOPERATIVE APEX BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE KARANATAKA STATE COOPERATIVE APEX BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'JANA SMALL FINANCE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JANA SMALL FINANCE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SIR M VISVESVARAYA CO OPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SIR M VISVESVARAYA CO OPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'HDFC BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'HDFC BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'G P PARSIK BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'G P PARSIK BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SURYODAY SMALL FINANCE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SURYODAY SMALL FINANCE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE MUMBAI DISTRICT CENTRAL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE MUMBAI DISTRICT CENTRAL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BANDHAN BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BANDHAN BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'IDBI Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'IDBI Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE A.P. MAHESH COOPERATIVE URBAN BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE A.P. MAHESH COOPERATIVE URBAN BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE KANGRA CENTRAL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE KANGRA CENTRAL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SOCIETE GENERALE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SOCIETE GENERALE',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'FIRSTRAND BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'FIRSTRAND BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'INDUSTRIAL BANK OF KOREA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'INDUSTRIAL BANK OF KOREA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Shivalik Small Finance Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Shivalik Small Finance Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE VISHWESHWAR SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE VISHWESHWAR SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BOMBAY MERCANTILE COOPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BOMBAY MERCANTILE COOPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'WOORI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'WOORI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE BANK OF NOVA SCOTIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE BANK OF NOVA SCOTIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'All banks India'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'All banks India',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'HDFC Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'HDFC Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE JALGAON PEOPELS COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE JALGAON PEOPELS COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AUSTRALIA AND NEW ZEALAND BANKING GROUP LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AUSTRALIA AND NEW ZEALAND BANKING GROUP LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'DEOGIRI NAGARI SAHAKARI BANK LTD. AURANGABAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'DEOGIRI NAGARI SAHAKARI BANK LTD. AURANGABAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE URBAN CO OPERATIVE BANK Ltd No ONE SEVEN FIVE EIGHT PERINTHA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE URBAN CO OPERATIVE BANK Ltd No ONE SEVEN FIVE EIGHT PERINTHA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'The Kerala State Co Operative Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'The Kerala State Co Operative Bank Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'State Bank of India'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'State Bank of India',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THRISSUR DISTRICT CO-OPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THRISSUR DISTRICT CO-OPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KALUPUR COMMERCIAL COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KALUPUR COMMERCIAL COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AHMEDABAD MERCANTILE COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AHMEDABAD MERCANTILE COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ICICI Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ICICI Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'MUFG BANK, LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'MUFG BANK, LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE NAVNIRMAN CO-OPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE NAVNIRMAN CO-OPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE COSMOS CO OPERA0TIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE COSMOS CO OPERA0TIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KARNATAKA VIKAS GRAMEENA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KARNATAKA VIKAS GRAMEENA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE ODISHA STATE CO-OPERATIVE BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE ODISHA STATE CO-OPERATIVE BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AHMEDNAGAR MERCHANTS CO-OP BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AHMEDNAGAR MERCHANTS CO-OP BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'JALGAON JANATA SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'JALGAON JANATA SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Bank of Maharashtra'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Bank of Maharashtra',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'RAJKOT NAGRIK SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'RAJKOT NAGRIK SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Maharashtra Gramin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Maharashtra Gramin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'SURAT NATIONAL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'SURAT NATIONAL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Corporation Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Corporation Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BANK OF BAHARAIN AND KUWAIT BSC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BANK OF BAHARAIN AND KUWAIT BSC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Saraspur Nagrik Co operative Bank Ltd Saraspur'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Saraspur Nagrik Co operative Bank Ltd Saraspur',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Canara Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Canara Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Indian Overseas Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Indian Overseas Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE MEHSANA URBAN COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE MEHSANA URBAN COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'EQUITAS SMALL FINANCE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'EQUITAS SMALL FINANCE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE SEVA VIKAS COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE SEVA VIKAS COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'EXPORT IMPORT BANK OF INDIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'EXPORT IMPORT BANK OF INDIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE KALYAN JANATA SAHAKARI BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE KALYAN JANATA SAHAKARI BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE MUNICIPAL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE MUNICIPAL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'BANK OF AMERICA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'BANK OF AMERICA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Central Bank of India'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Central Bank of India',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'ABU DHABI COMMERCIAL BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'ABU DHABI COMMERCIAL BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE AKOLA DISTRICT CENTRAL COOPERATIVE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE AKOLA DISTRICT CENTRAL COOPERATIVE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'THE GADCHIROLI DISTRICT CENTRAL COOPERATIVE BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'THE GADCHIROLI DISTRICT CENTRAL COOPERATIVE BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'KERALA GRAMIN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'KERALA GRAMIN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'Shri Veershaiv Co Op Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'Shri Veershaiv Co Op Bank Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'AXIS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'AXIS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'APNA SAHAKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'APNA SAHAKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'India'
      AND BankName = 'FINO PAYMENTS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'India', 1, 'FINO PAYMENTS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Pundi'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Pundi',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END



select * from Master.bankproviders 




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Standard Chartered'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Standard Chartered',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Citibank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Citibank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Nagari'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Nagari',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mutiara'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mutiara',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank NTT'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank NTT',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Nusantara Parahyangan'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Nusantara Parahyangan',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank OCBC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank OCBC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank OCBC NISP UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank OCBC NISP UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank of America Merill-Lynch Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank of America Merill-Lynch Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Of China Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Of China Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank of Tokyo Mitsubishi UFJ Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank of Tokyo Mitsubishi UFJ Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Oke Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Oke Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Panin'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Panin',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Panin Syariah'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Panin Syariah',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Papua'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Papua',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank DKI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank DKI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Rabobank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Rabobank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Commonwealth Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Commonwealth Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Anglomas International Bank Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Anglomas International Bank Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'ANZ Banking Group Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'ANZ Banking Group Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Artajasa'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Artajasa',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bak Agris'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bak Agris',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bangkok Bank Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bangkok Bank Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Aceh'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Aceh',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Agris Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Agris Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Amar Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Amar Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BANK AMAR INDONESIA (FORMERLY ANGLOMAS INTERNATIONAL BANK)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BANK AMAR INDONESIA (FORMERLY ANGLOMAS INTERNATIONAL BANK)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Andara Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Andara Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BANK ANTARDAERAH'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BANK ANTARDAERAH',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Arta Niaga Kencana Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Arta Niaga Kencana Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Artha Graha Internasional Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Artha Graha Internasional Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Artos'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Artos',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Bali'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Bali',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Bengkulu'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Bengkulu',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Bisnis Internasional Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Bisnis Internasional Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank BJB Syariah Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank BJB Syariah Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank BNP Paribas'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank BNP Paribas',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank BPR KS'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank BPR KS',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank BTPN'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank BTPN',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BANK BTPN TBK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BANK BTPN TBK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Bukopin'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Bukopin',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Bumi Arta Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Bumi Arta Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Bumiputera'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Bumiputera',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Capital'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Capital',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BANK CENTRAL ASIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BANK CENTRAL ASIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Central Asia (BCA) Syariah Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Central Asia (BCA) Syariah Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Central Asia Digital'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Central Asia Digital',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Chinatrust Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Chinatrust Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank CIMB Niaga'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank CIMB Niaga',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank CIMB Niaga UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank CIMB Niaga UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Danamon'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Danamon',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Danamon UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Danamon UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank DBS'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank DBS',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank DIY'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank DIY',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank DKI UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank DKI UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Ekonomi'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Ekonomi',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Fama International Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Fama International Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Ganesha'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Ganesha',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Hana Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Hana Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Harda Internasional Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Harda Internasional Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Himpunan Saudara 1906 Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Himpunan Saudara 1906 Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank ICBC Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank ICBC Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Ina Perdana'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Ina Perdana',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Index'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Index',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Jabar Banten Syariah'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Jabar Banten Syariah',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Jambi'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Jambi',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Jasa Jakarta Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Jasa Jakarta Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Jateng'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Jateng',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Jatim'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Jatim',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank JTrust Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank JTrust Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Kalbar'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Kalbar',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Kalsel'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Kalsel',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Kalteng'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Kalteng',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Kaltim'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Kaltim',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Kesawan'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Kesawan',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Kesejahteraan Ekonomi'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Kesejahteraan Ekonomi',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Lampung'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Lampung',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Maluku'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Maluku',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mandiri'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mandiri',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Maspion Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Maspion Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mayapada'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mayapada',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Maybank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Maybank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mayora'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mayora',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mega'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mega',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mestika'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mestika',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mitra Niaga Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mitra Niaga Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Mizuho Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Mizuho Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank MNC Internasional Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank MNC Internasional Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Muamalat'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Muamalat',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Multi Arta Sentosa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Multi Arta Sentosa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Negara Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Negara Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank NTB'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank NTB',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Permata'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Permata',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Permata UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Permata UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Rakyat Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Rakyat Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Rakyat Indonesia Agro'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Rakyat Indonesia Agro',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Resona Perdania Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Resona Perdania Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Riau'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Riau',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Royal Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Royal Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sahabat Sampoerna Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sahabat Sampoerna Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Saudara'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Saudara',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank SBI Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank SBI Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Shinhan Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Shinhan Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sinarmas UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sinarmas UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sulsel'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sulsel',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sulteng'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sulteng',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sultra'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sultra',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sulut'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sulut',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sumitomo Mitsui Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sumitomo Mitsui Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Sumut'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Sumut',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Swadesi'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Swadesi',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Syariah Bukopin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Syariah Bukopin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Syariah Indonesia'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Syariah Indonesia',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Syariah Mandiri'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Syariah Mandiri',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Syariah Mega Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Syariah Mega Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Tabungan Negara'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Tabungan Negara',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Tabungan Negara (BTN) UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Tabungan Negara (BTN) UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Tabungan Pensiunan NasionalBank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Tabungan Pensiunan NasionalBank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank UOB'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank UOB',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Victoria Internasional Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Victoria Internasional Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Victoria Syariah Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Victoria Syariah Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BANK WINDU KENTJANA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BANK WINDU KENTJANA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Woori Indonesia Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Woori Indonesia Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Woori Saudara'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Woori Saudara',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Bank Yudha Bhakti Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Bank Yudha Bhakti Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Aceh UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Aceh UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Banten'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Banten',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Daerah Istimewa Yogyakarta (DIY) UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Daerah Istimewa Yogyakarta (DIY) UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Jawa Tengah UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Jawa Tengah UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Kalimantan Barat UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Kalimantan Barat UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Kalimantan Selatan UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Kalimantan Selatan UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Kalimantan Timur UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Kalimantan Timur UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Riau Dan Kepri UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Riau Dan Kepri UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Sulawesi Tengah Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Sulawesi Tengah Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Sulselbar UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Sulselbar UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Sumatera Barat Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Sumatera Barat Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Sumsel Dan Babel UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Sumsel Dan Babel UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'BPD Sumut UUS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'BPD Sumut UUS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Centratama Nasional Bank Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Centratama Nasional Bank Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Deutsche Bank Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Deutsche Bank Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Hongkong and Shanghai Bank Corporation (HSBC)UUS'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Hongkong and Shanghai Bank Corporation (HSBC)UUS',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'HSBC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'HSBC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'JP Morgan Chase Bank Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'JP Morgan Chase Bank Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Mandiri Taspen Pos'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Mandiri Taspen Pos',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Nobubank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Nobubank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Prima Master Bank Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Prima Master Bank Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Royal Bank of Scotland (RBS) Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Royal Bank of Scotland (RBS) Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'Telkomsel T-Cash'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'Telkomsel T-Cash',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Indonesia'
      AND BankName = 'TELKOMSEL TCASH'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Indonesia', 1, 'TELKOMSEL TCASH',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Yucho (or Yuutyo) - Japan Post Office'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Yucho (or Yuutyo) - Japan Post Office',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Yokohama Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Yokohama Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Yamanashi Chuo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Yamanashi Chuo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Yamaguchi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Yamaguchi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Yamagata Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Yamagata Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tsukuba Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tsukuba Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Aichi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Aichi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Akita Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Akita Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'America Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'America Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Aomori Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Aomori Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Ashikaga Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Ashikaga Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Awa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Awa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'BNP Pariba Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'BNP Pariba Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Chiba Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Chiba Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Chiba Kogyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Chiba Kogyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Chikuho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Chikuho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Chugoku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Chugoku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Chukyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Chukyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Toyama Daiichi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Toyama Daiichi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Citibank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Citibank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Toyama Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Toyama Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;






IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Towa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Towa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tottori Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tottori Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tomato Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tomato Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tohoku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tohoku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Toho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Toho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tokyo Star Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tokyo Star Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tochigi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tochigi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tajima Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tajima Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Tokushimataishiyou Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Tokushimataishiyou Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Taiko Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Taiko Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Daito Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Daito Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Mitsubishi Tokyo UFJ Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Mitsubishi Tokyo UFJ Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Sumitomo Mitsui Banking Corporation'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Sumitomo Mitsui Banking Corporation',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Mizuho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Mizuho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Resona Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Resona Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Saitama Resona Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Saitama Resona Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'ION Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'ION Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'PayPay Bank Corporation'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'PayPay Bank Corporation',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Jibun Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Jibun Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Rakuten Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Rakuten Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;






IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Seven Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Seven Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Sony Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Sony Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Sumishin SBI Net'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Sumishin SBI Net',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Deutsche Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Deutsche Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hong Kong Shanghai Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hong Kong Shanghai Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'JP Morgan Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'JP Morgan Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'SBJ Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'SBJ Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Ehime Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Ehime Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Fukuho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Fukuho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Fukui Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Fukui Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Fukuoka Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Fukuoka Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Fukuoka Chuo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Fukuoka Chuo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Fukushima Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Fukushima Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Gunma Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Gunma Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hachi Ju Ni Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hachi Ju Ni Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Higashi Nippon Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Higashi Nippon Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Higo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Higo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hiroshima Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hiroshima Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hokkaido Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hokkaido Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hokkoku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hokkoku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hokuriku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hokuriku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hokuto Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hokuto Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hokuyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hokuyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Howa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Howa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hyaku Ju Shi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hyaku Ju Shi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hyakugo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hyakugo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Ikeda Senshu bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Ikeda Senshu bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Iwate Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Iwate Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Iyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Iyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Joyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Joyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Ju Roku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Ju Roku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kagawa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kagawa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kagoshima Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kagoshima Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kanagawa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kanagawa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Keiyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Keiyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kirayaka Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kirayaka Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kita Nippon Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kita Nippon Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kiyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kiyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kochi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kochi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kumamoto Family Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kumamoto Family Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kyoto Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kyoto Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Michinoku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Michinoku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Minami Nippon Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Minami Nippon Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Minato Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Minato Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Miyazaki Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Miyazaki Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Momiji Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Momiji Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Musashino Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Musashino Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Nagano Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Nagano Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Nagasaki Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Nagasaki Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Nagoya Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Nagoya Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Nanto Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Nanto Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Nishi Nippon City Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Nishi Nippon City Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Ogaki Kyoritsu Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Ogaki Kyoritsu Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Oita Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Oita Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Okinawa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Okinawa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Okinawa Kaiho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Okinawa Kaiho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Ryukyu Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Ryukyu Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Saga Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Saga Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Saga Kyoei Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Saga Kyoei Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Saikyo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Saikyo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'San In Godo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'San In Godo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Sendai Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Sendai Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shiga Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shiga Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shikoku Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shikoku Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shimane Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shimane Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shimizu Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shimizu Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shizuoka Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shizuoka Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shizuoka Chuo Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shizuoka Chuo Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shonai Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shonai Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Suruga Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Suruga Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Daishi Hokuetsu Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Daishi Hokuetsu Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Juhachi-Shinwa Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Juhachi-Shinwa Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kansaimirai Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kansaimirai Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'San ju San Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'San ju San Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kirabohhi Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kirabohhi Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'The 77 Bank, Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'The 77 Bank, Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Shinsei Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Shinsei Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Aozora Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Aozora Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kitakyushu Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kitakyushu Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Mitsubishi UFJ Trust and Banking Corporation'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Mitsubishi UFJ Trust and Banking Corporation',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Mizuho Trust & Banking'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Mizuho Trust & Banking',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Sumitomo Mitsui Trust Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Sumitomo Mitsui Trust Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'The Master Trust Bank of Japan'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'The Master Trust Bank of Japan',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'The Nomura Trust & Banking Co.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'The Nomura Trust & Banking Co.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'ORIX Bank Corporation'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'ORIX Bank Corporation',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'GMO Aozora Net Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'GMO Aozora Net Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Custody Bank of Japan, Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Custody Bank of Japan, Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'DAIWA NEXT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'DAIWA NEXT BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Lawson Bank Inc'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Lawson Bank Inc',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Minna no Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Minna no Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'UI Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'UI Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hanno Shinkin bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hanno Shinkin bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hamamatsu Iwata Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hamamatsu Iwata Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Hiroshima Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Hiroshima Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'The Kyoto Chuo Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'The Kyoto Chuo Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'The Kyoto Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'The Kyoto Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'The Sagami Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'The Sagami Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Enshu Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Enshu Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'JA Arida Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'JA Arida Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Kinokuni Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Kinokuni Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Japan'
      AND BankName = 'Saikyo Shinkin Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Japan', 1, 'Saikyo Shinkin Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KWANGJU BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KWANGJU BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;






IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KWANGJU BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KWANGJU BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KOREA DEVELOPMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KOREA DEVELOPMENT BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'SUHYUP BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'SUHYUP BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'STANDARD CHARTERED FIRST BANK KOREA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'STANDARD CHARTERED FIRST BANK KOREA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'BUSAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'BUSAN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'SHINHAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'SHINHAN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'INDUSTRIAL BANK OF KOREA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'INDUSTRIAL BANK OF KOREA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'K BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'K BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'WOORI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'WOORI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KAKAO BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KAKAO BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'DAEGU BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'DAEGU BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KYONGNAM BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KYONGNAM BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'NATIONAL AGRICULTURAL COOPERATIVE FEDERATION'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'NATIONAL AGRICULTURAL COOPERATIVE FEDERATION',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KOREA FEDERATION OF COMMUNITY CREDIT COOPERATIVE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KOREA FEDERATION OF COMMUNITY CREDIT COOPERATIVE',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'JEJU BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'JEJU BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'HANA FINANCIAL INVESTMENT'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'HANA FINANCIAL INVESTMENT',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'IBK SECURITIES'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'IBK SECURITIES',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'JOENBUK BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'JOENBUK BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KBKOOKMIN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KBKOOKMIN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KDB BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KDB BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KEBHANA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KEBHANA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KFCC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KFCC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'KYOUNGNAM BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'KYOUNGNAM BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'NATIONAL CREDIT UNION FEDERATION OF KOREA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'NATIONAL CREDIT UNION FEDERATION OF KOREA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'NH BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'NH BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'NH INVESTMENT AND SECURITIES'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'NH INVESTMENT AND SECURITIES',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'NHBANK UNIT'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'NHBANK UNIT',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'SCFIRST BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'SCFIRST BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'SHINHAN INVESTMENT'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'SHINHAN INVESTMENT',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'SUHYUB'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'SUHYUB',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Korea, Republic of'
      AND BankName = 'WOORI INVESTMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Korea, Republic of', 1, 'WOORI INVESTMENT BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'AFFIN BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'AFFIN BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'AFFIN ISLAMIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'AFFIN ISLAMIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'AL RAJHI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'AL RAJHI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'ALKHAIR INTERNATIONAL ISLAMIC BANK BHD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'ALKHAIR INTERNATIONAL ISLAMIC BANK BHD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'ALLIANCE BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'ALLIANCE BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'ALLIANCE ISLAMIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'ALLIANCE ISLAMIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'AMBANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'AMBANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'AMBANK ISLAMIC BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'AMBANK ISLAMIC BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANGKOK BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANGKOK BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK ISLAM MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK ISLAM MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK KERJASAMA RAKYAT MALAYSIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK KERJASAMA RAKYAT MALAYSIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK KERJASAMA RAKYAT MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK KERJASAMA RAKYAT MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK MUAMALAT MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK MUAMALAT MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK OF AMERICA MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK OF AMERICA MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK OF CHINA MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK OF CHINA MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK PEMBANGUNAN MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK PEMBANGUNAN MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK PERTANIAN MALAYSIA BERHAD (AGROBANK)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK PERTANIAN MALAYSIA BERHAD (AGROBANK)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK PERUSAHAAN KECIL DAN SEDERHANA MALAYSIA BERHAD (SME BANK)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK PERUSAHAAN KECIL DAN SEDERHANA MALAYSIA BERHAD (SME BANK)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK SIMPANAN NASIONAL'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK SIMPANAN NASIONAL',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BANK SIMPANAN NASIONAL BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BANK SIMPANAN NASIONAL BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'BNP PARIBAS MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'BNP PARIBAS MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'CHINA CONSTRUCTION BANK (MALAYSIA) BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'CHINA CONSTRUCTION BANK (MALAYSIA) BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'CHINA CONSTRUCTION BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'CHINA CONSTRUCTION BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'CIMB BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'CIMB BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'CIMB ISLAMIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'CIMB ISLAMIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'CITIBANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'CITIBANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'DEUTSCHE BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'DEUTSCHE BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'EXPORT-IMPORT BANK OF MALAYSIA (EXIM BANK)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'EXPORT-IMPORT BANK OF MALAYSIA (EXIM BANK)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'HONG LEONG BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'HONG LEONG BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'HONG LEONG ISLAMIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'HONG LEONG ISLAMIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'HSBC AMANAH MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'HSBC AMANAH MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'HSBC BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'HSBC BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'INDIA INTERNATIONAL BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'INDIA INTERNATIONAL BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'JP MORGAN CHASE BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'JP MORGAN CHASE BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'KUWAIT FINANCE HOUSE (MALAYSIA) BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'KUWAIT FINANCE HOUSE (MALAYSIA) BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'KUWAIT FINANCE HOUSE MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'KUWAIT FINANCE HOUSE MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'MALAYAN BANKING BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'MALAYAN BANKING BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'Maybank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'Maybank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'MAYBANK ISLAMIC BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'MAYBANK ISLAMIC BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'MBSB BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'MBSB BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'MIZUHO BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'MIZUHO BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'MUFG BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'MUFG BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'OCBC AL AMIN BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'OCBC AL AMIN BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'OCBC BANK MALAYSIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'OCBC BANK MALAYSIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'PUBLIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'PUBLIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'PUBLIC ISLAMIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'PUBLIC ISLAMIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'RHB BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'RHB BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'RHB ISLAMIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'RHB ISLAMIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'STANDARD CHARTERED BANK MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'STANDARD CHARTERED BANK MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'STANDARD CHARTERED SAADIQ BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'STANDARD CHARTERED SAADIQ BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'SUMITOMO MITSUI BANKING CORPORATION MALAYSIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'SUMITOMO MITSUI BANKING CORPORATION MALAYSIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;





IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'THE BANK OF NOVA SCOTIA BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'THE BANK OF NOVA SCOTIA BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Malaysia'
      AND BankName = 'UNITED OVERSEAS BANK MALAYSIA BHD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Malaysia', 1, 'UNITED OVERSEAS BANK MALAYSIA BHD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Global IME Bank ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Global IME Bank ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Agricultural Development Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Agricultural Development Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Best Finance Company Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Best Finance Company Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Central Finance Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Central Finance Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Citizens Bank International Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Citizens Bank International Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Corporate Development Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Corporate Development Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Everest Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Everest Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Excel Development Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Excel Development Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Garima Bikas Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Garima Bikas Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Goodwill Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Goodwill Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Green Development Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Green Development Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Guheswori Merchant Banking and Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Guheswori Merchant Banking and Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Gurkhas Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Gurkhas Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Himalayan Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Himalayan Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'ICFC Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'ICFC Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Janaki Finance Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Janaki Finance Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Jyoti Bikash Bank Ltd'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Jyoti Bikash Bank Ltd',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Kamana Sewa Bikas Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Kamana Sewa Bikas Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Kumari Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Kumari Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Laxmi Sunrise Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Laxmi Sunrise Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Lumbini Bikas Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Lumbini Bikas Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Machhapuchchhre Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Machhapuchchhre Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Mahalaxmi Bikas Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Mahalaxmi Bikas Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Manjushree Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Manjushree Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Miteri Development Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Miteri Development Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Muktinath Bikas Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Muktinath Bikas Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Multipurpose Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Multipurpose Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Nabil Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Nabil Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Narayani Development Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Narayani Development Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Nepal Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Nepal Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Nepal Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Nepal Finance Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Nepal Infrastucture Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Nepal Infrastucture Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Nepal Investment Mega Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Nepal Investment Mega Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Nepal SBI Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Nepal SBI Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'NIC Asia Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'NIC Asia Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'NMB Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'NMB Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Pokhara Finance Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Pokhara Finance Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Prabhu Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Prabhu Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Prime Commercial Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Prime Commercial Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Progressive Finance Co. Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Progressive Finance Co. Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Rastriya Banijya Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Rastriya Banijya Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Reliance Finance Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Reliance Finance Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Salapa Bikas Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Salapa Bikas Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Samriddhi Finance Company Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Samriddhi Finance Company Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Sanima Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Sanima Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Saptakoshi Development Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Saptakoshi Development Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Shangrila Development Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Shangrila Development Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Shine Resunga Development Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Shine Resunga Development Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Shree Investment & Finance Co. Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Shree Investment & Finance Co. Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Siddhartha Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Siddhartha Bank Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Sindhu Bikash Bank Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Sindhu Bikash Bank Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Nepal'
      AND BankName = 'Standard Chartered Bank Nepal Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Nepal', 1, 'Standard Chartered Bank Nepal Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'AL BARAKA BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'AL BARAKA BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'ALLIED BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'ALLIED BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'APNA MICROFINANCE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'APNA MICROFINANCE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'ASKARI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'ASKARI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BANK AL-HABIB LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BANK AL-HABIB LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BANK ALFALAH LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BANK ALFALAH LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BANK ISLAMI PAKISTAN LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BANK ISLAMI PAKISTAN LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BANK OF AZAD JAMMU AND KASHMIR'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BANK OF AZAD JAMMU AND KASHMIR',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BANK OF KHYBER'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BANK OF KHYBER',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BARCLAYS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BARCLAYS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'BURJ BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'BURJ BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'CITIBANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'CITIBANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'DEUTSCHE BANK AG'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'DEUTSCHE BANK AG',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'DUBAI ISLAMIC BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'DUBAI ISLAMIC BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'FAYSAL BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'FAYSAL BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'FINCA MICROFINANCE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'FINCA MICROFINANCE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'FIRST WOMEN BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'FIRST WOMEN BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'HABIB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'HABIB BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'HABIB METROPOLITAN BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'HABIB METROPOLITAN BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'ICBC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'ICBC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'JS BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'JS BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'KASB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'KASB BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'KHUSHHALI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'KHUSHHALI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'MCB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'MCB BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'MCB ISLAMIC BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'MCB ISLAMIC BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'MEEZAN BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'MEEZAN BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'MOBILINK MICROFINANCE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'MOBILINK MICROFINANCE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'NATIONAL BANK OF PAKISTAN LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'NATIONAL BANK OF PAKISTAN LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'NIB BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'NIB BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'NRSP'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'NRSP',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'SAMBA BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'SAMBA BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'SILK BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'SILK BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'SINDH BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'SINDH BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'SONERI BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'SONERI BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'STANDARD CHARTERED BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'STANDARD CHARTERED BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'SUMMIT BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'SUMMIT BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'TAMEER BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'TAMEER BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'THE BANK OF PUNJAB'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'THE BANK OF PUNJAB',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'U MICROFINANCE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'U MICROFINANCE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Pakistan'
      AND BankName = 'UNITED BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Pakistan', 1, 'UNITED BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;




IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Deutsche Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Deutsche Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'DBS Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'DBS Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'HL Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'HL Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'OCBC Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'OCBC Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Sumitomo Mitsui Banking Corporation'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Sumitomo Mitsui Banking Corporation',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Bank of China'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Bank of China',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'ANZ Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'ANZ Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Mizuho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Mizuho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'BANK OF AMERICA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'BANK OF AMERICA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Bank of Singapore'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Bank of Singapore',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'CIMB Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'CIMB Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Far Eastern Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Far Eastern Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'POSB Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'POSB Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'RHB Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'RHB Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'Standard Chartered Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'Standard Chartered Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'UOB Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'UOB Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Singapore'
      AND BankName = 'MITSUBISHI UFJ Bank  Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(),'Mesta', 'Singapore', 1, 'MITSUBISHI UFJ Bank  Ltd.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'ANZ Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'ANZ Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'Commonwealth Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'Commonwealth Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'Mizuho Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'Mizuho Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'AN BINH COMMERCIAL JOINT STOCK BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'AN BINH COMMERCIAL JOINT STOCK BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

-- Repeat same pattern for the remaining entries below...

-- Industrial Bank of Korea
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'Industrial Bank of Korea'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'Industrial Bank of Korea', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- Industrial bank of Korea
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'Industrial bank of Korea'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'Industrial bank of Korea', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- LIEN VIET POST JOINT STOCK COMMERCIAL BANK
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'LIEN VIET POST JOINT STOCK COMMERCIAL BANK'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'LIEN VIET POST JOINT STOCK COMMERCIAL BANK', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- LVB
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'LVB'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'LVB', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- NAM A COMMERCIAL JOINT STOCK BANK
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'NAM A COMMERCIAL JOINT STOCK BANK'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'NAM A COMMERCIAL JOINT STOCK BANK', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- Nonghyup bank
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'Nonghyup bank'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'Nonghyup bank', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- Public Bank Vietnam Limited
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'Public Bank Vietnam Limited'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'Public Bank Vietnam Limited', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- Quoc Dan Commercial Joint Stock Bank (x2)
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'Quoc Dan Commercial Joint Stock Bank'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'Quoc Dan Commercial Joint Stock Bank', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

-- SAIGON THUONG TIN COMMERCIAL JOINT STOCK BANK
IF NOT EXISTS (
    SELECT 1 FROM Master.BankProviders WHERE Provider = 'Mesta' AND Country = 'Viet Nam' AND BankName = 'SAIGON THUONG TIN COMMERCIAL JOINT STOCK BANK'
)
BEGIN
    INSERT INTO Master.BankProviders VALUES (NEWID(), 'Mesta', 'Viet Nam', 1, 'SAIGON THUONG TIN COMMERCIAL JOINT STOCK BANK', NULL, NULL, NULL, NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'STANDARD CHARTERED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'STANDARD CHARTERED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'Standard Chartered Bank (Vietnam) Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'Standard Chartered Bank (Vietnam) Limited',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

-- NOTE: The above handles both entries with name "Standard Chartered Bank (Vietnam) Limited"

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'Trust bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'Trust bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'VID Joint Venture Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'VID Joint Venture Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'Vid Public bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'Vid Public bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'VIETNAM BANK FOR AGRICULTURE AND RURAL DEVELOPMENT'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'VIETNAM BANK FOR AGRICULTURE AND RURAL DEVELOPMENT',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'Vietnam Construction Joint Stock Commercial Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'Vietnam Construction Joint Stock Commercial Bank',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Viet Nam'
      AND BankName = 'VIETNAM TECHNOLOGICAL AND COMMERCIAL JOINT STOCK BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Viet Nam', 1, 'VIETNAM TECHNOLOGICAL AND COMMERCIAL JOINT STOCK BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ADABANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ADABANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'AKBANK T.A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'AKBANK T.A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'AKTIF YATIRIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'AKTIF YATIRIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ALBARAKA TURK KATILIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ALBARAKA TURK KATILIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ALTERNATIFBANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ALTERNATIFBANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ANADOLUBANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ANADOLUBANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ARAP TURK BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ARAP TURK BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'BANK OF CHINA TURKEY'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'BANK OF CHINA TURKEY',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'BANK OF TOKYO MITSUBISHI UFJ TURKEY A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'BANK OF TOKYO MITSUBISHI UFJ TURKEY A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'BANKA MELLAT TURKIYE A.S'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'BANKA MELLAT TURKIYE A.S',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'BANKPOZITIF KREDI VE KALK.BANK.A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'BANKPOZITIF KREDI VE KALK.BANK.A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'BIRLESIK FON BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'BIRLESIK FON BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'BURGAN BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'BURGAN BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'CITIBANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'CITIBANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'DENIZ BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'DENIZ BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'DEUTSCHE BANK A.S'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'DEUTSCHE BANK A.S',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'DILER YATIRIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'DILER YATIRIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'EFT MERKEZI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'EFT MERKEZI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'EMKT MERKEZI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'EMKT MERKEZI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'FIBABANKA A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'FIBABANKA A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'QNB FINANSBANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'QNB FINANSBANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'GSD YATIRIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'GSD YATIRIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'HALK BANKASI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'HALK BANKASI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'HSBC BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'HSBC BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ICBC TURKEY BANK A.S'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ICBC TURKEY BANK A.S',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ILLER BANKASI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ILLER BANKASI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ING BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ING BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'INTESA SANPAOLO S.p.A'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'INTESA SANPAOLO S.p.A',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ISTANBUL TAKAS VE SAKLAMA BANKASI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ISTANBUL TAKAS VE SAKLAMA BANKASI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'JP MORGAN CHASE BANK NA MERK COL.OH'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'JP MORGAN CHASE BANK NA MERK COL.OH',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'KUVEYT TURK KATILIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'KUVEYT TURK KATILIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'MERKEZI KAYIT KURULUSU'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'MERKEZI KAYIT KURULUSU',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'MERRILL LYNCH YATIRIM BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'MERRILL LYNCH YATIRIM BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'NUROL YATIRIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'NUROL YATIRIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ODEA BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ODEA BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'PASHA YATIRIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'PASHA YATIRIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'RABOBANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'RABOBANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'SEKERBANK T.A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'SEKERBANK T.A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'SOCIETE GENERALE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'SOCIETE GENERALE',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'STANDARD CHARTERED YATIRIM BANKASI TURK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'STANDARD CHARTERED YATIRIM BANKASI TURK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.C.MERKEZ BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.C.MERKEZ BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.EKONOMI BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.EKONOMI BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.GARANTI BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.GARANTI BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.IHRACAT KREDI BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.IHRACAT KREDI BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.IS BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.IS BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.KALKINMA BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.KALKINMA BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.SINAI KALK. BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.SINAI KALK. BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'T.VAKIFLAR BANKASI T.A.O.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'T.VAKIFLAR BANKASI T.A.O.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'TC ZIRAAT BANKASI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'TC ZIRAAT BANKASI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'THE ROYAL BANK OF SCOTLAND N.V. ISTANBUL'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'THE ROYAL BANK OF SCOTLAND N.V. ISTANBUL',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'TURKISHBANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'TURKISHBANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'TURKIYE FINANS KATILIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'TURKIYE FINANS KATILIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'TURKLAND BANK A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'TURKLAND BANK A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'VAKIF KATILIM BANKASI'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'VAKIF KATILIM BANKASI',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'WESTDEUTSCHE LANDESBANK GIROZENTRAL'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'WESTDEUTSCHE LANDESBANK GIROZENTRAL',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'YAPI VE KREDI BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'YAPI VE KREDI BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Turkey'
      AND BankName = 'ZIRAAT KATILIM BANKASI A.S.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Turkey', 1, 'ZIRAAT KATILIM BANKASI A.S.',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;



IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'BANGKOK BANK PUBLIC COMPANY LIMITED (BBL)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'BANGKOK BANK PUBLIC COMPANY LIMITED (BBL)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'BANK OF AYUDHYA PUBLIC COMPANY LIMITED (BAY)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'BANK OF AYUDHYA PUBLIC COMPANY LIMITED (BAY)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'CIMB THAI BANK PUBLIC COMPANY LIMITED (CIMBT)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'CIMB THAI BANK PUBLIC COMPANY LIMITED (CIMBT)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'KASIKORNBANK PUBLIC COMPANY LIMITED (KBANK)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'KASIKORNBANK PUBLIC COMPANY LIMITED (KBANK)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'KIATNAKIN BANK PUBLIC COMPANY LIMITED (KK)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'KIATNAKIN BANK PUBLIC COMPANY LIMITED (KK)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'KRUNG THAI BANK PUBLIC COMPANY LIMITED (KTB)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'KRUNG THAI BANK PUBLIC COMPANY LIMITED (KTB)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Thailand'
      AND BankName = 'SIAM COMMERCIAL BANK PUBLIC COMPANY LIMITED (SCB)'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Thailand', 1, 'SIAM COMMERCIAL BANK PUBLIC COMPANY LIMITED (SCB)',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;


IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'BANK OF CEYLON'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'BANK OF CEYLON',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'STANDARD CHARTED BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'STANDARD CHARTED BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'CITIBANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'CITIBANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'HABIB BANK LAKE VIEW'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'HABIB BANK LAKE VIEW',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'HATTON NATIONAL BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'HATTON NATIONAL BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'HONGKONG SHANGHAI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'HONGKONG SHANGHAI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'INDIAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'INDIAN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'INDIAN OVERSEAS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'INDIAN OVERSEAS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'PEOPLES BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'PEOPLES BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'STATE BANK OF INDIA'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'STATE BANK OF INDIA',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'NATIONS TRUST BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'NATIONS TRUST BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'DEUTSCHE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'DEUTSCHE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'National Development BANK PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'National Development BANK PLC',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'MCB BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'MCB BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'SEYLAN BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'SEYLAN BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'PUBLIC BANK BERHAD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'PUBLIC BANK BERHAD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'UNION BANK - COLOMBO'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'UNION BANK - COLOMBO',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'PAN ASIA BANK LTD'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'PAN ASIA BANK LTD',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'KOREA EXCHANGE BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'KOREA EXCHANGE BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'SOCIETE GENERALE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'SOCIETE GENERALE',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'ICICI BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'ICICI BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'SCOTIA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'SCOTIA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'DFCC VARDHANA BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'DFCC VARDHANA BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'AMANA BANK LIMITED'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'AMANA BANK LIMITED',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'AXIS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'AXIS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'REGIONAL RURAL DEV. BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'REGIONAL RURAL DEV. BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'NATIONAL SAVINGS BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'NATIONAL SAVINGS BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'SANASA DEVELOPMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'SANASA DEVELOPMENT BANK',
        NULL, NULL, NULL, NULL, NULL,
        GETUTCDATE(), 'System', NULL, NULL
    );
END;
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'HDFC BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'HDFC BANK', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'CITIZENS DEV BUSINESS FINANCE'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'CITIZENS DEV BUSINESS FINANCE', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'REGIONAL DEVELOPMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'REGIONAL DEVELOPMENT BANK', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'STATE MORTGAGE and INVESTMENT BANK'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'STATE MORTGAGE and INVESTMENT BANK', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Cargills Bank Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Cargills Bank Limited', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'LB Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'LB Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Senkadagala Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Senkadagala Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Commercial Leasing and Finance'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Commercial Leasing and Finance', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Vallibel Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Vallibel Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Central Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Central Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Kanrich Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Kanrich Finance Limited', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Lanka Orix Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Lanka Orix Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Central Bank of Sri Lanka'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Central Bank of Sri Lanka', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Sampath Bank PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Sampath Bank PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Commercial Bank PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Commercial Bank PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Alliance Finance Company PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Alliance Finance Company PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Merchant Bank of Sri Lanka & Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
       NEWID(), 'Mesta', 'Sri Lanka', 1, 'Merchant Bank of Sri Lanka & Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END
IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'HNB Grameen Finance Limited'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'HNB Grameen Finance Limited', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Mercantile Investment and Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'Mercantile Investment and Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.BankProviders 
    WHERE Provider = 'Mesta' 
      AND Country = 'Sri Lanka'
      AND BankName = 'Peoples Leasing & Finance PLC'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Sri Lanka', 1, 'Peoples Leasing & Finance PLC', NULL,
        NULL, NULL, NULL, NULL,
        GETDATE(), 'system', NULL, NULL
    )
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'HSBC Bank Viet Nam' AND EasyLinkBranchCode = '458761')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'HSBC Bank Viet Nam', NULL, NULL, '458761', NULL, '458761', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'CAKE BY VP VPBANK' AND EasyLinkBranchCode = '546034')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'CAKE BY VP VPBANK', NULL, NULL, '546034', NULL, '546034', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Ubank-NHS Ubank by VPBank' AND EasyLinkBranchCode = '546035')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Ubank-NHS Ubank by VPBank', NULL, NULL, '546035', NULL, '546035', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'KasikornBank Public Company Limited' AND EasyLinkBranchCode = '668888')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'KasikornBank Public Company Limited', NULL, NULL, '668888', NULL, '668888', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'DBS BANK LTD. HO CHI MINH CITY BRANCH' AND EasyLinkBranchCode = '796500')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'DBS BANK LTD. HO CHI MINH CITY BRANCH', NULL, NULL, '796500', NULL, '796500', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'NONGHYUP' AND EasyLinkBranchCode = '801011')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'NONGHYUP', NULL, NULL, '801011', NULL, '801011', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Timo Digital Bank by BVBank' AND EasyLinkBranchCode = '963388')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Timo Digital Bank by BVBank', NULL, NULL, '963388', NULL, '963388', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Umee by KienlongBank' AND EasyLinkBranchCode = '963399')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Umee by KienlongBank', NULL, NULL, '963399', NULL, '963399', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Saigon Bank For Industry And Trade' AND EasyLinkBranchCode = '970400')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Saigon Bank For Industry And Trade', NULL, NULL, '970400', NULL, '970400', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Sai Gon Thuong Tin Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970403')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Sai Gon Thuong Tin Commercial Joint Stock Bank', NULL, NULL, '970403', NULL, '970403', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Bank For Agriculture And Rural Development' AND EasyLinkBranchCode = '970405')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Bank For Agriculture And Rural Development', NULL, NULL, '970405', NULL, '970405', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vikki Digital Bank Limited' AND EasyLinkBranchCode = '970406')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vikki Digital Bank Limited', NULL, NULL, '970406', NULL, '970406', GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Global Petro Bank' AND EasyLinkBranchCode = '970408')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Global Petro Bank', NULL, NULL, '970408', NULL, '970408', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Bac A Bank' AND EasyLinkBranchCode = '970409')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Bac A Bank', NULL, NULL, '970409', NULL, '970409', GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Public Joint Stock Commercial Bank' AND EasyLinkBranchCode = '970412')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Public Joint Stock Commercial Bank', NULL, NULL, '970412', NULL, '970412', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Modern Bank of Vietnam' AND EasyLinkBranchCode = '970414')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Modern Bank of Vietnam', NULL, NULL, '970414', NULL, '970414', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Joint Stock Commercial Bank For Industry And Trade' AND EasyLinkBranchCode = '970415')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Joint Stock Commercial Bank For Industry And Trade', NULL, NULL, '970415', NULL, '970415', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Asia Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970416')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Asia Commercial Joint Stock Bank', NULL, NULL, '970416', NULL, '970416', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Jsc Bank For Investment And Development Of Vietnam' AND EasyLinkBranchCode = '970418')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Jsc Bank For Investment And Development Of Vietnam', NULL, NULL, '970418', NULL, '970418', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'National Citizen Bank' AND EasyLinkBranchCode = '970419')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'National Citizen Bank', NULL, NULL, '970419', NULL, '970419', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Russia Bank' AND EasyLinkBranchCode = '970421')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Russia Bank', NULL, NULL, '970421', NULL, '970421', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Military Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970422')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Military Commercial Joint Stock Bank', NULL, NULL, '970422', NULL, '970422', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Tien Phong Bank' AND EasyLinkBranchCode = '970423')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Tien Phong Bank', NULL, NULL, '970423', NULL, '970423', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Shinhan Bank (Vietnam) Limited' AND EasyLinkBranchCode = '970424')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Shinhan Bank (Vietnam) Limited', NULL, NULL, '970424', NULL, '970424', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'An Binh Bank' AND EasyLinkBranchCode = '970425')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'An Binh Bank', NULL, NULL, '970425', NULL, '970425', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Maritime Bank' AND EasyLinkBranchCode = '970426')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Maritime Bank', NULL, NULL, '970426', NULL, '970426', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Viet A Bank' AND EasyLinkBranchCode = '970427')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Viet A Bank', NULL, NULL, '970427', NULL, '970427', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Nam A Bank' AND EasyLinkBranchCode = '970428')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Nam A Bank', NULL, NULL, '970428', NULL, '970428', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Sai Gon Joint Stock Commercial Bank' AND EasyLinkBranchCode = '970429')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Sai Gon Joint Stock Commercial Bank', NULL, NULL, '970429', NULL, '970429', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Joint Stock Commercial Petrolimex Bank' AND EasyLinkBranchCode = '970430')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Joint Stock Commercial Petrolimex Bank', NULL, NULL, '970430', NULL, '970430', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Export Import Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970431')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Export Import Commercial Joint Stock Bank', NULL, NULL, '970431', NULL, '970431', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Prosperity Bank' AND EasyLinkBranchCode = '970432')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Prosperity Bank', NULL, NULL, '970432', NULL, '970432', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Thuong Tin Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970433')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Thuong Tin Commercial Joint Stock Bank', NULL, NULL, '970433', NULL, '970433', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Indovina Bank Ltd.' AND EasyLinkBranchCode = '970434')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Indovina Bank Ltd.', NULL, NULL, '970434', NULL, '970434', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Jsc Bank For Foreign Trade Of Vietnam' AND EasyLinkBranchCode = '970436')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Jsc Bank For Foreign Trade Of Vietnam', NULL, NULL, '970436', NULL, '970436', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Ho Chi Minh City Housing Development Bank' AND EasyLinkBranchCode = '970437')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Ho Chi Minh City Housing Development Bank', NULL, NULL, '970437', NULL, '970437', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Bao Viet Bank' AND EasyLinkBranchCode = '970438')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Bao Viet Bank', NULL, NULL, '970438', NULL, '970438', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Public Bank Vietnam' AND EasyLinkBranchCode = '970439')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Public Bank Vietnam', NULL, NULL, '970439', NULL, '970439', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'South East Asia Bank' AND EasyLinkBranchCode = '970440')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'South East Asia Bank', NULL, NULL, '970440', NULL, '970440', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam International Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970441')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam International Commercial Joint Stock Bank', NULL, NULL, '970441', NULL, '970441', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Hong Leong Bank (Vietnam) Limited' AND EasyLinkBranchCode = '970442')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Hong Leong Bank (Vietnam) Limited', NULL, NULL, '970442', NULL, '970442', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Saigon Hanoi Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970443')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Saigon Hanoi Commercial Joint Stock Bank', NULL, NULL, '970443', NULL, '970443', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietcombank Neo Limited' AND EasyLinkBranchCode = '970444')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietcombank Neo Limited', NULL, NULL, '970444', NULL, '970444', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'CoOperative Bank Of Viet Nam' AND EasyLinkBranchCode = '970446')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'CoOperative Bank Of Viet Nam', NULL, NULL, '970446', NULL, '970446', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Orient Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970448')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Orient Commercial Joint Stock Bank', NULL, NULL, '970448', NULL, '970448', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Fortune Vietnam Joint Stock Commercial Bank' AND EasyLinkBranchCode = '970449')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Fortune Vietnam Joint Stock Commercial Bank', NULL, NULL, '970449', NULL, '970449', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Kien Long Commercial Joint Stock Bank' AND EasyLinkBranchCode = '970452')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Kien Long Commercial Joint Stock Bank', NULL, NULL, '970452', NULL, '970452', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Ban Viet Bank' AND EasyLinkBranchCode = '970454')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Ban Viet Bank', NULL, NULL, '970454', NULL, '970454', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Industrial Bank Of Korea  Ha Noi Branch' AND EasyLinkBranchCode = '970455')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Industrial Bank Of Korea  Ha Noi Branch', NULL, NULL, '970455', NULL, '970455', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Woori Bank Vietnam' AND EasyLinkBranchCode = '970457')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Woori Bank Vietnam', NULL, NULL, '970457', NULL, '970457', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'United Overseas Bank' AND EasyLinkBranchCode = '970458')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'United Overseas Bank', NULL, NULL, '970458', NULL, '970458', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'KB Kookmin Bank Ha Noi Branch' AND EasyLinkBranchCode = '970462')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'KB Kookmin Bank Ha Noi Branch', NULL, NULL, '970462', NULL, '970462', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'KB Kookmin Bank - Ho Chi Minh Branch' AND EasyLinkBranchCode = '970463')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'KB Kookmin Bank - Ho Chi Minh Branch', NULL, NULL, '970463', NULL, '970463', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Keb Hana Bank Ho Chi Minh Branch' AND EasyLinkBranchCode = '970466')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Keb Hana Bank Ho Chi Minh Branch', NULL, NULL, '970466', NULL, '970466', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Keb Hana Bank Ha Noi Branch' AND EasyLinkBranchCode = '970467')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Keb Hana Bank Ha Noi Branch', NULL, NULL, '970467', NULL, '970467', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Viettel Money' AND EasyLinkBranchCode = '971005')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Viettel Money', NULL, NULL, '971005', NULL, '971005', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'VNPT Fintech' AND EasyLinkBranchCode = '971011')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'VNPT Fintech', NULL, NULL, '971011', NULL, '971011', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Vietnam Bank for Social Policies' AND EasyLinkBranchCode = '999888')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Vietnam Bank for Social Policies', NULL, NULL, '999888', NULL, '999888', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'ANZ Vietnam' AND EasyLinkBranchCode = 'ANZ')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'ANZ Vietnam', NULL, NULL, 'ANZ', NULL, 'ANZ', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Bangkok Bank' AND EasyLinkBranchCode = 'BKB')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Bangkok Bank', NULL, NULL, 'BKB', NULL, 'BKB', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'BNP Paribas' AND EasyLinkBranchCode = 'BNP-Paribas HCM')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'BNP Paribas', NULL, NULL, 'BNP-Paribas HCM', NULL, 'BNP-Paribas HCM', GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Bank of Communications' AND EasyLinkBranchCode = 'BOCOM')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Bank of Communications', NULL, NULL, 'BOCOM', NULL, 'BOCOM', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Bank of India' AND EasyLinkBranchCode = 'BOI')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Bank of India', NULL, NULL, 'BOI', NULL, 'BOI', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Bank Sinopac' AND EasyLinkBranchCode = 'BSP')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Bank Sinopac', NULL, NULL, 'BSP', NULL, 'BSP', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'THE BUSAN BANK CO.,LTD' AND EasyLinkBranchCode = 'Busan Bank')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'THE BUSAN BANK CO.,LTD', NULL, NULL, 'Busan Bank', NULL, 'Busan Bank', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'China Construction Bank Corporation' AND EasyLinkBranchCode = 'CCB')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'China Construction Bank Corporation', NULL, NULL, 'CCB', NULL, 'CCB', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Citibank Vietnam' AND EasyLinkBranchCode = 'CITIBANK')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Citibank Vietnam', NULL, NULL, 'CITIBANK', NULL, 'CITIBANK', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'ChinaTrust Commercial Bank' AND EasyLinkBranchCode = 'CTBC Bank')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'ChinaTrust Commercial Bank', NULL, NULL, 'CTBC Bank', NULL, 'CTBC Bank', GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'E.SUN Commercial Bank' AND EasyLinkBranchCode = 'E SUN Bank')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'E.SUN Commercial Bank', NULL, NULL, 'E SUN Bank', NULL, 'E SUN Bank', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'First Commercial Bank' AND EasyLinkBranchCode = 'First Commercial Bank')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'First Commercial Bank', NULL, NULL, 'First Commercial Bank', NULL, 'First Commercial Bank', GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Viet Nam' AND BankName = 'Huanan Commercial Bank, Ltd' AND EasyLinkBranchCode = 'Hua Nan Bank')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Viet Nam', 1, 'Huanan Commercial Bank, Ltd', NULL, NULL, 'Hua Nan Bank', NULL, 'Hua Nan Bank', GETUTCDATE(), 'System', NULL, NULL);

-- 002
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'BANGKOK BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '002') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'BANGKOK BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '002', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 004
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'KASIKORNBANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '004') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'KASIKORNBANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '004', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 006
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'KRUNGTHAI BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '006') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'KRUNGTHAI BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '006', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 011
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'TMB BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '011') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'TMB BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '011', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 014
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'SIAM COMMERCIAL BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '014') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'SIAM COMMERCIAL BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '014', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 017
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'CITIBANK N.A.' AND EasyLinkBranchCode = '017') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'CITIBANK N.A.', NULL, NULL, NULL, '017', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 020
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'STANDARD CHARTERED BANK (THAI) PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '020') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'STANDARD CHARTERED BANK (THAI) PUBLIC CO.,LTD.', NULL, NULL, NULL, '020', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 022
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'CIMB THAI PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '022') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'CIMB THAI PUBLIC CO.,LTD.', NULL, NULL, NULL, '022', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 024
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'UNITED OVERSEAS BANK (THAI) PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '024') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'UNITED OVERSEAS BANK (THAI) PUBLIC CO.,LTD.', NULL, NULL, NULL, '024', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 025
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'BANK OF AYUDHYA PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '025') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'BANK OF AYUDHYA PUBLIC CO.,LTD.', NULL, NULL, NULL, '025', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 029
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'INDIAN OVERSEA (THAI) BANK PUBLIC COMPANY LTD' AND EasyLinkBranchCode = '029') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'INDIAN OVERSEA (THAI) BANK PUBLIC COMPANY LTD', NULL, NULL, NULL, '029', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 030
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'GOVERNMENT SAVING BANK' AND EasyLinkBranchCode = '030') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'GOVERNMENT SAVING BANK', NULL, NULL, NULL, '030', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 031
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'HONGKONG & SHANGHAI BANKING CORPORATION LTD.' AND EasyLinkBranchCode = '031') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'HONGKONG & SHANGHAI BANKING CORPORATION LTD.', NULL, NULL, NULL, '031', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 032
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'DEUTSCHE BANK AKTIENGESELLSCHAFT' AND EasyLinkBranchCode = '032') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'DEUTSCHE BANK AKTIENGESELLSCHAFT', NULL, NULL, NULL, '032', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 033
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'GOVERNMENT HOUSING BANK' AND EasyLinkBranchCode = '033') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'GOVERNMENT HOUSING BANK', NULL, NULL, NULL, '033', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 034
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'BANK FOR AGRICULTURAL AND AGRICULTURAL CO-OPERATIVES' AND EasyLinkBranchCode = '034') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'BANK FOR AGRICULTURAL AND AGRICULTURAL CO-OPERATIVES', NULL, NULL, NULL, '034', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 039
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'MIZUHO CORPORATE BANK LTD.BANGKOK' AND EasyLinkBranchCode = '039') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'MIZUHO CORPORATE BANK LTD.BANGKOK', NULL, NULL, NULL, '039', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 045
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'BNP PARIBAS' AND EasyLinkBranchCode = '045') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'BNP PARIBAS', NULL, NULL, NULL, '045', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 052
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'BANK OF CHINA (THAI) PUBLIC COMPANY LIMITED' AND EasyLinkBranchCode = '052') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'BANK OF CHINA (THAI) PUBLIC COMPANY LIMITED', NULL, NULL, NULL, '052', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 066
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'ISLAMIC BANK OF THAILAND' AND EasyLinkBranchCode = '066') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'ISLAMIC BANK OF THAILAND', NULL, NULL, NULL, '066', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 067
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'TISCO BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '067') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'TISCO BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '067', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 069
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'KIATNAKIN BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '069') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'KIATNAKIN BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '069', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 070
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA (THAI) PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '070') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA (THAI) PUBLIC CO.,LTD.', NULL, NULL, NULL, '070', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 071
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'THAI CREDIT RETAIL BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '071') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'THAI CREDIT RETAIL BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '071', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 073
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Thailand' AND BankName = 'LAND AND HOUSES RETAIL BANK PUBLIC CO.,LTD.' AND EasyLinkBranchCode = '073') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Thailand', 1, 'LAND AND HOUSES RETAIL BANK PUBLIC CO.,LTD.', NULL, NULL, NULL, '073', NULL, GETUTCDATE(), 'System', NULL, NULL);
-- 130
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Equity Bank' AND EasyLinkBranchCode = '130') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Equity Bank', NULL, NULL, NULL, '130', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 199
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Maendeleo Bank' AND EasyLinkBranchCode = '199') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Maendeleo Bank', NULL, NULL, NULL, '199', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 264
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'National Bank of Commerce' AND EasyLinkBranchCode = '264') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'National Bank of Commerce', NULL, NULL, NULL, '264', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 286
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'DCB Commercial Bank' AND EasyLinkBranchCode = '286') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'DCB Commercial Bank', NULL, NULL, NULL, '286', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 351
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Stanbic Bank' AND EasyLinkBranchCode = '351') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Stanbic Bank', NULL, NULL, NULL, '351', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 372
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Absa Bank Tanzania' AND EasyLinkBranchCode = '372') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Absa Bank Tanzania', NULL, NULL, NULL, '372', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 452
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Ecobank Tanzania Limited' AND EasyLinkBranchCode = '452') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Ecobank Tanzania Limited', NULL, NULL, NULL, '452', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 475
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Bank of Africa' AND EasyLinkBranchCode = '475') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Bank of Africa', NULL, NULL, NULL, '475', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59416
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Bank of Baroda' AND EasyLinkBranchCode = '59416') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Bank of Baroda', NULL, NULL, NULL, '59416', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59417
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Canara Bank' AND EasyLinkBranchCode = '59417') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Canara Bank', NULL, NULL, NULL, '59417', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59418
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Commercial Bank of Africa' AND EasyLinkBranchCode = '59418') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Commercial Bank of Africa', NULL, NULL, NULL, '59418', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59419
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Access Bank' AND EasyLinkBranchCode = '59419') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Access Bank', NULL, NULL, NULL, '59419', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59420
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Exim Bank' AND EasyLinkBranchCode = '59420') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Exim Bank', NULL, NULL, NULL, '59420', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59421
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'First National Bank of Tanzania' AND EasyLinkBranchCode = '59421') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'First National Bank of Tanzania', NULL, NULL, NULL, '59421', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59422
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Letshego Bank' AND EasyLinkBranchCode = '59422') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Letshego Bank', NULL, NULL, NULL, '59422', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59423
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'NMB Bank' AND EasyLinkBranchCode = '59423') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'NMB Bank', NULL, NULL, NULL, '59423', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59424
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Yetu Microfinance' AND EasyLinkBranchCode = '59424') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Yetu Microfinance', NULL, NULL, NULL, '59424', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59425
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Akiba Commercial Bank' AND EasyLinkBranchCode = '59425') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Akiba Commercial Bank', NULL, NULL, NULL, '59425', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59426
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'BancABC' AND EasyLinkBranchCode = '59426') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'BancABC', NULL, NULL, NULL, '59426', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 59427
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'United Bank for Africa' AND EasyLinkBranchCode = '59427') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'United Bank for Africa', NULL, NULL, NULL, '59427', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 694
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'I&M Bank' AND EasyLinkBranchCode = '694') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'I&M Bank', NULL, NULL, NULL, '694', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 753
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Mkombozi Bank' AND EasyLinkBranchCode = '753') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Mkombozi Bank', NULL, NULL, NULL, '753', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 755
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Amana Bank' AND EasyLinkBranchCode = '755') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Amana Bank', NULL, NULL, NULL, '755', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 889
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'KCB Bank' AND EasyLinkBranchCode = '889') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'KCB Bank', NULL, NULL, NULL, '889', NULL, GETUTCDATE(), 'System', NULL, NULL);

-- 918
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Tanzania, United Republic of' AND BankName = 'Guaranty Trust Bank' AND EasyLinkBranchCode = '918') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Tanzania, United Republic of', 1, 'Guaranty Trust Bank', NULL, NULL, NULL, '918', NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders 
               WHERE Provider = 'Easylink' 
                 AND Country = 'Tanzania, United Republic of' 
                 AND BankName = 'Guaranty Trust Bank' 
                 AND EasyLinkBranchCode = '918') 
INSERT INTO Master.BankProviders 
(Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Tanzania, United Republic of', 1, 'Guaranty Trust Bank', NULL, NULL, NULL, '918', NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders 
               WHERE Provider = 'Easylink' 
                 AND Country = 'Tanzania, United Republic of' 
                 AND BankName = 'CRDB' 
                 AND EasyLinkBranchCode = '920') 
INSERT INTO Master.BankProviders 
(Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Tanzania, United Republic of', 1, 'CRDB', NULL, NULL, NULL, '920', NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders 
               WHERE Provider = 'Easylink' 
                 AND Country = 'Taiwan, China' 
                 AND BankName = 'Bank of Taiwan' 
                 AND EasyLinkBranchCode = '004') 
INSERT INTO Master.BankProviders 
(Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Taiwan, China', 1, 'Bank of Taiwan', NULL, NULL, NULL, '004', NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders 
               WHERE Provider = 'Easylink' 
                 AND Country = 'Taiwan, China' 
                 AND BankName = 'Land Bank of Taiwan' 
                 AND EasyLinkBranchCode = '005') 
INSERT INTO Master.BankProviders 
(Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Taiwan, China', 1, 'Land Bank of Taiwan', NULL, NULL, NULL, '005', NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders 
               WHERE Provider = 'Easylink' 
                 AND Country = 'Taiwan, China' 
                 AND BankName = 'Taiwan Cooperative Bank' 
                 AND EasyLinkBranchCode = '006') 
INSERT INTO Master.BankProviders 
(Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Taiwan, China', 1, 'Taiwan Cooperative Bank', NULL, NULL, NULL, '006', NULL, GETUTCDATE(), 'System', NULL, NULL);
-- First Commercial Bank
IF NOT EXISTS (
    SELECT 1
    FROM Master.BankProviders
    WHERE Provider = 'Mesta'
      AND Country = 'Taiwan'
      AND BankName = 'First Commercial Bank'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Taiwan', 1, 'First Commercial Bank', NULL,
        '007', NULL, NULL, NULL,
        GETDATE(), 'System', GETDATE(), 'System'
    );
END;

-- Hua Nan Commercial Bank, Ltd.
IF NOT EXISTS (
    SELECT 1
    FROM Master.BankProviders
    WHERE Provider = 'Mesta'
      AND Country = 'Taiwan'
      AND BankName = 'Hua Nan Commercial Bank, Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Taiwan', 1, 'Hua Nan Commercial Bank, Ltd.', NULL,
        '008', NULL, NULL, NULL,
        GETDATE(), 'System', GETDATE(), 'System'
    );
END;

-- Chang Hwa Commercial Bank, Ltd.
IF NOT EXISTS (
    SELECT 1
    FROM Master.BankProviders
    WHERE Provider = 'Mesta'
      AND Country = 'Taiwan'
      AND BankName = 'Chang Hwa Commercial Bank, Ltd.'
)
BEGIN
    INSERT INTO Master.BankProviders (
        Id, Provider, Country, Status, BankName, BranchName,
        MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode,
        CreatedDate, CreatedBy, ModifiedDate, ModifiedBy
    )
    VALUES (
        NEWID(), 'Mesta', 'Taiwan', 1, 'Chang Hwa Commercial Bank, Ltd.', NULL,
        '009', NULL, NULL, NULL,
        GETDATE(), 'System', GETDATE(), 'System'
    );
END;
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Senegal' AND BankName = 'Ecobank SN' AND EasyLinkBranchCode = '411') 
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink','Senegal', 1, 'Ecobank SN', NULL, NULL, NULL, '411', NULL, GETUTCDATE(), 'System', NULL, NULL);


update master.BankProviders set EasyLinkBankCode='010' where Provider='Mesta, Easylink' and Country = 'Bangladesh'  AND BankName = 'AGRANI BANK LTD.'


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'AL-ARAFAH ISLAMI BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '015'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'AL-ARAFAH ISLAMI BANK LTD.';
END




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'AB BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '020'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'AB BANK LTD.';
END






-- BANGLADESH BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH BANK' AND EasyLinkBankCode = '025')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH BANK', NULL, NULL, '025', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANGLADESH COMMERCE BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '030'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANGLADESH COMMERCE BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANGLADESH KRISHI BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '035'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANGLADESH KRISHI BANK';
END




-- BANGLADESH SAMABAYA BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH SAMABAYA BANK LTD.' AND EasyLinkBankCode = '040')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH SAMABAYA BANK LTD.', NULL, NULL, '040', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANGLADESH DEVELOPMENT BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '047'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANGLADESH DEVELOPMENT BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BASIC BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '055'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BASIC BANK LTD.';
END



-- BRAC BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BRAC BANK LTD.' AND EasyLinkBankCode = '060')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BRAC BANK LTD.', NULL, NULL, '060', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANK AL-FALAH LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '065'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANK AL-FALAH LTD';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANK ASIA LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '070'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'BANK ASIA LTD.';
END



-- CITI BANK N A
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'CITI BANK N A' AND EasyLinkBankCode = '075')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'CITI BANK N A', NULL, NULL, '075', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'COMMERCIAL BANK OF CYLON'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '080'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'COMMERCIAL BANK OF CYLON';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'DHAKA BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '085'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'DHAKA BANK LTD.';
END



-- DUTCH-BANGLA BANK LTD
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'DUTCH-BANGLA BANK LTD' AND EasyLinkBankCode = '090')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'DUTCH-BANGLA BANK LTD', NULL, NULL, '090', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'EASTERN BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '095'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'EASTERN BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'EXIM BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '100'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'EXIM BANK LTD.';
END



-- AGRANI BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'AGRANI BANK LTD.' AND EasyLinkBankCode = '010')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'AGRANI BANK LTD.', NULL, NULL, '010', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- AL-ARAFAH ISLAMI BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'AL-ARAFAH ISLAMI BANK LTD.' AND EasyLinkBankCode = '015')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'AL-ARAFAH ISLAMI BANK LTD.', NULL, NULL, '015', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- AB BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'AB BANK LTD.' AND EasyLinkBankCode = '020')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'AB BANK LTD.', NULL, NULL, '020', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- BANGLADESH BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH BANK' AND EasyLinkBankCode = '025')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH BANK', NULL, NULL, '025', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- BANGLADESH COMMERCE BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH COMMERCE BANK LTD.' AND EasyLinkBankCode = '030')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH COMMERCE BANK LTD.', NULL, NULL, '030', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- BANGLADESH KRISHI BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH KRISHI BANK' AND EasyLinkBankCode = '035')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH KRISHI BANK', NULL, NULL, '035', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- BANGLADESH SAMABAYA BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH SAMABAYA BANK LTD.' AND EasyLinkBankCode = '040')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH SAMABAYA BANK LTD.', NULL, NULL, '040', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- BANGLADESH DEVELOPMENT BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BANGLADESH DEVELOPMENT BANK LTD.' AND EasyLinkBankCode = '047')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BANGLADESH DEVELOPMENT BANK LTD.', NULL, NULL, '047', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'FIRST SECURITY ISLAMI BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '105'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'FIRST SECURITY ISLAMI BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'HABIB BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '110'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'HABIB BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'HONGKONG & SHANGHAI BANKING CORP.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '115'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'HONGKONG & SHANGHAI BANKING CORP.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'IFIC BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '120'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'IFIC BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'ISLAMI BANK BANGLDESH LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '125'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'ISLAMI BANK BANGLDESH LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'JAMUNA BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '130'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'JAMUNA BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'JANATA BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '135'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'JANATA BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MERCANTILE BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '140'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MERCANTILE BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MUTUAL TRUST BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '145'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MUTUAL TRUST BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NATIONAL BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '150'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NATIONAL BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NATIONAL BANK OF PAKISTAN'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '155'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NATIONAL BANK OF PAKISTAN';
END


-- NATIONAL CREDIT & COMMERCE BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'NATIONAL CREDIT & COMMERCE BANK LTD.' AND EasyLinkBankCode = '160')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'NATIONAL CREDIT & COMMERCE BANK LTD.', NULL, NULL, '160', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'ONE BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '165'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'ONE BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'PRIME BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '170'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'PRIME BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'PUBALI BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '175'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'PUBALI BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'RAJSHAHI KRISHI UNNAYAN BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '180'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'RAJSHAHI KRISHI UNNAYAN BANK';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'RUPALI BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '185'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'RUPALI BANK LTD.';
END

IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SHAHJALAL ISLAMI BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '190'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SHAHJALAL ISLAMI BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SOCIAL ISLAMI BANK LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '195'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SOCIAL ISLAMI BANK LTD';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SONALI BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '200'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SONALI BANK LTD.';
END


-- SOUTHEAST BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'SOUTHEAST BANK LTD.' AND EasyLinkBankCode = '205')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'SOUTHEAST BANK LTD.', NULL, NULL, '205', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'STANDARD BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '210'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'STANDARD BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'STANDARD CHARTERED BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '215'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'STANDARD CHARTERED BANK';
END




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'STATE BANK OF INDIA'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '220'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'STATE BANK OF INDIA';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'THE CITY BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '225'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'THE CITY BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'ICB ISLAMIC BANK LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '230'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'ICB ISLAMIC BANK LTD';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'THE PREMIER BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '235'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'THE PREMIER BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'TRUST BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '240'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'TRUST BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'UNITED COMMERCIAL BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '245'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'UNITED COMMERCIAL BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'UTTARA BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '250'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'UTTARA BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'WOORI BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '255'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'WOORI BANK';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NRB COMMERCIAL BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '260'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NRB COMMERCIAL BANK LTD.';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'UNION BANK LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '265'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'UNION BANK LTD.';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SBAC BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '270'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'SBAC BANK LIMITED';
END

IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MEGHNA BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '275'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MEGHNA BANK LIMITED';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'PADMA BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '280'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'PADMA BANK LIMITED';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MIDLAND BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '285'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'MIDLAND BANK LIMITED';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NRB BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '290'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'NRB BANK LIMITED';
END

-- MODHUMOTI BANK LIMITED
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'MODHUMOTI BANK LIMITED' AND EasyLinkBankCode = '295')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'MODHUMOTI BANK LIMITED', NULL, NULL, '295', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- GLOBAL ISLAMI BANK LTD.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'GLOBAL ISLAMI BANK LTD.' AND EasyLinkBankCode = '300')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'GLOBAL ISLAMI BANK LTD.', NULL, NULL, '300', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



-- SHIMANTO BANK LIMITED
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'SHIMANTO BANK LIMITED' AND EasyLinkBankCode = '305')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'SHIMANTO BANK LIMITED', NULL, NULL, '305', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'COMMUNITY BANK BANGLADESH LTD.'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '310'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Bangladesh'
        AND BankName = 'COMMUNITY BANK BANGLADESH LTD.';
END



-- BENGAL COMMERCIAL BANK LIMITED
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'BENGAL COMMERCIAL BANK LIMITED' AND EasyLinkBankCode = '315')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'BENGAL COMMERCIAL BANK LIMITED', NULL, NULL, '315', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CITIZENS BANK PLC
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Bangladesh' AND BankName = 'CITIZENS BANK PLC' AND EasyLinkBankCode = '320')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Bangladesh', 1, 'CITIZENS BANK PLC', NULL, NULL, '320', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cambodia' AND BankName = 'Wing' AND EasyLinkBankCode = 'WING')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cambodia', 1, 'Wing', NULL, NULL, 'WING', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cameroon' AND BankName = 'BICEC' AND EasyLinkBankCode = '10001')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cameroon', 1, 'BICEC', NULL, NULL, '10001', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cameroon' AND BankName = 'CBC_Cameroun' AND EasyLinkBankCode = '10008')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cameroon', 1, 'CBC_Cameroun', NULL, NULL, '10008', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cameroon' AND BankName = 'BGFI Cameroun' AND EasyLinkBankCode = '10035')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cameroon', 1, 'BGFI Cameroun', NULL, NULL, '10035', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cameroon' AND BankName = 'CCA_BANK' AND EasyLinkBankCode = '10039')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cameroon', 1, 'CCA_BANK', NULL, NULL, '10039', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cameroon' AND BankName = 'LA_REGIONALE' AND EasyLinkBankCode = '10099')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cameroon', 1, 'LA_REGIONALE', NULL, NULL, '10099', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Cameroon' AND BankName = 'Ecobank CM' AND EasyLinkBankCode = '404')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Cameroon', 1, 'Ecobank CM', NULL, NULL, '404', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANK OF MONTREAL' AND EasyLinkBankCode = '001')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANK OF MONTREAL', NULL, NULL, '001', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




-- BANK OF MONTREAL
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANK OF MONTREAL' AND EasyLinkBankCode = '001')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANK OF MONTREAL', NULL, NULL, '001', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- THE BANK OF NOVA SCOTIA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'THE BANK OF NOVA SCOTIA' AND EasyLinkBankCode = '002')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'THE BANK OF NOVA SCOTIA', NULL, NULL, '002', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- ROYAL BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'ROYAL BANK OF CANADA' AND EasyLinkBankCode = '003')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'ROYAL BANK OF CANADA', NULL, NULL, '003', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- THE TORONTO-DOMINION BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'THE TORONTO-DOMINION BANK' AND EasyLinkBankCode = '004')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'THE TORONTO-DOMINION BANK', NULL, NULL, '004', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BANQUE NATIONALE DU CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANQUE NATIONALE DU CANADA' AND EasyLinkBankCode = '006')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANQUE NATIONALE DU CANADA', NULL, NULL, '006', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CANADIAN IMPERIAL BANK OF COMMERCE
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CANADIAN IMPERIAL BANK OF COMMERCE' AND EasyLinkBankCode = '010')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CANADIAN IMPERIAL BANK OF COMMERCE', NULL, NULL, '010', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- HSBC BANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'HSBC BANK CANADA' AND EasyLinkBankCode = '016')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'HSBC BANK CANADA', NULL, NULL, '016', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CANADIAN WESTERN BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CANADIAN WESTERN BANK' AND EasyLinkBankCode = '030')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CANADIAN WESTERN BANK', NULL, NULL, '030', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BANQUE LAURENTIENNE DU CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANQUE LAURENTIENNE DU CANADA' AND EasyLinkBankCode = '039')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANQUE LAURENTIENNE DU CANADA', NULL, NULL, '039', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANK OF CANADA' AND EasyLinkBankCode = '177')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANK OF CANADA', NULL, NULL, '177', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- ATB FINANCIAL
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'ATB FINANCIAL' AND EasyLinkBankCode = '219')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'ATB FINANCIAL', NULL, NULL, '219', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BANK OF AMERICA NATIONAL ASSOCIATION
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANK OF AMERICA NATIONAL ASSOCIATION' AND EasyLinkBankCode = '241')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANK OF AMERICA NATIONAL ASSOCIATION', NULL, NULL, '241', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- THE BANK OF NEW YORK MELLON
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'THE BANK OF NEW YORK MELLON' AND EasyLinkBankCode = '242')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'THE BANK OF NEW YORK MELLON', NULL, NULL, '242', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MUFG BANK, LTD., CANADA BRANCH
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MUFG BANK, LTD., CANADA BRANCH' AND EasyLinkBankCode = '245')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MUFG BANK, LTD., CANADA BRANCH', NULL, NULL, '245', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BARCLAYS BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BARCLAYS BANK OF CANADA' AND EasyLinkBankCode = '248')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BARCLAYS BANK OF CANADA', NULL, NULL, '248', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BNP PARIBAS
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BNP PARIBAS' AND EasyLinkBankCode = '250')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BNP PARIBAS', NULL, NULL, '250', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CITIBANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CITIBANK CANADA' AND EasyLinkBankCode = '260')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CITIBANK CANADA', NULL, NULL, '260', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- DEUTSCHE BANK AG
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'DEUTSCHE BANK AG' AND EasyLinkBankCode = '265')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'DEUTSCHE BANK AG', NULL, NULL, '265', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Mega International Commercial Bank C
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Mega International Commercial Bank C' AND EasyLinkBankCode = '269')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Mega International Commercial Bank C', NULL, NULL, '269', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- JPMORGAN CHASE BANK, NATIONAL ASSOC.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'JPMORGAN CHASE BANK, NATIONAL ASSOC.' AND EasyLinkBankCode = '270')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'JPMORGAN CHASE BANK, NATIONAL ASSOC.', NULL, NULL, '270', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- KEB HANA BANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'KEB HANA BANK CANADA' AND EasyLinkBankCode = '275')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'KEB HANA BANK CANADA', NULL, NULL, '275', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MIZUHO BANK LTD., CANADA BRANCH
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MIZUHO BANK LTD., CANADA BRANCH' AND EasyLinkBankCode = '277')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MIZUHO BANK LTD., CANADA BRANCH', NULL, NULL, '277', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- UBS BANK (CANADA)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'UBS BANK (CANADA)' AND EasyLinkBankCode = '290')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'UBS BANK (CANADA)', NULL, NULL, '290', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- SBI CANADA BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'SBI CANADA BANK' AND EasyLinkBankCode = '294')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'SBI CANADA BANK', NULL, NULL, '294', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- SUMITOMO MITSUI BANKING CORPORATION CAN.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'SUMITOMO MITSUI BANKING CORPORATION CAN.' AND EasyLinkBankCode = '301')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'SUMITOMO MITSUI BANKING CORPORATION CAN.', NULL, NULL, '301', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- AMEX BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'AMEX BANK OF CANADA' AND EasyLinkBankCode = '303')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'AMEX BANK OF CANADA', NULL, NULL, '303', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- INDUSTRIAL&COMMERCIAL BANK OF CHINA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'INDUSTRIAL&COMMERCIAL BANK OF CHINA' AND EasyLinkBankCode = '307')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'INDUSTRIAL&COMMERCIAL BANK OF CHINA', NULL, NULL, '307', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- BANK OF CHINA (CANADA)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'BANK OF CHINA (CANADA)' AND EasyLinkBankCode = '308')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'BANK OF CHINA (CANADA)', NULL, NULL, '308', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- VANCITY COMMUNITY INVESTMENT BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'VANCITY COMMUNITY INVESTMENT BANK' AND EasyLinkBankCode = '309')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'VANCITY COMMUNITY INVESTMENT BANK', NULL, NULL, '309', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- FIRST NATIONS BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'FIRST NATIONS BANK OF CANADA' AND EasyLinkBankCode = '310')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'FIRST NATIONS BANK OF CANADA', NULL, NULL, '310', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- JP MORGAN BANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'JP MORGAN BANK CANADA' AND EasyLinkBankCode = '314')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'JP MORGAN BANK CANADA', NULL, NULL, '314', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CTBC BANK CORP. (CANADA)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CTBC BANK CORP. (CANADA)' AND EasyLinkBankCode = '315')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CTBC BANK CORP. (CANADA)', NULL, NULL, '315', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- PRESIDENT'S CHOICE BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'PRESIDENT''S CHOICE BANK' AND EasyLinkBankCode = '320')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'PRESIDENT''S CHOICE BANK', NULL, NULL, '320', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- HABIB CANADIAN BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'HABIB CANADIAN BANK' AND EasyLinkBankCode = '321')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'HABIB CANADIAN BANK', NULL, NULL, '321', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CAPITAL ONE BANK (CANADA BRANCH)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CAPITAL ONE BANK (CANADA BRANCH)' AND EasyLinkBankCode = '323')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CAPITAL ONE BANK (CANADA BRANCH)', NULL, NULL, '323', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- STATE STREET
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'STATE STREET' AND EasyLinkBankCode = '327')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'STATE STREET', NULL, NULL, '327', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CITIBANK, NA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CITIBANK, NA' AND EasyLinkBankCode = '328')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CITIBANK, NA', NULL, NULL, '328', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- COMERICA BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'COMERICA BANK' AND EasyLinkBankCode = '330')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'COMERICA BANK', NULL, NULL, '330', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- FIRST COMMERCIAL BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'FIRST COMMERCIAL BANK' AND EasyLinkBankCode = '332')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'FIRST COMMERCIAL BANK', NULL, NULL, '332', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- VersaBank
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'VersaBank' AND EasyLinkBankCode = '334')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'VersaBank', NULL, NULL, '334', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



-- UNITED OVERSEAS BANK LIMITED
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'UNITED OVERSEAS BANK LIMITED' AND EasyLinkBankCode = '335')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'UNITED OVERSEAS BANK LIMITED', NULL, NULL, '335', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CANADIAN TIRE BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CANADIAN TIRE BANK' AND EasyLinkBankCode = '338')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CANADIAN TIRE BANK', NULL, NULL, '338', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- ICICI BANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'ICICI BANK CANADA' AND EasyLinkBankCode = '340')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'ICICI BANK CANADA', NULL, NULL, '340', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- SOCIETE GENERALE (CANADA BRANCH)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'SOCIETE GENERALE (CANADA BRANCH)' AND EasyLinkBankCode = '346')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'SOCIETE GENERALE (CANADA BRANCH)', NULL, NULL, '346', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Digital Commerce Bank
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Digital Commerce Bank' AND EasyLinkBankCode = '352')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Digital Commerce Bank', NULL, NULL, '352', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- SHINHAN BANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'SHINHAN BANK CANADA' AND EasyLinkBankCode = '355')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'SHINHAN BANK CANADA', NULL, NULL, '355', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Home Bank
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Home Bank' AND EasyLinkBankCode = '361')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Home Bank', NULL, NULL, '361', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Wells Fargo Bank NA Canadian Branch
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Wells Fargo Bank NA Canadian Branch' AND EasyLinkBankCode = '362')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Wells Fargo Bank NA Canadian Branch', NULL, NULL, '362', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- PNC BANK CANADA BRANCH
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'PNC BANK CANADA BRANCH' AND EasyLinkBankCode = '365')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'PNC BANK CANADA BRANCH', NULL, NULL, '365', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- China Construction Bank Toronto Br
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'China Construction Bank Toronto Br' AND EasyLinkBankCode = '366')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'China Construction Bank Toronto Br', NULL, NULL, '366', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- WEALTH ONE BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'WEALTH ONE BANK OF CANADA' AND EasyLinkBankCode = '370')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'WEALTH ONE BANK OF CANADA', NULL, NULL, '370', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Bank of China Toronto Branch
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Bank of China Toronto Branch' AND EasyLinkBankCode = '372')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Bank of China Toronto Branch', NULL, NULL, '372', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MOTUS BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MOTUS BANK' AND EasyLinkBankCode = '374')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MOTUS BANK', NULL, NULL, '374', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CIDEL BANK CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CIDEL BANK CANADA' AND EasyLinkBankCode = '378')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CIDEL BANK CANADA', NULL, NULL, '378', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- HAVENTREE BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'HAVENTREE BANK' AND EasyLinkBankCode = '381')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'HAVENTREE BANK', NULL, NULL, '381', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- PEOPLES BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'PEOPLES BANK OF CANADA' AND EasyLinkBankCode = '383')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'PEOPLES BANK OF CANADA', NULL, NULL, '383', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- COMMUNITY TRUST COMPANY LTD
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'COMMUNITY TRUST COMPANY LTD' AND EasyLinkBankCode = '507')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'COMMUNITY TRUST COMPANY LTD', NULL, NULL, '507', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- THE CANADA TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'THE CANADA TRUST COMPANY' AND EasyLinkBankCode = '509')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'THE CANADA TRUST COMPANY', NULL, NULL, '509', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- TRUST LA LAURENTIENNE
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'TRUST LA LAURENTIENNE' AND EasyLinkBankCode = '522')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'TRUST LA LAURENTIENNE', NULL, NULL, '522', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- THE EFFORT TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'THE EFFORT TRUST COMPANY' AND EasyLinkBankCode = '532')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'THE EFFORT TRUST COMPANY', NULL, NULL, '532', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MANULIFE BANK OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MANULIFE BANK OF CANADA' AND EasyLinkBankCode = '540')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MANULIFE BANK OF CANADA', NULL, NULL, '540', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MENNONITE TRUST LIMITED
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MENNONITE TRUST LIMITED' AND EasyLinkBankCode = '547')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MENNONITE TRUST LIMITED', NULL, NULL, '547', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CIBC TRUST CORPORATION
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CIBC TRUST CORPORATION' AND EasyLinkBankCode = '548')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CIBC TRUST CORPORATION', NULL, NULL, '548', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MONTREAL TRUST COMPANY OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MONTREAL TRUST COMPANY OF CANADA' AND EasyLinkBankCode = '550')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MONTREAL TRUST COMPANY OF CANADA', NULL, NULL, '550', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- SUN LIFE FINANCIAL TRUST INC.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'SUN LIFE FINANCIAL TRUST INC.' AND EasyLinkBankCode = '551')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'SUN LIFE FINANCIAL TRUST INC.', NULL, NULL, '551', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- PEACE HILLS TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'PEACE HILLS TRUST COMPANY' AND EasyLinkBankCode = '568')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'PEACE HILLS TRUST COMPANY', NULL, NULL, '568', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- ROYAL TRUST COMPANY (THE)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'ROYAL TRUST COMPANY (THE)' AND EasyLinkBankCode = '570')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'ROYAL TRUST COMPANY (THE)', NULL, NULL, '570', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- ROYAL TRUST CORPORATION OF CANADA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'ROYAL TRUST CORPORATION OF CANADA' AND EasyLinkBankCode = '580')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'ROYAL TRUST CORPORATION OF CANADA', NULL, NULL, '580', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- NATIONAL TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'NATIONAL TRUST COMPANY' AND EasyLinkBankCode = '590')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'NATIONAL TRUST COMPANY', NULL, NULL, '590', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CS ALTERNA BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CS ALTERNA BANK' AND EasyLinkBankCode = '608')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CS ALTERNA BANK', NULL, NULL, '608', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- NATCAN TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'NATCAN TRUST COMPANY' AND EasyLinkBankCode = '612')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'NATCAN TRUST COMPANY', NULL, NULL, '612', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- TD TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'TD TRUST COMPANY' AND EasyLinkBankCode = '613')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'TD TRUST COMPANY', NULL, NULL, '613', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Tangerine Bank
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Tangerine Bank' AND EasyLinkBankCode = '614')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Tangerine Bank', NULL, NULL, '614', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- B2B Bank
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'B2B Bank' AND EasyLinkBankCode = '618')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'B2B Bank', NULL, NULL, '618', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- PEOPLES TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'PEOPLES TRUST COMPANY' AND EasyLinkBankCode = '621')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'PEOPLES TRUST COMPANY', NULL, NULL, '621', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- EQUITABLE BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'EQUITABLE BANK' AND EasyLinkBankCode = '623')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'EQUITABLE BANK', NULL, NULL, '623', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MANULIFE TRUST COMPANY
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MANULIFE TRUST COMPANY' AND EasyLinkBankCode = '626')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MANULIFE TRUST COMPANY', NULL, NULL, '626', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- EDWARD JONES.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'EDWARD JONES.' AND EasyLinkBankCode = '701')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'EDWARD JONES.', NULL, NULL, '701', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Wealthsimple Investments Inc.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Wealthsimple Investments Inc.' AND EasyLinkBankCode = '703')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Wealthsimple Investments Inc.', NULL, NULL, '703', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CENTRAL 1 CREDIT UNION
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CENTRAL 1 CREDIT UNION' AND EasyLinkBankCode = '809')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CENTRAL 1 CREDIT UNION', NULL, NULL, '809', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



-- FEDERATION DES CAISSES DESJ. QUEBEC
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'FEDERATION DES CAISSES DESJ. QUEBEC' AND EasyLinkBankCode = '815')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'FEDERATION DES CAISSES DESJ. QUEBEC', NULL, NULL, '815', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CAISSE FINANCIAL GROUP
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CAISSE FINANCIAL GROUP' AND EasyLinkBankCode = '819')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CAISSE FINANCIAL GROUP', NULL, NULL, '819', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CREDIT UNIONS IN NOVA SCOTIA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CREDIT UNIONS IN NOVA SCOTIA' AND EasyLinkBankCode = '821')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CREDIT UNIONS IN NOVA SCOTIA', NULL, NULL, '821', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CENTRAL 1 CREDIT UNION
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CENTRAL 1 CREDIT UNION' AND EasyLinkBankCode = '828')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CENTRAL 1 CREDIT UNION', NULL, NULL, '828', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- FED. DES CAISSES POP. DE L'ONTARIO
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'FED. DES CAISSES POP. DE L''ONTARIO' AND EasyLinkBankCode = '829')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'FED. DES CAISSES POP. DE L''ONTARIO', NULL, NULL, '829', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CREDIT UNIONS IN NEW BRUNSWICK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CREDIT UNIONS IN NEW BRUNSWICK' AND EasyLinkBankCode = '831')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CREDIT UNIONS IN NEW BRUNSWICK', NULL, NULL, '831', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- MERIDIAN CREDIT UNION LIMITED.
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'MERIDIAN CREDIT UNION LIMITED.' AND EasyLinkBankCode = '837')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'MERIDIAN CREDIT UNION LIMITED.', NULL, NULL, '837', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Atlantic Central
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Atlantic Central' AND EasyLinkBankCode = '839')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Atlantic Central', NULL, NULL, '839', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- ALTERNA SAVINGS AND CREDIT UNION LTD
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'ALTERNA SAVINGS AND CREDIT UNION LTD' AND EasyLinkBankCode = '842')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'ALTERNA SAVINGS AND CREDIT UNION LTD', NULL, NULL, '842', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Atlantic Central (additional code)
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Atlantic Central' AND EasyLinkBankCode = '849')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Atlantic Central', NULL, NULL, '849', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CREDIT UNIONS IN ONTARIO
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CREDIT UNIONS IN ONTARIO' AND EasyLinkBankCode = '851')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CREDIT UNIONS IN ONTARIO', NULL, NULL, '851', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CONCENTRA BANK
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CONCENTRA BANK' AND EasyLinkBankCode = '853')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CONCENTRA BANK', NULL, NULL, '853', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- FED. DES CAISSES POP. ACADIENNES
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'FED. DES CAISSES POP. ACADIENNES' AND EasyLinkBankCode = '865')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'FED. DES CAISSES POP. ACADIENNES', NULL, NULL, '865', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CREDIT UNION CENTRAL OF MANITOBA
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CREDIT UNION CENTRAL OF MANITOBA' AND EasyLinkBankCode = '879')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CREDIT UNION CENTRAL OF MANITOBA', NULL, NULL, '879', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CREDIT UNION CENTRAL OF SASKATCHEWAN
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CREDIT UNION CENTRAL OF SASKATCHEWAN' AND EasyLinkBankCode = '889')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CREDIT UNION CENTRAL OF SASKATCHEWAN', NULL, NULL, '889', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- CAISSE POPULAIRE ALLIANCE LIMITEE
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'CAISSE POPULAIRE ALLIANCE LIMITEE' AND EasyLinkBankCode = '890')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'CAISSE POPULAIRE ALLIANCE LIMITEE', NULL, NULL, '890', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Credit Union Central Alberta Limited
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Canada' AND BankName = 'Credit Union Central Alberta Limited' AND EasyLinkBankCode = '899')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Canada', 1, 'Credit Union Central Alberta Limited', NULL, NULL, '899', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);





IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China Construction Bank \u4e2d\u56fd\u5efa\u8bbe\u94f6\u884c' AND EasyLinkBankCode = '001')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China Construction Bank \u4e2d\u56fd\u5efa\u8bbe\u94f6\u884c', NULL, NULL, '001', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Industrial and Commercial Bank of China \u4e2d\u56fd\u5de5\u5546\u94f6\u884c' AND EasyLinkBankCode = '002')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Industrial and Commercial Bank of China \u4e2d\u56fd\u5de5\u5546\u94f6\u884c', NULL, NULL, '002', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Agricultural Bank of China \u4e2d\u56fd\u519c\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '003')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Agricultural Bank of China \u4e2d\u56fd\u519c\u4e1a\u94f6\u884c', NULL, NULL, '003', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of China \u4e2d\u56fd\u94f6\u884c' AND EasyLinkBankCode = '004')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of China \u4e2d\u56fd\u94f6\u884c', NULL, NULL, '004', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Communications \u4ea4\u901a\u94f6\u884c' AND EasyLinkBankCode = '005')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Communications \u4ea4\u901a\u94f6\u884c', NULL, NULL, '005', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Postal Savings Bank of China \u4e2d\u56fd\u90ae\u653f\u50a8\u84c4\u94f6\u884c' AND EasyLinkBankCode = '006')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Postal Savings Bank of China \u4e2d\u56fd\u90ae\u653f\u50a8\u84c4\u94f6\u884c', NULL, NULL, '006', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China Minsheng Bank \u4e2d\u56fd\u6c11\u751f\u94f6\u884c' AND EasyLinkBankCode = '007')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China Minsheng Bank \u4e2d\u56fd\u6c11\u751f\u94f6\u884c', NULL, NULL, '007', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China Merchants Bank \u4e2d\u56fd\u62db\u5546\u94f6\u884c' AND EasyLinkBankCode = '008')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China Merchants Bank \u4e2d\u56fd\u62db\u5546\u94f6\u884c', NULL, NULL, '008', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China CITIC Bank \u4e2d\u56fd\u4e2d\u4fe1\u94f6\u884c' AND EasyLinkBankCode = '009')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China CITIC Bank \u4e2d\u56fd\u4e2d\u4fe1\u94f6\u884c', NULL, NULL, '009', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Ping An Bank \u5e73\u5b89\u94f6\u884c' AND EasyLinkBankCode = '010')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Ping An Bank \u5e73\u5b89\u94f6\u884c', NULL, NULL, '010', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China Everbright Bank \u4e2d\u56fd\u5149\u5927\u94f6\u884c' AND EasyLinkBankCode = '011')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China Everbright Bank \u4e2d\u56fd\u5149\u5927\u94f6\u884c', NULL, NULL, '011', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Fujian Rural Credit Cooperative Association \u798f\u5efa\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e' AND EasyLinkBankCode = '022')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Fujian Rural Credit Cooperative Association \u798f\u5efa\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e', NULL, NULL, '022', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Lanzhou \u5170\u5dde\u94f6\u884c' AND EasyLinkBankCode = '023')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Lanzhou \u5170\u5dde\u94f6\u884c', NULL, NULL, '023', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Shenzhen Development Bank (now Ping An Bank) \u6df1\u5733\u53d1\u5c55\u94f6\u884c\uff08\u73b0\u5e73\u5b89\u94f6\u884c\uff09' AND EasyLinkBankCode = '024')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Shenzhen Development Bank (now Ping An Bank) \u6df1\u5733\u53d1\u5c55\u94f6\u884c\uff08\u73b0\u5e73\u5b89\u94f6\u884c\uff09', NULL, NULL, '024', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Guilin Bank \u6842\u6797\u94f6\u884c' AND EasyLinkBankCode = '025')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Guilin Bank \u6842\u6797\u94f6\u884c', NULL, NULL, '025', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Qingdao \u9752\u5c9b\u94f6\u884c' AND EasyLinkBankCode = '026')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Qingdao \u9752\u5c9b\u94f6\u884c', NULL, NULL, '026', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Jiangsu Rural Credit Cooperative Association \u6c5f\u82cf\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e' AND EasyLinkBankCode = '027')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Jiangsu Rural Credit Cooperative Association \u6c5f\u82cf\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e', NULL, NULL, '027', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Harbin Bank \u54c8\u5c14\u6ee8\u94f6\u884c' AND EasyLinkBankCode = '028')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Harbin Bank \u54c8\u5c14\u6ee8\u94f6\u884c', NULL, NULL, '028', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Foshan Shunde Rural Commercial Bank \u4f5b\u5c71\u987a\u5fb7\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '029')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Foshan Shunde Rural Commercial Bank \u4f5b\u5c71\u987a\u5fb7\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '029', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Baoshang Bank \u5305\u5546\u94f6\u884c' AND EasyLinkBankCode = '030')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Baoshang Bank \u5305\u5546\u94f6\u884c', NULL, NULL, '030', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China Bohai Bank \u4e2d\u56fd\u6e24\u6d77\u94f6\u884c' AND EasyLinkBankCode = '031')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China Bohai Bank \u4e2d\u56fd\u6e24\u6d77\u94f6\u884c', NULL, NULL, '031', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Guangxi Rural Credit Cooperative Association \u5e7f\u897f\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e' AND EasyLinkBankCode = '032')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Guangxi Rural Credit Cooperative Association \u5e7f\u897f\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e', NULL, NULL, '032', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Ningbo \u5b81\u6ce2\u94f6\u884c' AND EasyLinkBankCode = '033')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Ningbo \u5b81\u6ce2\u94f6\u884c', NULL, NULL, '033', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Panzhihua City Commercial Bank \u6500\u679d\u82b1\u5e02\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '034')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Panzhihua City Commercial Bank \u6500\u679d\u82b1\u5e02\u5546\u4e1a\u94f6\u884c', NULL, NULL, '034', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Zhengzhou \u90d1\u5dde\u94f6\u884c' AND EasyLinkBankCode = '035')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Zhengzhou \u90d1\u5dde\u94f6\u884c', NULL, NULL, '035', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Handan \u90af\u90f8\u94f6\u884c' AND EasyLinkBankCode = '036')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Handan \u90af\u90f8\u94f6\u884c', NULL, NULL, '036', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Guangzhou Rural Commercial Bank \u5e7f\u5dde\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '037')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Guangzhou Rural Commercial Bank \u5e7f\u5dde\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '037', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Shandong Rural Credit Cooperative Association \u5c71\u4e1c\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e' AND EasyLinkBankCode = '038')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Shandong Rural Credit Cooperative Association \u5c71\u4e1c\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e', NULL, NULL, '038', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Qilu Bank \u9f50\u9c81\u94f6\u884c' AND EasyLinkBankCode = '039')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Qilu Bank \u9f50\u9c81\u94f6\u884c', NULL, NULL, '039', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Taizhou \u53f0\u5dde\u94f6\u884c' AND EasyLinkBankCode = '040')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Taizhou \u53f0\u5dde\u94f6\u884c', NULL, NULL, '040', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Jiangxi Bank \u6c5f\u897f\u94f6\u884c' AND EasyLinkBankCode = '041')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Jiangxi Bank \u6c5f\u897f\u94f6\u884c', NULL, NULL, '041', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Shenzhen Rural Commercial Bank \u6df1\u5733\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '042')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Shenzhen Rural Commercial Bank \u6df1\u5733\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '042', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Inner Mongolia \u5185\u8499\u53e4\u94f6\u884c' AND EasyLinkBankCode = '043')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Inner Mongolia \u5185\u8499\u53e4\u94f6\u884c', NULL, NULL, '043', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Guangdong Huaxing Bank \u5e7f\u4e1c\u534e\u5174\u94f6\u884c' AND EasyLinkBankCode = '044')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Guangdong Huaxing Bank \u5e7f\u4e1c\u534e\u5174\u94f6\u884c', NULL, NULL, '044', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Nanjing \u5357\u4eac\u94f6\u884c' AND EasyLinkBankCode = '045')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Nanjing \u5357\u4eac\u94f6\u884c', NULL, NULL, '045', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Shanghai Rural Commercial Bank \u4e0a\u6d77\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '046')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Shanghai Rural Commercial Bank \u4e0a\u6d77\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '046', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Deyang (Great Wall Western China Bank) \u5fb7\u9633\u94f6\u884c\uff08\u957f\u57ce\u534e\u897f\u94f6\u884c\uff09' AND EasyLinkBankCode = '047')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Deyang (Great Wall Western China Bank) \u5fb7\u9633\u94f6\u884c\uff08\u957f\u57ce\u534e\u897f\u94f6\u884c\uff09', NULL, NULL, '047', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Chang’an Bank \u957f\u5b89\u94f6\u884c' AND EasyLinkBankCode = '048')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Chang’an Bank \u957f\u5b89\u94f6\u884c', NULL, NULL, '048', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Urumqi \u4e4c\u9c81\u6728\u9f50\u94f6\u884c' AND EasyLinkBankCode = '049')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Urumqi \u4e4c\u9c81\u6728\u9f50\u94f6\u884c', NULL, NULL, '049', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Weifang \u6f4d\u574a\u94f6\u884c' AND EasyLinkBankCode = '050')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Weifang \u6f4d\u574a\u94f6\u884c', NULL, NULL, '050', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Anhui Rural Credit Cooperative Association \u5b89\u5fbd\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e' AND EasyLinkBankCode = '051')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Anhui Rural Credit Cooperative Association \u5b89\u5fbd\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e', NULL, NULL, '051', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Jilin \u5409\u6797\u94f6\u884c' AND EasyLinkBankCode = '052')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Jilin \u5409\u6797\u94f6\u884c', NULL, NULL, '052', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Guangzhou \u5e7f\u5dde\u94f6\u884c' AND EasyLinkBankCode = '053')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Guangzhou \u5e7f\u5dde\u94f6\u884c', NULL, NULL, '053', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Hengfeng Bank \u6052\u4e30\u94f6\u884c' AND EasyLinkBankCode = '054')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Hengfeng Bank \u6052\u4e30\u94f6\u884c', NULL, NULL, '054', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Xiamen Bank \u53a6\u95e8\u94f6\u884c' AND EasyLinkBankCode = '055')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Xiamen Bank \u53a6\u95e8\u94f6\u884c', NULL, NULL, '055', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Ordos Bank \u9102\u5c14\u591a\u65af\u94f6\u884c' AND EasyLinkBankCode = '056')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Ordos Bank \u9102\u5c14\u591a\u65af\u94f6\u884c', NULL, NULL, '056', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Hangzhou (Hangzhou Commercial Bank) \u676d\u5dde\u94f6\u884c\uff08\u676d\u5dde\u5546\u4e1a\u94f6\u884c\uff09' AND EasyLinkBankCode = '057')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Hangzhou (Hangzhou Commercial Bank) \u676d\u5dde\u94f6\u884c\uff08\u676d\u5dde\u5546\u4e1a\u94f6\u884c\uff09', NULL, NULL, '057', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Changshu Rural Commercial Bank \u957f\u6c99\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '058')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Changshu Rural Commercial Bank \u957f\u6c99\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '058', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Jining \u6d4e\u5b81\u94f6\u884c' AND EasyLinkBankCode = '059')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Jining \u6d4e\u5b81\u94f6\u884c', NULL, NULL, '059', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'China Zheshang Bank \u4e2d\u56fd\u6d59\u5546\u94f6\u884c' AND EasyLinkBankCode = '060')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'China Zheshang Bank \u4e2d\u56fd\u6d59\u5546\u94f6\u884c', NULL, NULL, '060', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Hankou Bank \u6c49\u53e3\u94f6\u884c' AND EasyLinkBankCode = '061')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Hankou Bank \u6c49\u53e3\u94f6\u884c', NULL, NULL, '061', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Zhangjiakou \u5f20\u5bb6\u53e3\u94f6\u884c' AND EasyLinkBankCode = '062')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Zhangjiakou \u5f20\u5bb6\u53e3\u94f6\u884c', NULL, NULL, '062', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Huishang Bank \u5fbd\u5546\u94f6\u884c' AND EasyLinkBankCode = '063')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Huishang Bank \u5fbd\u5546\u94f6\u884c', NULL, NULL, '063', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Dongguan Rural Commercial Bank \u4e1c\u839e\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '064')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Dongguan Rural Commercial Bank \u4e1c\u839e\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '064', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Hebei \u6cb3\u5317\u94f6\u884c' AND EasyLinkBankCode = '065')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Hebei \u6cb3\u5317\u94f6\u884c', NULL, NULL, '065', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Jilin Province Rural Credit Cooperative Association \u5409\u6797\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e' AND EasyLinkBankCode = '066')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Jilin Province Rural Credit Cooperative Association \u5409\u6797\u7701\u519c\u6751\u4fe1\u7528\u793e\u8054\u793e', NULL, NULL, '066', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Dongguan (Dongguan Commercial Bank) \u4e1c\u839e\u94f6\u884c\uff08\u4e1c\u839e\u5546\u4e1a\u94f6\u884c\uff09' AND EasyLinkBankCode = '067')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Dongguan (Dongguan Commercial Bank) \u4e1c\u839e\u94f6\u884c\uff08\u4e1c\u839e\u5546\u4e1a\u94f6\u884c\uff09', NULL, NULL, '067', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Zigong \u81ea\u8d21\u94f6\u884c' AND EasyLinkBankCode = '068')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Zigong \u81ea\u8d21\u94f6\u884c', NULL, NULL, '068', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Guiyang Commercial Bank (Bank of Guiyang) \u8d35\u9633\u5546\u4e1a\u94f6\u884c\uff08\u8d35\u9633\u94f6\u884c\uff09' AND EasyLinkBankCode = '069')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Guiyang Commercial Bank (Bank of Guiyang) \u8d35\u9633\u5546\u4e1a\u94f6\u884c\uff08\u8d35\u9633\u94f6\u884c\uff09', NULL, NULL, '069', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Kunlun \u6606\u4ed1\u94f6\u884c' AND EasyLinkBankCode = '070')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Kunlun \u6606\u4ed1\u94f6\u884c', NULL, NULL, '070', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Liuzhou \u67f3\u5dde\u94f6\u884c' AND EasyLinkBankCode = '071')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Liuzhou \u67f3\u5dde\u94f6\u884c', NULL, NULL, '071', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Wenzhou \u6e29\u5dde\u94f6\u884c' AND EasyLinkBankCode = '072')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Wenzhou \u6e29\u5dde\u94f6\u884c', NULL, NULL, '072', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Ningxia Huanghe Rural Commercial Bank \u5b81\u590f\u9ec4\u6cb3\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '073')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Ningxia Huanghe Rural Commercial Bank \u5b81\u590f\u9ec4\u6cb3\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '073', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Jiangxi Ganzhou Yinzuo Rural Bank \u6c5f\u897f\u8d63\u5dde\u94f6\u5ea7\u6751\u9547\u94f6\u884c' AND EasyLinkBankCode = '074')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Jiangxi Ganzhou Yinzuo Rural Bank \u6c5f\u897f\u8d63\u5dde\u94f6\u5ea7\u6751\u9547\u94f6\u884c', NULL, NULL, '074', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Jincheng bank \u664b\u57ce\u94f6\u884c' AND EasyLinkBankCode = '075')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Jincheng bank \u664b\u57ce\u94f6\u884c', NULL, NULL, '075', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Taian Bank \u6cf0\u5b89\u94f6\u884c' AND EasyLinkBankCode = '076')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Taian Bank \u6cf0\u5b89\u94f6\u884c', NULL, NULL, '076', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Longjiang Bank \u9f99\u6c5f\u94f6\u884c' AND EasyLinkBankCode = '077')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Longjiang Bank \u9f99\u6c5f\u94f6\u884c', NULL, NULL, '077', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Zhuhai China Resources Bank \u73e0\u6d77\u534e\u6da6\u94f6\u884c' AND EasyLinkBankCode = '078')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Zhuhai China Resources Bank \u73e0\u6d77\u534e\u6da6\u94f6\u884c', NULL, NULL, '078', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Qishang Bank \u9f50\u5546\u94f6\u884c' AND EasyLinkBankCode = '079')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Qishang Bank \u9f50\u5546\u94f6\u884c', NULL, NULL, '079', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Ganzhou \u8d63\u5dde\u94f6\u884c' AND EasyLinkBankCode = '080')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Ganzhou \u8d63\u5dde\u94f6\u884c', NULL, NULL, '080', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Dongying Bank \u4e1c\u8425\u94f6\u884c' AND EasyLinkBankCode = '081')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Dongying Bank \u4e1c\u8425\u94f6\u884c', NULL, NULL, '081', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Chongqing \u91cd\u5e86\u94f6\u884c' AND EasyLinkBankCode = '082')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Chongqing \u91cd\u5e86\u94f6\u884c', NULL, NULL, '082', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Weihai City Commercial Bank \u5a01\u6d77\u5e02\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '083')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Weihai City Commercial Bank \u5a01\u6d77\u5e02\u5546\u4e1a\u94f6\u884c', NULL, NULL, '083', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Jinshang Bank \u664b\u5546\u94f6\u884c' AND EasyLinkBankCode = '084')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Jinshang Bank \u664b\u5546\u94f6\u884c', NULL, NULL, '084', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Zhejiang Chouzhou Commercial Bank \u6d59\u6c5f\u7a20\u5dde\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '085')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Zhejiang Chouzhou Commercial Bank \u6d59\u6c5f\u7a20\u5dde\u5546\u4e1a\u94f6\u884c', NULL, NULL, '085', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Laishang Bank \u83b1\u5546\u94f6\u884c' AND EasyLinkBankCode = '086')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Laishang Bank \u83b1\u5546\u94f6\u884c', NULL, NULL, '086', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Suzhou \u82cf\u5dde\u94f6\u884c' AND EasyLinkBankCode = '087')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Suzhou \u82cf\u5dde\u94f6\u884c', NULL, NULL, '087', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Hainan Rural Credit Cooperative Association \u6d77\u5357\u7701\u519c\u6751\u4fe1\u7528\u8054\u793e' AND EasyLinkBankCode = '088')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Hainan Rural Credit Cooperative Association \u6d77\u5357\u7701\u519c\u6751\u4fe1\u7528\u8054\u793e', NULL, NULL, '088', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Dalian \u5927\u8fde\u94f6\u884c' AND EasyLinkBankCode = '089')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Dalian \u5927\u8fde\u94f6\u884c', NULL, NULL, '089', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Tianjin Rural Cooperative Bank \u5929\u6d25\u519c\u6751\u5408\u4f5c\u94f6\u884c' AND EasyLinkBankCode = '090')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Tianjin Rural Cooperative Bank \u5929\u6d25\u519c\u6751\u5408\u4f5c\u94f6\u884c', NULL, NULL, '090', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Haixia Bank of Fujian \u798f\u5efa\u6d77\u5ce1\u94f6\u884c' AND EasyLinkBankCode = '091')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Haixia Bank of Fujian \u798f\u5efa\u6d77\u5ce1\u94f6\u884c', NULL, NULL, '091', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Jinzhou \u9526\u5dde\u94f6\u884c' AND EasyLinkBankCode = '092')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Jinzhou \u9526\u5dde\u94f6\u884c', NULL, NULL, '092', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Dezhou Bank \u5fb7\u5dde\u94f6\u884c' AND EasyLinkBankCode = '093')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Dezhou Bank \u5fb7\u5dde\u94f6\u884c', NULL, NULL, '093', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Luoyang \u6d1b\u9633\u94f6\u884c' AND EasyLinkBankCode = '094')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Luoyang \u6d1b\u9633\u94f6\u884c', NULL, NULL, '094', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Rizhao \u65e5\u7167\u94f6\u884c' AND EasyLinkBankCode = '095')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Rizhao \u65e5\u7167\u94f6\u884c', NULL, NULL, '095', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Guangxi Beibu Gulf Bank \u5e7f\u897f\u5317\u90e8\u6e7e\u94f6\u884c' AND EasyLinkBankCode = '096')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Guangxi Beibu Gulf Bank \u5e7f\u897f\u5317\u90e8\u6e7e\u94f6\u884c', NULL, NULL, '096', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Xingtai \u90a2\u53f0\u94f6\u884c' AND EasyLinkBankCode = '097')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Xingtai \u90a2\u53f0\u94f6\u884c', NULL, NULL, '097', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Yingkou \u8425\u53e3\u94f6\u884c' AND EasyLinkBankCode = '098')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Yingkou \u8425\u53e3\u94f6\u884c', NULL, NULL, '098', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Rural Commercial Bank of Zhangjiagang \u5f20\u5bb6\u6e2f\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '099')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Rural Commercial Bank of Zhangjiagang \u5f20\u5bb6\u6e2f\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '099', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Jiaxing \u5609\u5174\u94f6\u884c' AND EasyLinkBankCode = '100')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Jiaxing \u5609\u5174\u94f6\u884c', NULL, NULL, '100', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Ningxia \u5b81\u590f\u94f6\u884c' AND EasyLinkBankCode = '101')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Ningxia \u5b81\u590f\u94f6\u884c', NULL, NULL, '101', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Linshang Bank \u4e34\u5546\u94f6\u884c' AND EasyLinkBankCode = '102')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Linshang Bank \u4e34\u5546\u94f6\u884c', NULL, NULL, '102', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Yinzhou Bank \u911e\u5dde\u94f6\u884c' AND EasyLinkBankCode = '103')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Yinzhou Bank \u911e\u5dde\u94f6\u884c', NULL, NULL, '103', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Cangzhou \u6ca7\u5dde\u94f6\u884c' AND EasyLinkBankCode = '104')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Cangzhou \u6ca7\u5dde\u94f6\u884c', NULL, NULL, '104', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Langfang \u5eca\u574a\u94f6\u884c' AND EasyLinkBankCode = '105')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Langfang \u5eca\u574a\u94f6\u884c', NULL, NULL, '105', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Wujiang Rural Commercial Bank \u5434\u6c5f\u5e02\u519c\u6751\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '106')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Wujiang Rural Commercial Bank \u5434\u6c5f\u5e02\u519c\u6751\u5546\u4e1a\u94f6\u884c', NULL, NULL, '106', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Chengde \u5e38\u5fb7\u94f6\u884c' AND EasyLinkBankCode = '107')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Chengde \u5e38\u5fb7\u94f6\u884c', NULL, NULL, '107', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Qinghai \u9752\u6d77\u94f6\u884c' AND EasyLinkBankCode = '108')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Qinghai \u9752\u6d77\u94f6\u884c', NULL, NULL, '108', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Shangrao \u4e0a\u9976\u94f6\u884c' AND EasyLinkBankCode = '109')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Shangrao \u4e0a\u9976\u94f6\u884c', NULL, NULL, '109', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Yantai Bank \u70df\u53f0\u94f6\u884c' AND EasyLinkBankCode = '110')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Yantai Bank \u70df\u53f0\u94f6\u884c', NULL, NULL, '110', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Shaoxing \u7ecd\u5174\u94f6\u884c' AND EasyLinkBankCode = '111')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Shaoxing \u7ecd\u5174\u94f6\u884c', NULL, NULL, '111', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Shinhan Bank (China) \u65b0\u97e9\u94f6\u884c\uff08\u4e2d\u56fd\uff09' AND EasyLinkBankCode = '112')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Shinhan Bank (China) \u65b0\u97e9\u94f6\u884c\uff08\u4e2d\u56fd\uff09', NULL, NULL, '112', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Huludao \u846b\u82a6\u5c9b\u94f6\u884c' AND EasyLinkBankCode = '113')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Huludao \u846b\u82a6\u5c9b\u94f6\u884c', NULL, NULL, '113', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Mianyang City Commercial Bank \u7ef5\u9633\u5e02\u5546\u4e1a\u94f6\u884c' AND EasyLinkBankCode = '114')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Mianyang City Commercial Bank \u7ef5\u9633\u5e02\u5546\u4e1a\u94f6\u884c', NULL, NULL, '114', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Shangqiu \u5546\u4e18\u94f6\u884c' AND EasyLinkBankCode = '115')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Shangqiu \u5546\u4e18\u94f6\u884c', NULL, NULL, '115', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Fuxin \u961c\u65b0\u94f6\u884c' AND EasyLinkBankCode = '116')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Fuxin \u961c\u65b0\u94f6\u884c', NULL, NULL, '116', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Shenzhen Futian Yinzuo Rural Bank \u6df1\u5733\u798f\u7530\u94f6\u5ea7\u6751\u9547\u94f6\u884c' AND EasyLinkBankCode = '117')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Shenzhen Futian Yinzuo Rural Bank \u6df1\u5733\u798f\u7530\u94f6\u5ea7\u6751\u9547\u94f6\u884c', NULL, NULL, '117', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);





IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Tianjin \u5929\u6d25\u94f6\u884c' AND EasyLinkBankCode = '118')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Tianjin \u5929\u6d25\u94f6\u884c', NULL, NULL, '118', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Luohe \u6f2f\u6cb3\u94f6\u884c' AND EasyLinkBankCode = '119')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Luohe \u6f2f\u6cb3\u94f6\u884c', NULL, NULL, '119', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Beijing Shunyi Yinzuo Rural Bank \u5317\u4eac\u987a\u4e49\u94f6\u5ea7\u6751\u9547\u94f6\u884c' AND EasyLinkBankCode = '120')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Beijing Shunyi Yinzuo Rural Bank \u5317\u4eac\u987a\u4e49\u94f6\u5ea7\u6751\u9547\u94f6\u884c', NULL, NULL, '120', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Bank of Anshan \u978d\u5c71\u94f6\u884c' AND EasyLinkBankCode = '121')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Bank of Anshan \u978d\u5c71\u94f6\u884c', NULL, NULL, '121', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Industrial Bank of Korea (China) \u97e9\u56fd\u5174\u4e1a\u94f6\u884c\uff08\u4e2d\u56fd\uff09' AND EasyLinkBankCode = '122')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Industrial Bank of Korea (China) \u97e9\u56fd\u5174\u4e1a\u94f6\u884c\uff08\u4e2d\u56fd\uff09', NULL, NULL, '122', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Woori Bank (China) \u53cb\u5229\u94f6\u884c\uff08\u4e2d\u56fd\uff09' AND EasyLinkBankCode = '123')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Woori Bank (China) \u53cb\u5229\u94f6\u884c\uff08\u4e2d\u56fd\uff09', NULL, NULL, '123', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Chongqing Yubei Yinzuo Rural Bank \u91cd\u5e86\u6e1d\u5317\u94f6\u5ea7\u6751\u9547\u94f6\u884c' AND EasyLinkBankCode = '124')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Chongqing Yubei Yinzuo Rural Bank \u91cd\u5e86\u6e1d\u5317\u94f6\u5ea7\u6751\u9547\u94f6\u884c', NULL, NULL, '124', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Hana Bank (China) \u97e9\u4e9a\u94f6\u884c\uff08\u4e2d\u56fd\uff09' AND EasyLinkBankCode = '125')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Hana Bank (China) \u97e9\u4e9a\u94f6\u884c\uff08\u4e2d\u56fd\uff09', NULL, NULL, '125', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'China' AND BankName = 'Zhejiang Sanmen Yinzuo Rural Bank \u6d59\u6c5f\u4e09\u95e8\u94f6\u5ea7\u6751\u9547\u94f6\u884c' AND EasyLinkBankCode = '126')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'China', 1, 'Zhejiang Sanmen Yinzuo Rural Bank \u6d59\u6c5f\u4e09\u95e8\u94f6\u5ea7\u6751\u9547\u94f6\u884c', NULL, NULL, '126', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Congo' AND BankName = 'ERT Congo B' AND EasyLinkBankCode = '1300')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Congo', 1, 'ERT Congo B', NULL, NULL, '1300', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Congo' AND BankName = 'Ecobank BI' AND EasyLinkBankCode = '403')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Congo', 1, 'Ecobank BI', NULL, NULL, '403', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



-- Ghana Bank Inserts
IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ERT Access GH' AND EasyLinkBankCode = '1291')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ERT Access GH', NULL, NULL, '1291', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ERT Fidelity GH' AND EasyLinkBankCode = '1302')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ERT Fidelity GH', NULL, NULL, '1302', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ERT GTBank GH' AND EasyLinkBankCode = '1308')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ERT GTBank GH', NULL, NULL, '1308', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ERT StandChart GH' AND EasyLinkBankCode = '1322')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ERT StandChart GH', NULL, NULL, '1322', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ERT Zennith GH' AND EasyLinkBankCode = '1328')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ERT Zennith GH', NULL, NULL, '1328', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'Ecobank Ghana PLC' AND EasyLinkBankCode = '1332')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'Ecobank Ghana PLC', NULL, NULL, '1332', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ACCESS BANK' AND EasyLinkBankCode = '530')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ACCESS BANK', NULL, NULL, '530', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);





IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ADOM SAVINGS AND LOANS' AND EasyLinkBankCode = '531')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ADOM SAVINGS AND LOANS', NULL, NULL, '531', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'AGRICULTURAL DEVELOPMENT BANK' AND EasyLinkBankCode = '532')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'AGRICULTURAL DEVELOPMENT BANK', NULL, NULL, '532', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'BANK OF AFRICA' AND EasyLinkBankCode = '534')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'BANK OF AFRICA', NULL, NULL, '534', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'BANK OF BARODA (GH) LTD' AND EasyLinkBankCode = '535')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'BANK OF BARODA (GH) LTD', NULL, NULL, '535', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'BANK OF GHANA' AND EasyLinkBankCode = '536')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'BANK OF GHANA', NULL, NULL, '536', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ABSA Ghana' AND EasyLinkBankCode = '537')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ABSA Ghana', NULL, NULL, '537', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'BSIC' AND EasyLinkBankCode = '538')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'BSIC', NULL, NULL, '538', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'CAL BANK' AND EasyLinkBankCode = '539')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'CAL BANK', NULL, NULL, '539', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ECOBANK' AND EasyLinkBankCode = '540')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ECOBANK', NULL, NULL, '540', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ENERGY BANK' AND EasyLinkBankCode = '541')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ENERGY BANK', NULL, NULL, '541', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'FBN BANK' AND EasyLinkBankCode = '542')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'FBN BANK', NULL, NULL, '542', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'FIDELITY BANK' AND EasyLinkBankCode = '543')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'FIDELITY BANK', NULL, NULL, '543', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'FIRST ALLIED SAVINGS AND LOANS' AND EasyLinkBankCode = '544')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'FIRST ALLIED SAVINGS AND LOANS', NULL, NULL, '544', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'FIRST ATLANTIC BANK' AND EasyLinkBankCode = '545')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'FIRST ATLANTIC BANK', NULL, NULL, '545', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'FIRST NATIONAL BANK' AND EasyLinkBankCode = '546')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'FIRST NATIONAL BANK', NULL, NULL, '546', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'GCB BANK' AND EasyLinkBankCode = '547')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'GCB BANK', NULL, NULL, '547', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'GN BANK' AND EasyLinkBankCode = '548')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'GN BANK', NULL, NULL, '548', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'HERITAGE BANK' AND EasyLinkBankCode = '549')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'HERITAGE BANK', NULL, NULL, '549', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'HFC BANK' AND EasyLinkBankCode = '550')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'HFC BANK', NULL, NULL, '550', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'NATIONAL INVESTMENT BANK' AND EasyLinkBankCode = '552')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'NATIONAL INVESTMENT BANK', NULL, NULL, '552', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'OPPORTUNITY INTERNATIONAL' AND EasyLinkBankCode = '553')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'OPPORTUNITY INTERNATIONAL', NULL, NULL, '553', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'PREMIUM BANK' AND EasyLinkBankCode = '554')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'PREMIUM BANK', NULL, NULL, '554', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'PRUDENTIAL BANK' AND EasyLinkBankCode = '555')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'PRUDENTIAL BANK', NULL, NULL, '555', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ROYAL BANK' AND EasyLinkBankCode = '556')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ROYAL BANK', NULL, NULL, '556', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'STANBIC BANK' AND EasyLinkBankCode = '557')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'STANBIC BANK', NULL, NULL, '557', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'STANDARD CHARTERED BANK' AND EasyLinkBankCode = '558')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'STANDARD CHARTERED BANK', NULL, NULL, '558', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'UNIBANK' AND EasyLinkBankCode = '559')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'UNIBANK', NULL, NULL, '559', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'UNITED BANK FOR AFRICA' AND EasyLinkBankCode = '560')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'UNITED BANK FOR AFRICA', NULL, NULL, '560', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'UNIVERSAL MERCHANT BANK' AND EasyLinkBankCode = '561')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'UNIVERSAL MERCHANT BANK', NULL, NULL, '561', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ZENITH BANK' AND EasyLinkBankCode = '563')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ZENITH BANK', NULL, NULL, '563', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'Guarantee Trust(GT) Bank' AND EasyLinkBankCode = '564')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'Guarantee Trust(GT) Bank', NULL, NULL, '564', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'Consolidated Bank Ghana Limited' AND EasyLinkBankCode = '566')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'Consolidated Bank Ghana Limited', NULL, NULL, '566', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'Republic Bank (Ghana) Limited' AND EasyLinkBankCode = '567')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'Republic Bank (Ghana) Limited', NULL, NULL, '567', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'Societe General (Ghana) Limited' AND EasyLinkBankCode = '568')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'Societe General (Ghana) Limited', NULL, NULL, '568', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'GHL Bank Limited' AND EasyLinkBankCode = '569')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'GHL Bank Limited', NULL, NULL, '569', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Ghana' AND BankName = 'ARB Apex Bank Limited' AND EasyLinkBankCode = '570')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Ghana', 1, 'ARB Apex Bank Limited', NULL, NULL, '570', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




-- Insert queries for Hong Kong banks from Easylink provider

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'STANDARD CHARTERED BANK (HONG KONG) LIMITED' AND EasyLinkBankCode = '003')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'STANDARD CHARTERED BANK (HONG KONG) LIMITED', NULL, NULL, '003', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Hongkong and Shanghai Banking Corporation Limited' AND EasyLinkBankCode = '004')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Hongkong and Shanghai Banking Corporation Limited', NULL, NULL, '004', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Credit Agricole Corporate and Investment Bank' AND EasyLinkBankCode = '005')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Credit Agricole Corporate and Investment Bank', NULL, NULL, '005', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Citibank N.A. Hong Kong' AND EasyLinkBankCode = '006')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Citibank N.A. Hong Kong', NULL, NULL, '006', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'JPMorgan Chase Bank, N.A.' AND EasyLinkBankCode = '007')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'JPMorgan Chase Bank, N.A.', NULL, NULL, '007', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'NatWest Markets Plc Hong Kong Branch' AND EasyLinkBankCode = '008')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'NatWest Markets Plc Hong Kong Branch', NULL, NULL, '008', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Construction Bank (Asia) Corporation Limited中國建設銀行(亞洲)股份有限公司' AND EasyLinkBankCode = '009')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Construction Bank (Asia) Corporation Limited中國建設銀行(亞洲)股份有限公司', NULL, NULL, '009', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank of China (Hong Kong) Limited' AND EasyLinkBankCode = '012')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank of China (Hong Kong) Limited', NULL, NULL, '012', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Bank of East Asia, Limited' AND EasyLinkBankCode = '015')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Bank of East Asia, Limited', NULL, NULL, '015', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'DBS Bank (Hong Kong) Ltd.' AND EasyLinkBankCode = '016')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'DBS Bank (Hong Kong) Ltd.', NULL, NULL, '016', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CHINA CITIC BANK INTERNATIONAL LIMITED' AND EasyLinkBankCode = '018')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CHINA CITIC BANK INTERNATIONAL LIMITED', NULL, NULL, '018', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CMB Wing Lung Bank Limited' AND EasyLinkBankCode = '020')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CMB Wing Lung Bank Limited', NULL, NULL, '020', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'OVERSEA - CHINESE BANKING CORPORATION LIMITED' AND EasyLinkBankCode = '022')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'OVERSEA - CHINESE BANKING CORPORATION LIMITED', NULL, NULL, '022', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Hang Seng Bank Ltd.' AND EasyLinkBankCode = '024')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Hang Seng Bank Ltd.', NULL, NULL, '024', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Shanghai Commercial Bank Limited' AND EasyLinkBankCode = '025')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Shanghai Commercial Bank Limited', NULL, NULL, '025', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank of Communications Co., Ltd. Hong Kong Branch' AND EasyLinkBankCode = '027')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank of Communications Co., Ltd. Hong Kong Branch', NULL, NULL, '027', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Public Bank (Hong Kong) Limited' AND EasyLinkBankCode = '028')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Public Bank (Hong Kong) Limited', NULL, NULL, '028', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'OCBC Wing Hang Bank Limited' AND EasyLinkBankCode = '035')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'OCBC Wing Hang Bank Limited', NULL, NULL, '035', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Tai Yau Bank Limited' AND EasyLinkBankCode = '038')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Tai Yau Bank Limited', NULL, NULL, '038', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Chiyu Banking Corporation Limited' AND EasyLinkBankCode = '039')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Chiyu Banking Corporation Limited', NULL, NULL, '039', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Dah Sing Bank, Limited' AND EasyLinkBankCode = '040')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Dah Sing Bank, Limited', NULL, NULL, '040', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Chong Hing Bank Limited' AND EasyLinkBankCode = '041')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Chong Hing Bank Limited', NULL, NULL, '041', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Nanyang Commercial Bank, Limited' AND EasyLinkBankCode = '043')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Nanyang Commercial Bank, Limited', NULL, NULL, '043', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'UCO BANK HONG KONG' AND EasyLinkBankCode = '045')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'UCO BANK HONG KONG', NULL, NULL, '045', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'KEB HANA BANK' AND EasyLinkBankCode = '046')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'KEB HANA BANK', NULL, NULL, '046', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'MUFG Bank, Ltd.' AND EasyLinkBankCode = '047')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'MUFG Bank, Ltd.', NULL, NULL, '047', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANGKOK BANK PUBLIC COMPANY LIMITED' AND EasyLinkBankCode = '049')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANGKOK BANK PUBLIC COMPANY LIMITED', NULL, NULL, '049', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'INDIAN OVERSEAS BANK' AND EasyLinkBankCode = '050')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'INDIAN OVERSEAS BANK', NULL, NULL, '050', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Deutsche Bank AG Hong Kong Branch' AND EasyLinkBankCode = '054')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Deutsche Bank AG Hong Kong Branch', NULL, NULL, '054', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank of America N.A.' AND EasyLinkBankCode = '055')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank of America N.A.', NULL, NULL, '055', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BNP PARIBAS HONG KONG BRANCH' AND EasyLinkBankCode = '056')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BNP PARIBAS HONG KONG BRANCH', NULL, NULL, '056', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANK OF INDIA' AND EasyLinkBankCode = '058')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANK OF INDIA', NULL, NULL, '058', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'National Bank of Pakistan' AND EasyLinkBankCode = '060')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'National Bank of Pakistan', NULL, NULL, '060', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'TAI SANG BANK LTD.' AND EasyLinkBankCode = '061')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'TAI SANG BANK LTD.', NULL, NULL, '061', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Malayan Banking Berhad Hong Kong Branch' AND EasyLinkBankCode = '063')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Malayan Banking Berhad Hong Kong Branch', NULL, NULL, '063', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Sumitomo Mitsui Banking Corporation' AND EasyLinkBankCode = '065')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Sumitomo Mitsui Banking Corporation', NULL, NULL, '065', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'PT. BANK NEGARA INDONESIA (PERSERO) TBK.' AND EasyLinkBankCode = '066')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'PT. BANK NEGARA INDONESIA (PERSERO) TBK.', NULL, NULL, '066', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BDO UNIBANK, INC.' AND EasyLinkBankCode = '067')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BDO UNIBANK, INC.', NULL, NULL, '067', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'United Overseas Bank Limited' AND EasyLinkBankCode = '071')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'United Overseas Bank Limited', NULL, NULL, '071', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA (ASIA) LIMITED' AND EasyLinkBankCode = '072')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA (ASIA) LIMITED', NULL, NULL, '072', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Barclays Bank PLC' AND EasyLinkBankCode = '074')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Barclays Bank PLC', NULL, NULL, '074', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Bank of Nova Scotia' AND EasyLinkBankCode = '076')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Bank of Nova Scotia', NULL, NULL, '076', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Royal Bank of Canada, Hong Kong Branch' AND EasyLinkBankCode = '080')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Royal Bank of Canada, Hong Kong Branch', NULL, NULL, '080', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'SOCIETE GENERALE HONGKONG BRANCH' AND EasyLinkBankCode = '081')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'SOCIETE GENERALE HONGKONG BRANCH', NULL, NULL, '081', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'STATE BANK OF INDIA' AND EasyLinkBankCode = '082')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'STATE BANK OF INDIA', NULL, NULL, '082', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Toronto Dominion Bank' AND EasyLinkBankCode = '085')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Toronto Dominion Bank', NULL, NULL, '085', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANK OF MONTREAL' AND EasyLinkBankCode = '086')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANK OF MONTREAL', NULL, NULL, '086', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CANADIAN IMPERIAL BANK OF COMMERCE' AND EasyLinkBankCode = '092')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CANADIAN IMPERIAL BANK OF COMMERCE', NULL, NULL, '092', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'UBS AG Hong Kong' AND EasyLinkBankCode = '103')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'UBS AG Hong Kong', NULL, NULL, '103', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Mizuho Bank, Ltd.' AND EasyLinkBankCode = '109')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Mizuho Bank, Ltd.', NULL, NULL, '109', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'DZ BANK AG DEUTSCHE ZENTRAL- GENOSSENSCHAFTSBANK, FRANKFURT AM MAIN, HONG KONG BRANCH' AND EasyLinkBankCode = '113')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'DZ BANK AG DEUTSCHE ZENTRAL- GENOSSENSCHAFTSBANK, FRANKFURT AM MAIN, HONG KONG BRANCH', NULL, NULL, '113', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Woori Bank Hong Kong Branch' AND EasyLinkBankCode = '118')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Woori Bank Hong Kong Branch', NULL, NULL, '118', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'PHILIPPINE NATIONAL BANK' AND EasyLinkBankCode = '119')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'PHILIPPINE NATIONAL BANK', NULL, NULL, '119', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Fubon Bank (Hong Kong) Limited' AND EasyLinkBankCode = '128')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Fubon Bank (Hong Kong) Limited', NULL, NULL, '128', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'MITSUBISHI UFJ TRUST AND BANKING CORPORATION' AND EasyLinkBankCode = '138')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'MITSUBISHI UFJ TRUST AND BANKING CORPORATION', NULL, NULL, '138', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Bank of New York Mellon, Hong Kong Branch' AND EasyLinkBankCode = '139')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Bank of New York Mellon, Hong Kong Branch', NULL, NULL, '139', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'ING Bank N.V., Hong Kong' AND EasyLinkBankCode = '145')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'ING Bank N.V., Hong Kong', NULL, NULL, '145', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Banco Bilbao Vizcaya Argentaria S.A., Hong Kong Branch' AND EasyLinkBankCode = '147')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Banco Bilbao Vizcaya Argentaria S.A., Hong Kong Branch', NULL, NULL, '147', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'National Australia Bank Limited' AND EasyLinkBankCode = '150')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'National Australia Bank Limited', NULL, NULL, '150', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Westpac Banking Corporation' AND EasyLinkBankCode = '151')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Westpac Banking Corporation', NULL, NULL, '151', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Australia and New Zealand Banking Corporation Limited' AND EasyLinkBankCode = '152')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Australia and New Zealand Banking Corporation Limited', NULL, NULL, '152', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Commonwealth Bank of Australia' AND EasyLinkBankCode = '153')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Commonwealth Bank of Australia', NULL, NULL, '153', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Intesa Sanpaolo S.p.A., Hong Kong' AND EasyLinkBankCode = '161')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Intesa Sanpaolo S.p.A., Hong Kong', NULL, NULL, '161', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'UNICREDIT BANK AG HONG KONG BRANCH' AND EasyLinkBankCode = '164')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'UNICREDIT BANK AG HONG KONG BRANCH', NULL, NULL, '164', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Chiba Bank Ltd' AND EasyLinkBankCode = '170')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Chiba Bank Ltd', NULL, NULL, '170', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'KBC Bank N.V. Hong Kong Branch' AND EasyLinkBankCode = '178')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'KBC Bank N.V. Hong Kong Branch', NULL, NULL, '178', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Wells Fargo Bank, N.A. Hong Kong Branch' AND EasyLinkBankCode = '180')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Wells Fargo Bank, N.A. Hong Kong Branch', NULL, NULL, '180', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




-- INSERT queries for Hong Kong Bank Providers
-- Generated from JSON data with EasyLink provider codes

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'COOPERATIEVE RABOBANK U.A.' AND EasyLinkBankCode = '183')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'COOPERATIEVE RABOBANK U.A.', NULL, NULL, '183', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'DBS Bank Ltd, HK Branch' AND EasyLinkBankCode = '185')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'DBS Bank Ltd, HK Branch', NULL, NULL, '185', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Shizuoka Bank, Ltd.' AND EasyLinkBankCode = '186')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Shizuoka Bank, Ltd.', NULL, NULL, '186', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Hachijuni Bank Ltd' AND EasyLinkBankCode = '188')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Hachijuni Bank Ltd', NULL, NULL, '188', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'HUA NAN COMMERCIAL BANK LTD. (HK BRANCH)' AND EasyLinkBankCode = '198')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'HUA NAN COMMERCIAL BANK LTD. (HK BRANCH)', NULL, NULL, '198', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'THE SHIGA BANK, LTD.' AND EasyLinkBankCode = '199')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'THE SHIGA BANK, LTD.', NULL, NULL, '199', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANK OF TAIWAN' AND EasyLinkBankCode = '201')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANK OF TAIWAN', NULL, NULL, '201', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'THE CHUGOKU BANK, LTD.' AND EasyLinkBankCode = '202')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'THE CHUGOKU BANK, LTD.', NULL, NULL, '202', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'FIRST COMMERCIAL BANK LTD HONG KONG BRANCH' AND EasyLinkBankCode = '203')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'FIRST COMMERCIAL BANK LTD HONG KONG BRANCH', NULL, NULL, '203', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CHANG HWA COMMERCIAL BANK LIMITED' AND EasyLinkBankCode = '206')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CHANG HWA COMMERCIAL BANK LIMITED', NULL, NULL, '206', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'NATIXIS HONG KONG BRANCH' AND EasyLinkBankCode = '210')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'NATIXIS HONG KONG BRANCH', NULL, NULL, '210', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA LIMITED' AND EasyLinkBankCode = '214')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA LIMITED', NULL, NULL, '214', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'State Street Bank & Trust Company, Hong Kong' AND EasyLinkBankCode = '220')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'State Street Bank & Trust Company, Hong Kong', NULL, NULL, '220', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Construction Bank Corporation, Hong Kong Branch' AND EasyLinkBankCode = '221')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Construction Bank Corporation, Hong Kong Branch', NULL, NULL, '221', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Agricultural Bank of China Limited, Hong Kong Branch' AND EasyLinkBankCode = '222')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Agricultural Bank of China Limited, Hong Kong Branch', NULL, NULL, '222', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Erste Group Bank AG' AND EasyLinkBankCode = '227')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Erste Group Bank AG', NULL, NULL, '227', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CTBC BANK CO., LTD' AND EasyLinkBankCode = '229')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CTBC BANK CO., LTD', NULL, NULL, '229', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Taiwan Business Bank, Ltd.' AND EasyLinkBankCode = '230')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Taiwan Business Bank, Ltd.', NULL, NULL, '230', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Credit Suisse AG Hong Kong Branch' AND EasyLinkBankCode = '233')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Credit Suisse AG Hong Kong Branch', NULL, NULL, '233', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Cathay United Bank Company, Limited, Hong Kong Branch' AND EasyLinkBankCode = '236')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Cathay United Bank Company, Limited, Hong Kong Branch', NULL, NULL, '236', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'EFG Bank AG Hong Kong Branch' AND EasyLinkBankCode = '237')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'EFG Bank AG Hong Kong Branch', NULL, NULL, '237', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Merchants Bank Co. Ltd. Hong Kong Branch' AND EasyLinkBankCode = '238')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Merchants Bank Co. Ltd. Hong Kong Branch', NULL, NULL, '238', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Taipei Fubon Commercial Bank' AND EasyLinkBankCode = '239')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Taipei Fubon Commercial Bank', NULL, NULL, '239', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank SinoPac (Hong Kong Branch)' AND EasyLinkBankCode = '241')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank SinoPac (Hong Kong Branch)', NULL, NULL, '241', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Mega International Commercial Bank Co Ltd' AND EasyLinkBankCode = '242')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Mega International Commercial Bank Co Ltd', NULL, NULL, '242', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'E.Sun Commercial Bank, Ltd.' AND EasyLinkBankCode = '243')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'E.Sun Commercial Bank, Ltd.', NULL, NULL, '243', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Taishin International Bank Co Ltd' AND EasyLinkBankCode = '245')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Taishin International Bank Co Ltd', NULL, NULL, '245', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Hong Leong Bank Berhad Hong Kong Branch' AND EasyLinkBankCode = '248')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Hong Leong Bank Berhad Hong Kong Branch', NULL, NULL, '248', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Citibank (Hong Kong) Limited' AND EasyLinkBankCode = '250')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Citibank (Hong Kong) Limited', NULL, NULL, '250', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'ICICI BANK LIMITED' AND EasyLinkBankCode = '251')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'ICICI BANK LIMITED', NULL, NULL, '251', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Melli Bank Plc' AND EasyLinkBankCode = '254')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Melli Bank Plc', NULL, NULL, '254', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'EAST WEST BANK' AND EasyLinkBankCode = '258')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'EAST WEST BANK', NULL, NULL, '258', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Far Eastern International Bank Co Ltd.' AND EasyLinkBankCode = '260')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Far Eastern International Bank Co Ltd.', NULL, NULL, '260', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CATHAY BANK' AND EasyLinkBankCode = '263')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CATHAY BANK', NULL, NULL, '263', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'LAND BANK OF TAIWAN CO.,LTD.' AND EasyLinkBankCode = '264')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'LAND BANK OF TAIWAN CO.,LTD.', NULL, NULL, '264', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Taiwan Cooperative Bank' AND EasyLinkBankCode = '265')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Taiwan Cooperative Bank', NULL, NULL, '265', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANCO SANTANDER S.A.' AND EasyLinkBankCode = '267')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANCO SANTANDER S.A.', NULL, NULL, '267', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'UNION BANK OF INDIA' AND EasyLinkBankCode = '268')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'UNION BANK OF INDIA', NULL, NULL, '268', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'The Shanghai Commercial & Savings Bank Ltd.Hong Kong Branch.' AND EasyLinkBankCode = '269')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'The Shanghai Commercial & Savings Bank Ltd.Hong Kong Branch.', NULL, NULL, '269', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'INDUSTRIAL BANK OF KOREA' AND EasyLinkBankCode = '271')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'INDUSTRIAL BANK OF KOREA', NULL, NULL, '271', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank of Singapore Limited' AND EasyLinkBankCode = '272')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank of Singapore Limited', NULL, NULL, '272', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Shinhan Bank Hong Kong Branch' AND EasyLinkBankCode = '273')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Shinhan Bank Hong Kong Branch', NULL, NULL, '273', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'O-Bank Co., Ltd' AND EasyLinkBankCode = '274')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'O-Bank Co., Ltd', NULL, NULL, '274', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Development Bank Hong Kong Branch' AND EasyLinkBankCode = '276')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Development Bank Hong Kong Branch', NULL, NULL, '276', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'First Abu Dhabi Bank PJSC' AND EasyLinkBankCode = '277')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'First Abu Dhabi Bank PJSC', NULL, NULL, '277', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANK J. SAFRA SARASIN LTD, HONG KONG BRANCH' AND EasyLinkBankCode = '278')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANK J. SAFRA SARASIN LTD, HONG KONG BRANCH', NULL, NULL, '278', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- Additional INSERT queries for Hong Kong Bank Providers
-- Generated from JSON data with EasyLink provider codes (307-955)

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'ABN AMRO BANK N.V.' AND EasyLinkBankCode = '307')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'ABN AMRO BANK N.V.', NULL, NULL, '307', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'HDFC BANK LIMITED' AND EasyLinkBankCode = '308')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'HDFC BANK LIMITED', NULL, NULL, '308', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Union Bancaire Privee, UBP SA' AND EasyLinkBankCode = '309')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Union Bancaire Privee, UBP SA', NULL, NULL, '309', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Skandinaviska Enskilda Banken AB' AND EasyLinkBankCode = '316')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Skandinaviska Enskilda Banken AB', NULL, NULL, '316', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'BANK JULIUS BAER AND CO LTD HONG KONG' AND EasyLinkBankCode = '320')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'BANK JULIUS BAER AND CO LTD HONG KONG', NULL, NULL, '320', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Credit Industriel et Commercial, Hong Kong Branch' AND EasyLinkBankCode = '324')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Credit Industriel et Commercial, Hong Kong Branch', NULL, NULL, '324', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Taiwan Shin Kong Commercial Bank Co., LTD.' AND EasyLinkBankCode = '337')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Taiwan Shin Kong Commercial Bank Co., LTD.', NULL, NULL, '337', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CA Indosuez (Switzerland) SA' AND EasyLinkBankCode = '339')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CA Indosuez (Switzerland) SA', NULL, NULL, '339', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'LGT Bank AG., HK Branch' AND EasyLinkBankCode = '342')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'LGT Bank AG., HK Branch', NULL, NULL, '342', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Shanghai Pudong Development Bank Co., Ltd.' AND EasyLinkBankCode = '345')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Shanghai Pudong Development Bank Co., Ltd.', NULL, NULL, '345', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Minsheng Banking Corp., Ltd.' AND EasyLinkBankCode = '353')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Minsheng Banking Corp., Ltd.', NULL, NULL, '353', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Guangfa Bank Co., Ltd' AND EasyLinkBankCode = '359')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Guangfa Bank Co., Ltd', NULL, NULL, '359', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CHINA BOHAI BANK CO., LTD.' AND EasyLinkBankCode = '361')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CHINA BOHAI BANK CO., LTD.', NULL, NULL, '361', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Banque Pictet & Cie SA' AND EasyLinkBankCode = '364')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Banque Pictet & Cie SA', NULL, NULL, '364', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank of Dongguan Co., Ltd.' AND EasyLinkBankCode = '365')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank of Dongguan Co., Ltd.', NULL, NULL, '365', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'China Everbright Bank' AND EasyLinkBankCode = '368')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'China Everbright Bank', NULL, NULL, '368', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Sumitomo Mitsui Trust Bank, Limited, Hong Kong Branch' AND EasyLinkBankCode = '371')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Sumitomo Mitsui Trust Bank, Limited, Hong Kong Branch', NULL, NULL, '371', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CIMB BANK BERHAD' AND EasyLinkBankCode = '374')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CIMB BANK BERHAD', NULL, NULL, '374', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'NongHyup Bank' AND EasyLinkBankCode = '376')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'NongHyup Bank', NULL, NULL, '376', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Industrial Bank Co., Ltd., Hong Kong Branch' AND EasyLinkBankCode = '377')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Industrial Bank Co., Ltd., Hong Kong Branch', NULL, NULL, '377', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'YUANTA COMMERCIAL BANK CO.,LTD' AND EasyLinkBankCode = '378')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'YUANTA COMMERCIAL BANK CO.,LTD', NULL, NULL, '378', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Mashreq Bank Public Shareholding Company' AND EasyLinkBankCode = '379')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Mashreq Bank Public Shareholding Company', NULL, NULL, '379', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Kookmin Bank' AND EasyLinkBankCode = '381')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Kookmin Bank', NULL, NULL, '381', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Bank of Communications (Hong Kong) Ltd' AND EasyLinkBankCode = '382')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Bank of Communications (Hong Kong) Ltd', NULL, NULL, '382', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'CHINA ZHESHANG BANK CO., LTD.' AND EasyLinkBankCode = '383')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'CHINA ZHESHANG BANK CO., LTD.', NULL, NULL, '383', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Morgan Stanley Bank Asia Limited' AND EasyLinkBankCode = '384')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Morgan Stanley Bank Asia Limited', NULL, NULL, '384', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Ping An Bank Co., Ltd.' AND EasyLinkBankCode = '385')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Ping An Bank Co., Ltd.', NULL, NULL, '385', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Hua Xia Bank Co., Limited' AND EasyLinkBankCode = '386')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Hua Xia Bank Co., Limited', NULL, NULL, '386', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'ZA Bank Limited' AND EasyLinkBankCode = '387')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'ZA Bank Limited', NULL, NULL, '387', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Livi Bank Limited' AND EasyLinkBankCode = '388')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Livi Bank Limited', NULL, NULL, '388', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Mox Bank Limited' AND EasyLinkBankCode = '389')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Mox Bank Limited', NULL, NULL, '389', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Welab Bank Limited' AND EasyLinkBankCode = '390')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Welab Bank Limited', NULL, NULL, '390', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Fusion Bank Limited' AND EasyLinkBankCode = '391')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Fusion Bank Limited', NULL, NULL, '391', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Ping An OneConnect Bank (Hong Kong) Limited' AND EasyLinkBankCode = '392')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Ping An OneConnect Bank (Hong Kong) Limited', NULL, NULL, '392', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Ant Bank (Hong Kong) Limited' AND EasyLinkBankCode = '393')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Ant Bank (Hong Kong) Limited', NULL, NULL, '393', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Qatar National Bank (Q.P.S.C.)' AND EasyLinkBankCode = '394')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Qatar National Bank (Q.P.S.C.)', NULL, NULL, '394', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Airstar Bank Limited' AND EasyLinkBankCode = '395')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Airstar Bank Limited', NULL, NULL, '395', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

-- Payment Services and FinTech Providers (930-955)

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'EPAYLINKS TECHNOLOGY CO., LIMITED' AND EasyLinkBankCode = '930')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'EPAYLINKS TECHNOLOGY CO., LIMITED', NULL, NULL, '930', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'WeChat Pay Hong Kong Limited' AND EasyLinkBankCode = '931')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'WeChat Pay Hong Kong Limited', NULL, NULL, '931', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = '33 Financial Services Limited' AND EasyLinkBankCode = '933')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, '33 Financial Services Limited', NULL, NULL, '933', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'UniCard Solution Limited' AND EasyLinkBankCode = '934')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'UniCard Solution Limited', NULL, NULL, '934', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'HKT Payment Limited' AND EasyLinkBankCode = '935')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'HKT Payment Limited', NULL, NULL, '935', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'TNG (Asia) Limited' AND EasyLinkBankCode = '947')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'TNG (Asia) Limited', NULL, NULL, '947', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Alipay Financial Services (HK) Limited' AND EasyLinkBankCode = '948')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Alipay Financial Services (HK) Limited', NULL, NULL, '948', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Octopus Cards Limited' AND EasyLinkBankCode = '949')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Octopus Cards Limited', NULL, NULL, '949', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Autotoll Limited' AND EasyLinkBankCode = '952')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Autotoll Limited', NULL, NULL, '952', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'PayMe' AND EasyLinkBankCode = '954')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'PayMe', NULL, NULL, '954', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Hong Kong China' AND BankName = 'Yintran Group Holdings Limited' AND EasyLinkBankCode = '955')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Hong Kong China', 1, 'Yintran Group Holdings Limited', NULL, NULL, '955', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ABHYUDAYA COOPERATIVE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'ABHY'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ABHYUDAYA COOPERATIVE BANK LIMITED';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'THE ADARSH COOPERATIVE URBAN BANK LIMITED' AND EasyLinkBankCode = 'ADBK')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'THE ADARSH COOPERATIVE URBAN BANK LIMITED', NULL, NULL, 'ADBK', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE AKOLA DISTRICT CENTRAL COOPERATIVE BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'ADCC'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE AKOLA DISTRICT CENTRAL COOPERATIVE BANK';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'THE AHMEDNAGAR DISTRICT CENTRAL CO-OPERATIVE BANK LTD' AND EasyLinkBankCode = 'AHDC')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'THE AHMEDNAGAR DISTRICT CENTRAL CO-OPERATIVE BANK LTD', NULL, NULL, 'AHDC', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AIRTEL PAYMENTS BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AIRP'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AIRTEL PAYMENTS BANK LIMITED';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'The Ajara Urban Co op Bank Ltd Ajara' AND EasyLinkBankCode = 'AJAR')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'The Ajara Urban Co op Bank Ltd Ajara', NULL, NULL, 'AJAR', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AMBARNATH JAIHIND COOP BANK LTD AMBARNATH'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AJHC'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AMBARNATH JAIHIND COOP BANK LTD AMBARNATH';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AKOLA JANATA COMMERCIAL COOPERATIVE BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AKJB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AKOLA JANATA COMMERCIAL COOPERATIVE BANK';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AHMEDABAD MERCANTILE COOPERATIVE BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AMCB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AHMEDABAD MERCANTILE COOPERATIVE BANK';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AHMEDNAGAR MERCHANTS CO-OP BANK LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AMDN'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AHMEDNAGAR MERCHANTS CO-OP BANK LTD';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AUSTRALIA AND NEW ZEALAND BANKING GROUP LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'ANZB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AUSTRALIA AND NEW ZEALAND BANKING GROUP LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE ANDHRA PRADESH STATE COOPERATIVE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'APBL'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE ANDHRA PRADESH STATE COOPERATIVE BANK LIMITED';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ANDHRA PRAGATHI GRAMEENA BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'APGB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ANDHRA PRAGATHI GRAMEENA BANK';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ANDHRA PRADESH GRAMEENA VIKAS BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'APGV'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ANDHRA PRADESH GRAMEENA VIKAS BANK';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE A.P. MAHESH COOPERATIVE URBAN BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'APMC'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE A.P. MAHESH COOPERATIVE URBAN BANK LIMITED';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'ARVIND SAHAKARI BANK LTD' AND EasyLinkBankCode = 'ARBL')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'ARVIND SAHAKARI BANK LTD', NULL, NULL, 'ARBL', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'APNA SAHAKARI BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'ASBL'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'APNA SAHAKARI BANK LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AU SMALL FINANCE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AUBL'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'AU SMALL FINANCE BANK LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ALMORA URBAN COOPERATIVE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'AUCB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'ALMORA URBAN COOPERATIVE BANK LIMITED';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BASSEIN CATHOLIC COOPERATIVE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BACB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BASSEIN CATHOLIC COOPERATIVE BANK LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE BARAMATI SAHAKARI BANK LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BARA'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'THE BARAMATI SAHAKARI BANK LTD';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF BARODA'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BARB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF BARODA';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BARCLAYS BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BARC'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BARCLAYS BANK';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF BAHARAIN AND KUWAIT BSC'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BBKM'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF BAHARAIN AND KUWAIT BSC';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BHARAT COOPERATIVE BANK MUMBAI LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BCBM'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BHARAT COOPERATIVE BANK MUMBAI LIMITED';
END




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF CEYLON'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BCEY'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF CEYLON';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'BANK OF CHINA LIMITED INDIA BRANCH' AND EasyLinkBankCode = 'BCHN')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'BANK OF CHINA LIMITED INDIA BRANCH', NULL, NULL, 'BCHN', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANDHAN BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BDBL'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANDHAN BANK LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF INDIA'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BKID'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF INDIA';
END




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BOMBAY MERCANTILE COOPERATIVE BANK LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BMCB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BOMBAY MERCANTILE COOPERATIVE BANK LTD';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'B N P PARIBAS'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BNPA'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'B N P PARIBAS';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'emilytaylor@yopmail.com'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BNSB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'emilytaylor@yopmail.com';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF AMERICA'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BOFA'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'BANK OF AMERICA';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'MUFG BANK, LTD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'BOTM'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'MUFG BANK, LTD';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'THE BURDWAN CENTRAL CO OPERATIVE BANK LTD' AND EasyLinkBankCode = 'BUCB')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'THE BURDWAN CENTRAL CO OPERATIVE BANK LTD', NULL, NULL, 'BUCB', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CENTRAL BANK OF INDIA'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'CBIN'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CENTRAL BANK OF INDIA';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CITIZEN CREDIT COOPERATIVE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'CCBL'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CITIZEN CREDIT COOPERATIVE BANK LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'JP MORGAN BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'CHAS'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'JP MORGAN BANK';
END




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CITI BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'CITI'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CITI BANK';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'CITY UNION BANK LIMITED' AND EasyLinkBankCode = 'CIUB')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'CITY UNION BANK LIMITED', NULL, NULL, 'CIUB', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CAPITAL SMALL FINANCE BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'CLBL'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CAPITAL SMALL FINANCE BANK LIMITED';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CANARA BANK'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = 'CNRB'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'India'
        AND BankName = 'CANARA BANK';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'India' AND BankName = 'ABC Bank' AND EasyLinkBankCode = 'COAS')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'India', 1, 'COASTAL LOCAL AREA BANK LTD', NULL, NULL, 'COAS', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




-- Insert queries for Kenya banks from Easylink provider

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'ABC Bank' AND EasyLinkBankCode = '1240')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'ABC Bank', NULL, NULL, '1240', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Access Bank' AND EasyLinkBankCode = '1241')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Access Bank', NULL, NULL, '1241', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Bank of Baroda' AND EasyLinkBankCode = '1242')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Bank of Baroda', NULL, NULL, '1242', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Bank of India' AND EasyLinkBankCode = '1243')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Bank of India', NULL, NULL, '1243', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Caritas Microfinance Bank' AND EasyLinkBankCode = '1244')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Caritas Microfinance Bank', NULL, NULL, '1244', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Choice Microfinance Bank' AND EasyLinkBankCode = '1245')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Choice Microfinance Bank', NULL, NULL, '1245', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'CIB Bank Kenya' AND EasyLinkBankCode = '1246')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'CIB Bank Kenya', NULL, NULL, '1246', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Citi Bank' AND EasyLinkBankCode = '1247')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Citi Bank', NULL, NULL, '1247', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'DIB Bank' AND EasyLinkBankCode = '1248')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'DIB Bank', NULL, NULL, '1248', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'DTB' AND EasyLinkBankCode = '1249')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'DTB', NULL, NULL, '1249', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Family Bank' AND EasyLinkBankCode = '1250')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Family Bank', NULL, NULL, '1250', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Faulu Bank' AND EasyLinkBankCode = '1251')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Faulu Bank', NULL, NULL, '1251', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Guardian Bank' AND EasyLinkBankCode = '1252')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Guardian Bank', NULL, NULL, '1252', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Gulf African Bank' AND EasyLinkBankCode = '1253')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Gulf African Bank', NULL, NULL, '1253', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Housing finance' AND EasyLinkBankCode = '1254')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Housing finance', NULL, NULL, '1254', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Kingdom Bank' AND EasyLinkBankCode = '1255')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Kingdom Bank', NULL, NULL, '1255', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'M-Oriental' AND EasyLinkBankCode = '1256')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'M-Oriental', NULL, NULL, '1256', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Middle East Bank' AND EasyLinkBankCode = '1257')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Middle East Bank', NULL, NULL, '1257', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Paramount' AND EasyLinkBankCode = '1258')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Paramount', NULL, NULL, '1258', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Premier Bank' AND EasyLinkBankCode = '1259')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Premier Bank', NULL, NULL, '1259', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Prime Bank' AND EasyLinkBankCode = '1260')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Prime Bank', NULL, NULL, '1260', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Sidian Bank' AND EasyLinkBankCode = '1261')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Sidian Bank', NULL, NULL, '1261', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'SPIRE Bank' AND EasyLinkBankCode = '1262')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'SPIRE Bank', NULL, NULL, '1262', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Stima SACCO' AND EasyLinkBankCode = '1263')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Stima SACCO', NULL, NULL, '1263', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Telkom Kenya' AND EasyLinkBankCode = '1264')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Telkom Kenya', NULL, NULL, '1264', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Unaitas Sacco' AND EasyLinkBankCode = '1265')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Unaitas Sacco', NULL, NULL, '1265', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Victoria Bank' AND EasyLinkBankCode = '1266')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Victoria Bank', NULL, NULL, '1266', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'VOOMA' AND EasyLinkBankCode = '1267')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'VOOMA', NULL, NULL, '1267', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'I&M Bank Limited' AND EasyLinkBankCode = '133')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'I&M Bank Limited', NULL, NULL, '133', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Co-operative Bank of Kenya Limited' AND EasyLinkBankCode = '139')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Co-operative Bank of Kenya Limited', NULL, NULL, '139', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Bank of Africa Kenya Limited' AND EasyLinkBankCode = '165')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Bank of Africa Kenya Limited', NULL, NULL, '165', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Credit Bank Limited' AND EasyLinkBankCode = '314')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Credit Bank Limited', NULL, NULL, '314', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Absa Bank' AND EasyLinkBankCode = '332')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Absa Bank', NULL, NULL, '332', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Kenya Commercial Bank LTD' AND EasyLinkBankCode = '341')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Kenya Commercial Bank LTD', NULL, NULL, '341', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'UBA KENYA BANK LTD' AND EasyLinkBankCode = '343')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'UBA KENYA BANK LTD', NULL, NULL, '343', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Equity Bank Limited' AND EasyLinkBankCode = '352')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Equity Bank Limited', NULL, NULL, '352', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'ECOBANK KENYA LIMITED' AND EasyLinkBankCode = '406')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'ECOBANK KENYA LIMITED', NULL, NULL, '406', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Standard Chartered Bank Kenya Limited' AND EasyLinkBankCode = '436')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Standard Chartered Bank Kenya Limited', NULL, NULL, '436', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Guaranty Trust Bank ( Kenya) Ltd.' AND EasyLinkBankCode = '488')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Guaranty Trust Bank ( Kenya) Ltd.', NULL, NULL, '488', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'STANBIC BANK KENYA LIMITED' AND EasyLinkBankCode = '656')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'STANBIC BANK KENYA LIMITED', NULL, NULL, '656', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Jamii Bora Bank' AND EasyLinkBankCode = '663')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Jamii Bora Bank', NULL, NULL, '663', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Consolidated Bank of Kenya Limited' AND EasyLinkBankCode = '698')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Consolidated Bank of Kenya Limited', NULL, NULL, '698', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Commercial Bank of Africa Limited' AND EasyLinkBankCode = '709')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Commercial Bank of Africa Limited', NULL, NULL, '709', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'K-Rep Bank Limited' AND EasyLinkBankCode = '778')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'K-Rep Bank Limited', NULL, NULL, '778', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'National Bank of Kenya Limited' AND EasyLinkBankCode = '855')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'National Bank of Kenya Limited', NULL, NULL, '855', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'KWFT BANK' AND EasyLinkBankCode = '901')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'KWFT BANK', NULL, NULL, '901', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'Cyncit Solutions' AND EasyLinkBankCode = '902')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'Cyncit Solutions', NULL, NULL, '902', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'KENYA POST OFFICE SAVINGS BANK' AND EasyLinkBankCode = '903')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'KENYA POST OFFICE SAVINGS BANK', NULL, NULL, '903', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'SBM Bank' AND EasyLinkBankCode = '952')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'SBM Bank', NULL, NULL, '952', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Kenya' AND BankName = 'NCBA' AND EasyLinkBankCode = '995')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Kenya', 1, 'NCBA', NULL, NULL, '995', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


-- Insert queries for South Korea banks from Easylink provider

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'BNP Paribas Bank' AND EasyLinkBankCode = 'BNPPARIBAS_061')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'BNP Paribas Bank', NULL, NULL, 'BNPPARIBAS_061', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'BOA Bank' AND EasyLinkBankCode = 'BOA_060')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'BOA Bank', NULL, NULL, 'BOA_060', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Busan Bank' AND EasyLinkBankCode = 'BUSAN_032')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Busan Bank', NULL, NULL, 'BUSAN_032', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Korea Citi Bank' AND EasyLinkBankCode = 'CITY_027')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Korea Citi Bank', NULL, NULL, 'CITY_027', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'DaeGu Bank' AND EasyLinkBankCode = 'DAEGU_031')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'DaeGu Bank', NULL, NULL, 'DAEGU_031', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Deutsche Bank' AND EasyLinkBankCode = 'DEUTSCHE_055')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Deutsche Bank', NULL, NULL, 'DEUTSCHE_055', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'KEBHana bank' AND EasyLinkBankCode = 'HANA_081')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'KEBHana bank', NULL, NULL, 'HANA_081', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'HSBC' AND EasyLinkBankCode = 'HSBC_054')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'HSBC', NULL, NULL, 'HSBC_054', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'ICBC' AND EasyLinkBankCode = 'ICBC_062')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'ICBC', NULL, NULL, 'ICBC_062', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'JeJu Bank' AND EasyLinkBankCode = 'JEJU_035')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'JeJu Bank', NULL, NULL, 'JEJU_035', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'JeonBuk Bank' AND EasyLinkBankCode = 'JEONBUK_037')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'JeonBuk Bank', NULL, NULL, 'JEONBUK_037', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'JP Morgan Bank' AND EasyLinkBankCode = 'JPMORGAN_057')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'JP Morgan Bank', NULL, NULL, 'JPMORGAN_057', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Kakao Bank' AND EasyLinkBankCode = 'KAKAOBANK_090')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Kakao Bank', NULL, NULL, 'KAKAOBANK_090', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'K-Bank' AND EasyLinkBankCode = 'KBANK_089')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'K-Bank', NULL, NULL, 'KBANK_089', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Korea Technology Finance Corporation' AND EasyLinkBankCode = 'KIBO_077')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Korea Technology Finance Corporation', NULL, NULL, 'KIBO_077', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'IBK - Industrial Bank of Korea' AND EasyLinkBankCode = 'KIUP_003')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'IBK - Industrial Bank of Korea', NULL, NULL, 'KIUP_003', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Kookmin Bank' AND EasyLinkBankCode = 'KUKMIN_004')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Kookmin Bank', NULL, NULL, 'KUKMIN_004', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'KwangJu Bank' AND EasyLinkBankCode = 'KWANGJU_034')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'KwangJu Bank', NULL, NULL, 'KWANGJU_034', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'KyongNam Bank' AND EasyLinkBankCode = 'KYONGNAM_039')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'KyongNam Bank', NULL, NULL, 'KYONGNAM_039', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'National Forestry Cooperative Federation' AND EasyLinkBankCode = 'NFCF_064')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'National Forestry Cooperative Federation', NULL, NULL, 'NFCF_064', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'NongHyup Bank' AND EasyLinkBankCode = 'NONGHYUP_011')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'NongHyup Bank', NULL, NULL, 'NONGHYUP_011', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'NongHyup Bank - National Agricultural Cooperative Federation' AND EasyLinkBankCode = 'NONGHYUP_012')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'NongHyup Bank - National Agricultural Cooperative Federation', NULL, NULL, 'NONGHYUP_012', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Post Office' AND EasyLinkBankCode = 'POSTOFFICE_071')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Post Office', NULL, NULL, 'POSTOFFICE_071', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Korea Federation of Community Credit Cooperatives' AND EasyLinkBankCode = 'SAEMAEULGEUMGO_045')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Korea Federation of Community Credit Cooperatives', NULL, NULL, 'SAEMAEULGEUMGO_045', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'SanUp Bank' AND EasyLinkBankCode = 'SANUP_002')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'SanUp Bank', NULL, NULL, 'SANUP_002', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'SangHo Deposit Bank' AND EasyLinkBankCode = 'SB_050')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'SangHo Deposit Bank', NULL, NULL, 'SB_050', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'SC Bank' AND EasyLinkBankCode = 'SC_023')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'SC Bank', NULL, NULL, 'SC_023', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'ShinHan Bank' AND EasyLinkBankCode = 'SHINHAN_026')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'ShinHan Bank', NULL, NULL, 'SHINHAN_026', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'ShinHan Bank' AND EasyLinkBankCode = 'SHINHAN_088')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'ShinHan Bank', NULL, NULL, 'SHINHAN_088', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'ShinHyup Bank' AND EasyLinkBankCode = 'SINHYUB_048')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'ShinHyup Bank', NULL, NULL, 'SINHYUB_048', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Korea Eximbank' AND EasyLinkBankCode = 'SUCHULIB_008')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Korea Eximbank', NULL, NULL, 'SUCHULIB_008', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'SuHyup Bank' AND EasyLinkBankCode = 'SUHYUP_007')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'SuHyup Bank', NULL, NULL, 'SUHYUP_007', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'TOSS BANK' AND EasyLinkBankCode = 'TOSSBANK_092')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'TOSS BANK', NULL, NULL, 'TOSSBANK_092', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'South Korea' AND BankName = 'Woori Bank' AND EasyLinkBankCode = 'WOORI_020')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'South Korea', 1, 'Woori Bank', NULL, NULL, 'WOORI_020', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BigPay' AND EasyLinkBankCode = '408000')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BigPay', NULL, NULL, '408000', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'Boost Bank Berhad' AND EasyLinkBankCode = '408001')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'Boost Bank Berhad', NULL, NULL, '408001', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'FINEXUS CARDS SDN BHD' AND EasyLinkBankCode = '408002')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'FINEXUS CARDS SDN BHD', NULL, NULL, '408002', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'AFFIN BANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5074'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'AFFIN BANK BERHAD';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'GX Bank Berhad' AND EasyLinkBankCode = '408003')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'GX Bank Berhad', NULL, NULL, '408003', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'BANGKOK BANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5096'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'BANGKOK BANK BERHAD';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BANK ISLAM MALAYSIA BHD' AND EasyLinkBankCode = '5097')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BANK ISLAM MALAYSIA BHD', NULL, NULL, '5097', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);

IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BANK KERJASAMA RAKYAT' AND EasyLinkBankCode = '5099')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BANK KERJASAMA RAKYAT', NULL, NULL, '5099', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BANK MUAMALAT (M) BHD' AND EasyLinkBankCode = '5100')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BANK MUAMALAT (M) BHD', NULL, NULL, '5100', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BANK OF CHINA (MAS) BHD' AND EasyLinkBankCode = '5103')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BANK OF CHINA (MAS) BHD', NULL, NULL, '5103', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BANK PERTANIAN (M) BHD' AND EasyLinkBankCode = '5105')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BANK PERTANIAN (M) BHD', NULL, NULL, '5105', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'BSN' AND EasyLinkBankCode = '5110')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'BSN', NULL, NULL, '5110', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'CIMB BANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5112'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'CIMB BANK BERHAD';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'CIMB ISLAMIC BANK BHD' AND EasyLinkBankCode = '5117')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'CIMB ISLAMIC BANK BHD', NULL, NULL, '5117', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'CITIBANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5119'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'CITIBANK BERHAD';
END



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'DEUTSCHE BANK (MAS) BHD' AND EasyLinkBankCode = '5121')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'DEUTSCHE BANK (MAS) BHD', NULL, NULL, '5121', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'HONG LEONG BANK BHD' AND EasyLinkBankCode = '5125')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'HONG LEONG BANK BHD', NULL, NULL, '5125', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'HONG LEONG ISLAMIC BANK BHD' AND EasyLinkBankCode = '5126')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'HONG LEONG ISLAMIC BANK BHD', NULL, NULL, '5126', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'HSBC BANK MALAYSIA BHD' AND EasyLinkBankCode = '5128')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'HSBC BANK MALAYSIA BHD', NULL, NULL, '5128', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'J.P.MORGAN CHASE BANK (M) BHD' AND EasyLinkBankCode = '5131')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'J.P.MORGAN CHASE BANK (M) BHD', NULL, NULL, '5131', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'KUWAIT FINANCE HOUSE' AND EasyLinkBankCode = '5135')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'KUWAIT FINANCE HOUSE', NULL, NULL, '5135', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MALAYAN BANKING BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5141'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MALAYAN BANKING BERHAD';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'OCBC BANK (MALAYSIA) BHD' AND EasyLinkBankCode = '5148')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'OCBC BANK (MALAYSIA) BHD', NULL, NULL, '5148', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'PUBLIC BANK BHD' AND EasyLinkBankCode = '5151')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'PUBLIC BANK BHD', NULL, NULL, '5151', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'PUBLIC ISLAMIC BANK BHD' AND EasyLinkBankCode = '5153')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'PUBLIC ISLAMIC BANK BHD', NULL, NULL, '5153', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'RHB BANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5155'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'RHB BANK BERHAD';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'RHB ISLAMIC BANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '5156'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'RHB ISLAMIC BANK BERHAD';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'STANDARD CHARTERED BANK' AND EasyLinkBankCode = '5162')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'STANDARD CHARTERED BANK', NULL, NULL, '5162', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'UNITED OVERSEAS BANK (MALAYSIA) BHD' AND EasyLinkBankCode = '5166')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'UNITED OVERSEAS BANK (MALAYSIA) BHD', NULL, NULL, '5166', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'BNP PARIBAS MALAYSIA BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '7541'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'BNP PARIBAS MALAYSIA BERHAD';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'CHINA CONSTRUCTION BANK MALAYSIA BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '7542'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'CHINA CONSTRUCTION BANK MALAYSIA BERHAD';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA' AND EasyLinkBankCode = '7543')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'INDUSTRIAL AND COMMERCIAL BANK OF CHINA', NULL, NULL, '7543', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MBSB BANK BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '7544'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MBSB BANK BERHAD';
END



IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MIZUHO BANK MALAYSIA BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '7545'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MIZUHO BANK MALAYSIA BERHAD';
END


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MUFG BANK MALAYSIA BERHAD'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '7546'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Malaysia'
        AND BankName = 'MUFG BANK MALAYSIA BERHAD';
END


IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Malaysia' AND BankName = 'SUMITOMO MITSUI BANK BERHAD' AND EasyLinkBankCode = '7547')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Malaysia', 1, 'SUMITOMO MITSUI BANK BERHAD', NULL, NULL, '7547', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);




IF NOT EXISTS (SELECT 1 FROM Master.BankProviders WHERE Provider = 'Easylink' AND Country = 'Nepal' AND BankName = 'RASTRIYA BANIJYA BANK' AND EasyLinkBankCode = '70807300')
INSERT INTO Master.BankProviders (Id, Provider, Country, Status, BankName, BranchName, MestaBankCode, EasyLinkBankCode, MestaBranchCode, EasyLinkBranchCode, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy)
VALUES (NEWID(), 'Easylink', 'Nepal', 1, 'RASTRIYA BANIJYA BANK', NULL, NULL, '70807300', NULL, NULL, GETUTCDATE(), 'System', NULL, NULL);


IF EXISTS (
    SELECT 1 
    FROM master.BankProviders
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Nepal'
        AND BankName = 'NEPAL BANK LIMITED'
)
BEGIN
    UPDATE master.BankProviders
    SET 
        Provider = 'Mesta, Easylink',
        EasyLinkBankCode = '71400100'
    WHERE 
        Provider = 'Mesta'
        AND Country = 'Nepal'
        AND BankName = 'NEPAL BANK LIMITED';
END


IF EXISTS (SELECT 1 FROM [Common].[Template] WHERE Code = 'Static Invoice')
BEGIN
    UPDATE [Common].[Template]
    SET TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet"><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=Lato:ital,wght@0,100;0,300;0,400;0,700;0,900;1,100;1,300;1,400;1,700;1,900&display=swap" rel="stylesheet"><style type="text/css">body{font-size:16px;padding:16px;font-family:"IBM Plex Sans",sans-serif;font-optical-sizing:auto;background-color:#151619;color:#fff}th{text-align:left}.items-table th{padding:16px;font-size:14px;font-weight:600}.items-table td{padding:12px 16px;font-size:14px;font-weight:400}</style></head><body><table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:706px" cellpadding="0" cellspacing="0"><tbody><tr><td style=""><p style="font-size:30px;font-weight:500;color:#fff;margin:4px 0">{{Amount}} {{Currency}}</p><p style="font-size:16px;font-weight:400;color:#fff;margin:0 0 4px 0">{{MerchantName}}</p><p style="font-size:16px;font-weight:400;color:#fff;margin:0">Network : {{NetworkName}}</p></td><td style="text-align:end"><p style="font-size:18px;font-weight:600;color:#b6b8ba;margin:0">{{PaymentType}}</p><p style="font-size:14px;font-weight:400;color:#b6b8ba">Order ID : {{OrderId}}</p><p style="font-size:14px;font-weight:400">Due Date : {{RenderDueDate}}</p></td></tr><tr><td colspan="2"><div style="border-radius:2px;border:1px solid rgba(216,244,246,.09);background:rgba(56,57,59,.04);padding:0 136px;margin-top:20px"><table style="width:100%" cellspacing="0"><tr><td style="text-align:center;padding:20px 0"><h1 style="font-size:18px;font-weight:600">{{Currency}} ({{NetworkName}})</h1><img src="{{QRCodeUrl}}" style="display:inline-block!important;width:152px;margin:0 auto" alt=""><p style="font-size:14px;font-weight:400;color:#b6b8ba;margin:0;margin-top:10px">{{DueAmount}} {{Currency}}</p><div style="display:flex;justify-content:center"><p style="font-size:10px;font-weight:600;color:{};">{{InvoiceState}}</p></div><p style="color:rgba(255,255,255,.55);font-size:14px;font-weight:400;margin-bottom:6px;margin-top:12px">Recepient''s wallet address</p><div><p style="margin:0;color:#bd9529;font-size:12px;font-weight:500" id="copyStatic">{{WalletAddress}} <img id="copyStaticAddress" onclick="copyStaticAddress" style="vertical-align:middle;cursor:pointer;display:inline-block!important" src="https://devdottstoragespace.blob.core.windows.net/arthaimages/copy_icon.svg" alt=""></p><p style="font-size:14px;font-weight:400;color:rgba(255,255,255,.55);margin-top:20px"><strong style="font-weight:700;color:rgba(255,255,255,255)">Note :</strong>Please double-check all details, including the selected coin and network, before Payment. Incorrect information may result in a loss of funds.</p><div><p style="color:#b6b8ba;font-family:Lato;font-size:14px;font-weight:600;margin-bottom:6px">Payment Link</p><p style="margin:0;color:#bd9529;font-size:16px;font-weight:500;display:inline-block!important" id="copyPaymentLink">{{PaymentLink}} <img id="" style="vertical-align:middle;margin-left:8px;cursor:pointer;display:inline-block" src="https://devdottstoragespace.blob.core.windows.net/arthaimages/copy_icon.svg" alt="" onclick="copyPaymentLink"></p></div><div><p style="color:rgba(255,255,255,.5);font-family:Lato;font-size:14px;font-weight:500;margin-bottom:6px">Share it on</p><a href="https://wa.me/" target="_blank" style="color:transparent;text-decoration:none"><img src="https://devdottstoragespace.blob.core.windows.net/arthaimages/whatsapp.svg" style="margin-right:20px;cursor:pointer;display:inline-block!important" alt=""></a><a href="mailto:" style="color:transparent;text-decoration:none"><img src="https://devdottstoragespace.blob.core.windows.net/arthaimages/email.svg" alt="" style="cursor:pointer;display:inline-block!important"></a></div></div></td></tr></table></div></td></tr></tbody></table></body></html>' WHERE Code = 'Static Invoice'
END
GO