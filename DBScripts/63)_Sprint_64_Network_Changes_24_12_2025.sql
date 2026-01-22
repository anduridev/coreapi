	
IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CustomerWalletMaster' AND COLUMN_NAME = 'Logo')
BEGIN
    ALTER TABLE Member.CustomerWalletMaster ADD [Logo] NVARCHAR(256)  NULL ;
END


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Finance' AND TABLE_NAME = 'Transaction' AND COLUMN_NAME = 'CustomerWalletMasterId')
BEGIN
    ALTER TABLE Finance.[Transaction] ADD CustomerWalletMasterId UNIQUEIDENTIFIER NULL;
END



------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE name = N'ReferenceLevels' AND object_id = OBJECT_ID(N'Finance.[Transaction]'))
BEGIN
    ALTER TABLE Finance.[Transaction] ADD ReferenceLevels NVARCHAR(20) NULL;
END;
 ---------------------------------------------------
 
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE name = N'TotalReferelAmount' AND object_id = OBJECT_ID(N'Finance.[Transaction]'))
BEGIN
    ALTER TABLE Finance.[Transaction] ADD TotalReferelAmount DECIMAL(25,8) NULL;
END;
---------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE name = N'ReferenceType' AND object_id = OBJECT_ID(N'Finance.[Transaction]'))
BEGIN
   ALTER TABLE Finance.[Transaction] ADD ReferenceType NVARCHAR(50) NULL;
END;

------------------------------------------------------------------------------------------


IF EXISTS (
    SELECT 1
    FROM sys.columns 
    WHERE Name = N'ReferralBonus'
      AND Object_ID = Object_ID(N'common.CommissionsMaster')
)
BEGIN
    ALTER TABLE common.CommissionsMaster
    DROP COLUMN ReferralBonus;
END

---------->Logos Migration



--------->Logos Migration in Member.CustomerWallet

UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDT.svg' WHERE currency='USDT' AND CurrencyType='Crypto'
UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/XSGD.svg' WHERE currency='XSGD' AND CurrencyType='Crypto'
UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/MYRC.svg' WHERE currency='MYRC' AND CurrencyType='Crypto'
UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDC.svg' WHERE currency='USDC' AND CurrencyType='Crypto'
UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/SOL.svg' WHERE currency='SOL' AND CurrencyType='Crypto'
UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/BTC.svg' WHERE currency='BTC' AND CurrencyType='Crypto'
UPDATE Member.CustomerWallet  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/ETH.svg' WHERE currency='ETH' AND CurrencyType='Crypto'

--------->Logos Migration in Master.Products

UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDT.svg' WHERE code='USDT' AND CurrencyType='Crypto'
UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/XSGD.svg' WHERE code='XSGD' AND CurrencyType='Crypto'
UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/MYRC.svg' WHERE code='MYRC' AND CurrencyType='Crypto'
UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDC.svg' WHERE code='USDC' AND CurrencyType='Crypto'
UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/SOL.svg' WHERE code='SOL' AND CurrencyType='Crypto'
UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/BTC.svg' WHERE code='BTC' AND CurrencyType='Crypto'
UPDATE Master.Products  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/ETH.svg' WHERE code='ETH' AND CurrencyType='Crypto'


--------->Logos Migration in Master.ProductPairs


UPDATE Master.ProductPairs SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDT.svg' WHERE Pair='USDT' 
UPDATE Master.ProductPairs  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/XSGD.svg' WHERE Pair='XSGD' 
UPDATE Master.ProductPairs  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/MYRC.svg' WHERE Pair='MYRC' 
UPDATE Master.ProductPairs  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDC.svg' WHERE Pair='USDC' 
UPDATE Master.ProductPairs  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/SOL.svg' WHERE Pair='SOL' 
UPDATE Master.ProductPairs  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/BTC.svg' WHERE Pair='BTC' 
UPDATE Master.ProductPairs  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/ETH.svg' WHERE Pair='ETH' 



--------->Logos Migration in Master.WalletConfigurations

UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDT.svg' WHERE WalletCode='USDT' AND CurrencyType='Crypto'
UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/XSGD.svg' WHERE WalletCode='XSGD' AND CurrencyType='Crypto'
UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/MYRC.svg' WHERE WalletCode='MYRC' AND CurrencyType='Crypto'
UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDC.svg' WHERE WalletCode='USDC' AND CurrencyType='Crypto'
UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/SOL.svg' WHERE WalletCode='SOL' AND CurrencyType='Crypto'
UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/BTC.svg' WHERE WalletCode='BTC' AND CurrencyType='Crypto'
UPDATE Master.WalletConfigurations  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/ETH.svg' WHERE WalletCode='ETH' AND CurrencyType='Crypto'

