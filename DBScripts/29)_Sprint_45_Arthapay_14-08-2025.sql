

----14-08-2025---Teams-----
IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'TeamInvites'
      AND COLUMN_NAME = 'Status'
)
BEGIN
    ALTER TABLE Member.TeamInvites
    ADD [Status] INT NULL;
END


IF EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'TeamInvites'
      AND COLUMN_NAME = 'Status'
)
BEGIN
    UPDATE Member.TeamInvites
    SET Status = 1
    WHERE Status IS NULL;
END


----------------------Wallets scripts-------------------
IF EXISTS (SELECT 1 FROM master.Products WHERE appname = 'Vaults')
BEGIN
update master.Products set appname ='Wallets' where appname ='Vaults'
end 

IF EXISTS (SELECT 1 FROM common.Commissions WHERE appname = 'Vaults')
BEGIN
update common.Commissions set appname ='Wallets' where appname ='Vaults'
end

IF EXISTS (SELECT 1 FROM Finance.[Transaction] WHERE TxSource = 'Vaults')
BEGIN
update Finance.[Transaction] set TxSource ='Wallets' where TxSource='Vaults'
end


IF EXISTS (SELECT 1 FROM common.JsonList WHERE modulename = 'TransactionScreen')
BEGIN
update common.JsonList set jsondata ='{"TransactionScreens":[{"Name":"All","Code":"All","Recorder":1},{"Name":"Wallets","Code":"Wallets","Recorder":2},{"Name":"Exchange","Code":"Exchange","Recorder":3},{"Name":"Banks","Code":"Banks","Recorder":4},{"Name":"Cards","Code":"Cards","Recorder":5},{"Name":"Payments","Code":"Payments","Recorder":6}]}' where modulename ='TransactionScreen'
end


IF EXISTS (
    SELECT 1
    FROM Security.RolePermission
    WHERE AppName = 'admin'
      AND ScreenName = 'import'
)
BEGIN
    UPDATE Security.RolePermission
    SET IsEnabled = 0
    WHERE AppName = 'admin'
      AND ScreenName = 'import';
END



IF EXISTS (
    SELECT 1
    FROM Common.StateChange
    WHERE Type = 'deposit fiat'
      AND FromState = 'pending'
)
BEGIN
    UPDATE Common.StateChange
    SET ToStates = 'Approved,Rejected'
    WHERE Type = 'deposit fiat'
      AND FromState = 'pending';
END



IF EXISTS (
    SELECT 1
    FROM Common.StateChange
    WHERE Type = 'withdraw fiat'
      AND FromState = 'pending'
)
BEGIN
    UPDATE Common.StateChange
    SET ToStates = 'Approved,Rejected'
    WHERE Type = 'withdraw fiat'
      AND FromState = 'pending';
END



IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Finance'
      AND TABLE_NAME = 'Transaction'
      AND COLUMN_NAME = 'NetAmount'
)
BEGIN
    ALTER TABLE [Finance].[Transaction]
    ADD NetAmount decimal NULL;
END




IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'Address'
      AND COLUMN_NAME = 'FavoriteName'
)
BEGIN
    ALTER TABLE Member.Address
    ADD FavoriteName VARCHAR(255) NULL;
END




IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'Address'
      AND COLUMN_NAME = 'FirstName'
)
BEGIN
    ALTER TABLE Member.Address
    DROP COLUMN FirstName;
END;

IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME = 'Address'
      AND COLUMN_NAME = 'LastName'
)
BEGIN
    ALTER TABLE Member.Address
    DROP COLUMN LastName;
END;




IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Common'
      AND TABLE_NAME = 'Countries'
      AND COLUMN_NAME = 'RiskFactor'
)
BEGIN
    ALTER TABLE Common.Countries
    ADD RiskFactor VARCHAR(50);
END




IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Afghanistan'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Afghanistan';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Belarus'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Belarus';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Central African Republic'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Central African Republic';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'China'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'China';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Cuba'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Cuba';
END




IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Ethiopia'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Ethiopia';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Guatemala'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Guatemala';
END




IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Haiti'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Haiti';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Iraq'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Iraq';
END




IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Lebanon'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Lebanon';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Libya'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Libya';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Mali'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Mali';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Myanmar'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Myanmar';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Nicaragua'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Nicaragua';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'North Korea'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'North Korea';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Somalia'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Somalia';
END




IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'South Sudan'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'South Sudan';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Sudan'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Sudan';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Syria'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Syria';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Ukraine'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Ukraine';
END


IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Venezuela'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Venezuela';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Yemen'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Yemen';
END



IF NOT EXISTS (
    SELECT 1
    FROM Common.Countries
    WHERE Name = 'Zimbabwe'
      AND RiskFactor = 'Sanctioned'
)
BEGIN
    UPDATE Common.Countries
    SET RiskFactor = 'Sanctioned'
    WHERE Name = 'Zimbabwe';
END


IF EXISTS (
    SELECT 1
    FROM Member.Address
    WHERE Email LIKE '%@%'
)
BEGIN
    UPDATE Member.Address
    SET FavoriteName = LEFT(Email, CHARINDEX('@', Email) - 1)
    WHERE Email LIKE '%@%';