--------->Logos Migration in Member.CustomerWalletMaster

UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDT.svg' WHERE CurrencyCode='USDT' AND Type='Crypto'
UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/XSGD.svg' WHERE CurrencyCode='XSGD' AND Type='Crypto'
UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/MYRC.svg' WHERE CurrencyCode='MYRC' AND Type='Crypto'
UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/USDC.svg' WHERE CurrencyCode='USDC' AND Type='Crypto'
UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/SOL.svg' WHERE CurrencyCode='SOL' AND Type='Crypto'
UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/BTC.svg' WHERE CurrencyCode='BTC' AND Type='Crypto'
UPDATE Member.CustomerWalletMaster  SET Logo='https://arthaonestorageprd.blob.core.windows.net/images/ArthaImages/ETH.svg' WHERE CurrencyCode='ETH' AND Type='Crypto'


Update common.commissions set isfixedfee=0 where appname='Wallets'
Update member.customerwallet set concurrencystamp=newid() 
Update member.CustomerWalletMaster set concurrencystamp=newid()
Update member.customerwallet set appname='Wallets' where provider='exchange'


----Banks Withdraw Template Change-----
IF EXISTS (SELECT 1FROM Common.Template where Code = 'TransactionTemplates' and Type = 'crypto' and AppName = 'bank' and ScreenName = 'Withdraw')
BEGIN
update Common.Template set TemplateContent = '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>Document</title><link rel="preconnect" href="https://fonts.googleapis.com"><link rel="preconnect" href="https://fonts.gstatic.com" crossorigin><link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:wght@300;400;500;600&display=swap" rel="stylesheet"><style> body { font-size: 16px; padding: 16px; font-family: "IBM Plex Sans", sans-serif; background-color: #fff; color: #000; } .label { width: 200px; vertical-align: top; padding: 8px 20px; font-size: 16px; line-height: 21px; font-weight: 400; } .value { vertical-align: top; padding: 8px 20px; font-size: 16px; line-height: 21px; font-weight: 400; } .hash-text { word-break: break-all; margin: 0; } .hash-link { color: #bd9529; word-break: break-all; }</style></head><body><table style="width:595px; margin:auto; border-style:none;" cellpadding="0" cellspacing="0"><tbody><tr><td style="padding-bottom:18px; padding-top:20px;"><img src="{{CompanyLogo}}" alt="logo" width="150px"></td></tr><tr><td><table style="border:1px solid rgba(216,244,246,.09); background:rgba(56,57,59,.04); width:100%;"><tbody><tr><td style="padding:28px; padding-bottom:8px; font-size:16px;"> {{Type}} </td></tr><tr><td style="padding:18px;"><table style="border-radius:2px; border:1px solid rgba(216,244,246,.09); background:rgba(56,57,59,.04); width:100%;"><tbody><tr><td colspan="2" style="padding:8px 20px; font-size:22px; font-weight:400;"> Transaction Details </td></tr><tr><td class="label">Transaction Date</td><td class="value">{{Date}}</td></tr><tr><td class="label">Transaction ID</td><td class="value">{{TransactionId}}</td></tr><tr><td class="label">Transaction Type</td><td class="value">{{Type}}</td></tr><tr><td class="label">Transaction Wallet</td><td class="value">{{Wallet}}</td></tr><tr><td class="label">Withdraw Amount</td><td class="value">{{Volume}}</td></tr><tr><td class="label">Fee</td><td class="value">{{Fees}}</td></tr><tr><td class="label">Net Amount</td><td class="value">{{Amount}}</td></tr><tr><td class="label">Status</td><td class="value">{{State}}</td></tr></tbody></table></td></tr><tr><td style="padding-bottom:16px; text-align:center; font-size:16px;"> “This is computer generated transaction slip, no signature required.” </td></tr><tr><td style="padding:8px 28px 18px 28px; font-size:16px; font-weight:500;"> Best regards, </td></tr><tr><td style="padding:0 28px 18px 28px; font-size:16px;"> The {{CompanyName}} Team </td></tr></tbody></table></td></tr></tbody></table></body></html>' where Code = 'TransactionTemplates' and Type = 'crypto' and AppName = 'bank' and ScreenName = 'Withdraw'
END