END



update Common.GridMetaData set GridMetaData='{"columns":[{"field":"customerName","title":"Customer Name","filter":true,"width":220,"locked":true,"customCell":"RFP","footerCell":"footerTitle","show":true,"orderIndex":1,"originalIndex":1,"isFiltered":false},{"field":"txId","title":"Transaction ID","filter":true,"width":220,"show":true,"orderIndex":2,"originalIndex":2,"isFiltered":false,"customCell":null},{"field":"accountNumberOrAddress","title":"AccountNumber/Address","filter":true,"width":220,"show":true,"orderIndex":3,"originalIndex":3,"isFiltered":false,"customCell":null},{"field":"date","title":"Transaction Date","filter":true,"width":220,"filterType":"date","isShowTime":true,"customCell":"RFP","show":true,"orderIndex":4,"originalIndex":4,"isFiltered":false},{"field":"module","title":"Module","filter":true,"width":150,"show":true,"orderIndex":5,"originalIndex":5,"isFiltered":false,"customCell":null},{"field":"type","title":"Transaction Type","filter":false,"width":200,"show":true,"orderIndex":6,"originalIndex":6,"isFiltered":false,"customCell":null,"sortable":false},{"field":"currency","title":"Currency","filter":true,"width":150,"show":true,"orderIndex":7,"originalIndex":7,"isFiltered":false,"customCell":null},{"field":"network","title":"Network","filter":true,"width":150,"show":true,"orderIndex":8,"originalIndex":8,"isFiltered":false,"customCell":null},{"field":"beforeAmount","title":"Before Amount","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":9,"originalIndex":9,"isFiltered":false},{"field":"amount","title":"Amount","filter":false,"width":150,"sortable":false,"customCell":"RFP","show":true,"orderIndex":10,"originalIndex":10,"isFiltered":false},{"field":"afterAmount","title":"After Amount","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":11,"originalIndex":11,"isFiltered":false},{"field":"commission","title":"Commission","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":12,"originalIndex":12,"isFiltered":false},{"field":"flatFee","title":"Flat Fee","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":13,"originalIndex":13,"isFiltered":false},{"field":"profit","title":"Profit","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":14,"originalIndex":14,"isFiltered":false},{"field":"affilateFee","title":"Referral Amount","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":16,"originalIndex":15,"isFiltered":false},{"field":"companyProfit","title":"Company Profit","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","footerCell":"sum","customCell":"RFP","show":true,"orderIndex":15,"originalIndex":15,"isFiltered":false},{"field":"status","title":"Status","filter":true,"width":150,"customCell":"RFP","show":true,"orderIndex":17,"originalIndex":17,"isFiltered":false},{"field":"transactionReference","title":"Transaction Reference","filter":true,"width":240,"customCell":"RFP","show":true,"orderIndex":18,"originalIndex":18,"isFiltered":false},{"field":"senderName","title":"Sender Name","filter":true,"width":150,"show":true,"orderIndex":19,"originalIndex":19,"isFiltered":false,"customCell":null},{"field":"senderBankName","title":"Sender Bank Name","filter":true,"width":220,"show":true,"orderIndex":20,"originalIndex":20,"isFiltered":false,"customCell":null},{"field":"senderBankAccountNumber","title":"Sender Bank Account Number","filter":true,"width":240,"show":true,"orderIndex":21,"originalIndex":21,"isFiltered":false,"customCell":null},{"field":"amlStatus","title":"KYT Status","filter":true,"width":150,"customCell":"RFP","show":true,"orderIndex":22,"originalIndex":22,"isFiltered":false},{"field":"riskscore","title":"KYT Score","filter":false,"sortable":false,"width":150,"dataType":"number","filterType":"numeric","show":true,"orderIndex":23,"originalIndex":23,"isFiltered":false},{"field":"riskScoreProvider","title":"KYT Score Details","filter":false,"sortable":false,"width":200,"dataType":"number","filterType":"numeric","customCell":"RFP","show":true,"orderIndex":24,"originalIndex":24,"isFiltered":false},{"field":"remarks","title":"Remarks","filter":true,"width":260,"show":true,"orderIndex":25,"originalIndex":25,"isFiltered":false,"customCell":null},{"field":"info","title":"Commission Info","width":150,"customCell":"RFP","show":true,"orderIndex":26,"originalIndex":26,"isFiltered":false}],"dataState":{"skip":0,"take":10}}' where ScreenName='transactions'



IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'UserProfile' AND TABLE_SCHEMA = 'kyc' AND COLUMN_NAME = 'IpAddress')
BEGIN
    ALTER TABLE Kyc.UserProfile ADD IpAddress NVARCHAR(50) NULL;
END


IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'PayeeAccountsDetails' AND COLUMN_NAME = 'FailedRemarks')
BEGIN
    ALTER TABLE [Common].[PayeeAccountsDetails] ALTER COLUMN [FailedRemarks] NVARCHAR(4000) NULL;
END
GO