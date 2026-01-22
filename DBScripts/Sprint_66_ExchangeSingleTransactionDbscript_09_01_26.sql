IF NOT EXISTS ( SELECT 1  FROM sys.columns   WHERE Name = 'ToValueBefore' AND Object_ID = Object_ID('[Finance].[Transaction]'))
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD ToValueBefore DECIMAL(36,18) NULL;
END
GO
 
IF NOT EXISTS (SELECT 1  FROM sys.columns WHERE Name = 'ToValue' AND Object_ID = Object_ID('[Finance].[Transaction]'))
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD ToValue DECIMAL(36,18) NULL;
END
GO
 
IF NOT EXISTS (SELECT 1  FROM sys.columns   WHERE Name = 'ToValueAfter' AND Object_ID = Object_ID('[Finance].[Transaction]'))
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD ToValueAfter DECIMAL(36,18) NULL;
END
GO

 
IF NOT EXISTS (SELECT 1  FROM sys.columns WHERE Name = 'SpotRate'AND Object_ID = Object_ID('[Finance].[Transaction]'))
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD SpotRate DECIMAL(36,18) NULL;
END
GO
 
IF NOT EXISTS (SELECT 1  FROM sys.columns   WHERE Name = 'ConvertSendToProvider' AND Object_ID = Object_ID('[Finance].[Transaction]'))
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD ConvertSendToProvider DECIMAL(36,18) NULL;
END
GO
 
IF NOT EXISTS (SELECT 1   FROM sys.columns WHERE Name = 'ProviderSpread' AND Object_ID = Object_ID('[Finance].[Transaction]'))
BEGIN
    ALTER TABLE [Finance].[Transaction] ADD ProviderSpread DECIMAL(36,18) NULL;
END
GO


-------------------------------------------------- Referral Bonus Template Updation------------------------------------------------------------------------------------
  IF EXISTS( SELECT 1 FROM Common.Template WHERE ScreenName = 'Referral Bonus')
BEGIN
  update Common.Template  set TemplateContent='<!DOCTYPE html>
<html lang="en">
  <head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width,initial-scale=1">
    <title>Document</title>
    <link rel="preconnect" href="https://fonts.googleapis.com">
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
    <link href="https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;1,100;1,200;1,300;1,400;1,500;1,600;1,700&family=Plus+Jakarta+Sans:ital,wght@0,200..800;1,200..800&family=Poppins:ital,wght@0,100;0,200;0,300;0,400;0,500;0,600;0,700;0,800;0,900;1,100;1,200;1,300;1,400;1,500;1,600;1,700;1,800;1,900&display=swap" rel="stylesheet">
    <style type="text/css">
      body {
        font-size: 16px;
        padding: 16px;
        font-family: "IBM Plex Sans", sans-serif;
        font-optical-sizing: auto;
        background-color: #fff;
        color: #000
      }
    </style>
  </head>
  <body>
    <table style="border-style:none;font-family:IBM Plex Sans,sans-serif;margin:auto;height:100%;width:595px" cellpadding="0" cellspacing="0">
      <tbody>
        <tr>
          <td style="padding-bottom:18px;padding-top:20px">
            <img src="{{CompanyLogo}}" alt="logo" width="150px">
          </td>
        </tr>
        <tr>
          <td>
            <table style="border:1px solid rgba(216,244,246,.09);background:rgba(56,57,59,.04);height:100%;width:100%">
              <tbody>
                <tr>
                  <td style="color:#000;font-size:16px;font-weight:400;padding:28px 28px 8px 28px">{{DocType}}</td>
                </tr>
                <tr>
                  <td style="padding:18px">
                    <table style="border-radius:2px;border:1px solid rgba(216,244,246,.09);background:rgba(56,57,59,.04);height:100%;width:100%">
                      <tbody>
                        <tr>
                          <td colspan="2" style="color:#000;font-size:22px;font-weight:400;padding:8px 20px">Transaction Details</td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Transaction Date</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{Date}}</p>
                          </td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Transaction ID</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{TransactionId}}</p>
                          </td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Transaction Type</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{Type}}</p>
                          </td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Transaction Wallet</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{Wallet}}</p>
                          </td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Transaction Amount</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{Amount}}</p>
                          </td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Status</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{State}}</p>
                          </td>
                        </tr>
                        <tr>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">Remarks</p>
                          </td>
                          <td style="padding:8px 20px;color:#000;font-size:16px;font-weight:400;line-height:normal">
                            <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px">{{Remarks}}</p>
                          </td>
                        </tr>
                      </tbody>
                    </table>
                  </td>
                </tr>
                <tr>
                  <td colspan="2" style="padding-bottom:16px">
                    <p style="margin:0;color:#000;font-size:16px;font-weight:400;line-height:normal;line-height:21px;text-align:center">“This is computer generated transaction slip, no signature required.”</p>
                  </td>
                </tr>
                <tr>
                  <td style="color:#000;font-size:16px;font-weight:500;padding:8px 28px 18px 28px">Best regards,</td>
                </tr>
                <tr>
                  <td style="color:#000;font-size:16px;font-weight:400;padding:0 28px 18px 28px">The {{CompanyName}}</td>
                </tr>
              </tbody>
            </table>
          </td>
        </tr>
      </tbody>
    </table>
  </body>
</html>' where ScreenName='Referral Bonus'
End

------------------------------------------------------  Paybase Migration  ---------------------------------------------------------------------------------------------
-------------------------------->>Buy(PaybaseTst)
 -------------------------------------->>>Buy select Query for Data Checking Purpose
WITH OrderedTx AS (
    SELECT *,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType = 'Buy'
      AND State = 'Approved'
     -- AND TxId = 'B8DE26AE72B5348F'
),
FiatRow AS (
    SELECT TOP 1
        Before  AS FiatBefore,
        Amount  AS FiatAmount,
        [After] AS FiatAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
),
CryptoRow AS (
    SELECT TOP 1
        Before  AS CryptoBefore,
        Amount  AS CryptoAmount,
        [After] AS CryptoAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
)
SELECT 
    t.Id,
    t.TxId,
    t.CustomerId,
    t.CustomerWalletId,
    t.TxDate,
    t.TxType,
    t.TxSubType,
    CASE WHEN t.rn = 1 THEN f.FiatBefore END AS Before,
    CASE WHEN t.rn = 1 THEN f.FiatAmount END AS Amount,
    CASE WHEN t.rn = 1 THEN f.FiatAfter  END AS [After],
    CASE WHEN t.rn = 1 THEN c.CryptoBefore END AS ToValueBefore,
    CASE WHEN t.rn = 1 THEN c.CryptoAmount END AS ToValue,
    CASE WHEN t.rn = 1 THEN c.CryptoAfter  END AS ToValueAfter
FROM OrderedTx t
CROSS JOIN FiatRow f
CROSS JOIN CryptoRow c
ORDER BY t.Id;

--------------------------------------------------------------->>update(Buy Update Query)---------->>>Comment the TxId
;WITH OrderedTx AS (
    SELECT *,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType = 'Buy'
      AND State = 'Approved'
     -- AND TxId = 'B8DE4C3D2806BC22'
),
FiatRow AS (
    SELECT TOP 1
        Before  AS FiatBefore,
        Amount  AS FiatAmount,
        [After] AS FiatAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
),
CryptoRow AS (
    SELECT TOP 1
        Before  AS CryptoBefore,
        Amount  AS CryptoAmount,
        [After] AS CryptoAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
)
UPDATE t
SET
    -- Fiat values
    t.Before  = f.FiatBefore,
    t.Amount  = f.FiatAmount,
    t.[After] = f.FiatAfter,
    -- Crypto values
    t.ToValueBefore = c.CryptoBefore,
    t.ToValue       = c.CryptoAmount,
    t.ToValueAfter  = c.CryptoAfter
FROM Finance.[Transaction] t
INNER JOIN OrderedTx ot
    ON t.Id = ot.Id
CROSS JOIN FiatRow f
CROSS JOIN CryptoRow c
WHERE ot.rn = 1;

----------------------------->>>Paybase
-------------------------------------------->>>>>SELL(Select Query To check the data Purpose)
 
WITH OrderedTx AS (
    SELECT 
        *,
        ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType IN ('Buy','Sell')
      AND State = 'Approved'
     -- AND TxId = 'S8DE15320A3760B8'
),
FirstCrypto AS (
    SELECT TOP 1
        Before AS FirstBefore,
        Amount AS FirstAmount,
        [After] AS FirstAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
),
FirstFiat AS (
    SELECT TOP 1
        Before AS FirstToValueBefore,
        Amount AS FirstToValue,
        [After] AS FirstToValueAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
)
SELECT 
    t.Id,
    t.TxId,
    t.CustomerId,
    t.CustomerWalletId,
    t.TxDate,
    t.TxType,
    t.TxSubType,
    CASE 
        WHEN t.TxSubType = 'Fiat' THEN f.FirstBefore 
        ELSE NULL 
    END AS Before,
    CASE 
        WHEN t.TxSubType = 'Fiat' THEN f.FirstAmount 
        ELSE NULL 
    END AS Amount,
    CASE 
        WHEN t.TxSubType = 'Fiat' THEN f.FirstAfter 
        ELSE NULL 
    END AS [After],
    CASE WHEN t.TxSubType = 'Fiat' THEN ff.FirstToValueBefore ELSE NULL END AS ToValueBefore,
    CASE WHEN t.TxSubType = 'Fiat' THEN ff.FirstToValue ELSE NULL END AS ToValue,
    CASE WHEN t.TxSubType = 'Fiat' THEN ff.FirstToValueAfter ELSE NULL END AS ToValueAfter
FROM OrderedTx t
CROSS JOIN FirstCrypto f
CROSS JOIN FirstFiat ff
ORDER BY t.Id;

------------------------------------------------------->>>>SELL(Update Query)Comment the TxID
 
;WITH OrderedTx AS (
    SELECT *,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType = 'Sell'
      AND State = 'Approved'
     -- AND TxId = 'S8DE4CEF60E654F1'
),
CryptoVals AS (
    SELECT TOP 1
        Before  AS CryptoBefore,
        Amount  AS CryptoAmount,
        [After] AS CryptoAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
),
FiatVals AS (
    SELECT TOP 1
        Before  AS FiatBefore,
        Amount  AS FiatAmount,
        [After] AS FiatAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
)
UPDATE t
SET
    -- Crypto values → main columns
    t.Before        = c.CryptoBefore,
    t.Amount        = c.CryptoAmount,
    t.[After]       = c.CryptoAfter,
 
    -- Fiat values → ToValue columns
    t.ToValueBefore = f.FiatBefore,
    t.ToValue       = f.FiatAmount,
    t.ToValueAfter  = f.FiatAfter
FROM Finance.[Transaction] t
JOIN OrderedTx ot ON t.Id = ot.Id
CROSS JOIN CryptoVals c
CROSS JOIN FiatVals f
WHERE ot.TxSubType = 'Fiat';--

-------------------------------------------------------------------Fastxe and Rapidz (Buy sell ) Migration -------------------------------------------------------------


----------------------------------------------------->>>FastXe(Buy)
------------------------------------------------>>>Select Query for testing purpose
WITH OrderedTx AS (
    SELECT *,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType = 'Buy'
      AND State = 'Approved'
      --AND TxId = 'B8DE453597C4FF4F'
),
FiatRow AS (
    SELECT TOP 1
        Before  AS FiatBefore,
        Amount  AS FiatAmount,
        [After] AS FiatAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
),
CryptoRow AS (
    SELECT TOP 1
        Before  AS CryptoBefore,
        Amount  AS CryptoAmount,
        [After] AS CryptoAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
)
SELECT 
    t.Id,
    t.TxId,
    t.CustomerId,
    t.CustomerWalletId,
    t.TxDate,
    t.TxType,
    t.TxSubType,
    t.Volume,
    t.txwallet,
    t.Txwith,
 
    -- Fiat values
    CASE WHEN t.rn = 1 THEN f.FiatBefore END AS Before,
    CASE WHEN t.rn = 1 THEN f.FiatAmount END AS Amount,
    CASE WHEN t.rn = 1 THEN f.FiatAfter  END AS [After],
 
    -- ToValue mapping
    CASE WHEN t.rn = 1 THEN c.CryptoBefore END AS ToValueBefore,
    CASE WHEN t.rn = 1 THEN f.FiatAmount  END AS ToValue,      
    CASE WHEN t.rn = 1 THEN c.CryptoAfter  END AS ToValueAfter
 
FROM OrderedTx t
CROSS JOIN FiatRow f
CROSS JOIN CryptoRow c
ORDER BY t.Id;
 
---------------------------------------------------------------->>>>Update Query
WITH OrderedTx AS (
    SELECT *,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType = 'Buy'
      AND State = 'Approved'
      ---AND TxId = 'B8DE453597C4FF4F'
),
FiatRow AS (
    SELECT TOP 1
        Before  AS FiatBefore,
        Amount  AS FiatAmount,
        [After] AS FiatAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
),
CryptoRow AS (
    SELECT TOP 1
        Before  AS CryptoBefore,
        Amount  AS CryptoAmount,
        [After] AS CryptoAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
)
UPDATE t
SET
    -- Fiat values
    t.Before  = f.FiatBefore,
    t.Amount  = f.FiatAmount,
    t.[After] = f.FiatAfter,
 
    -- ToValue mapping
    t.ToValueBefore = c.CryptoBefore,
    t.ToValue       = f.FiatAmount,
    t.ToValueAfter  = c.CryptoAfter
FROM Finance.[Transaction] t
JOIN OrderedTx ot ON t.Id = ot.Id
CROSS JOIN FiatRow f
CROSS JOIN CryptoRow c
WHERE ot.rn = 1;

----------------------------------------------->>>>>SELL(Select query fot testing purpose)
 
WITH OrderedTx AS (
    SELECT 
        *,
        ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType IN ('Buy','Sell')
      AND State = 'Approved'
      ---AND TxId = 'S8DE15320A3760B8'
),
FirstCrypto AS (
    SELECT TOP 1
        Before AS FirstBefore,
        Amount AS FirstAmount,
        [After] AS FirstAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
),
FirstFiat AS (
    SELECT TOP 1
        Before AS FirstToValueBefore,
        Amount AS FirstToValue,
        [After] AS FirstToValueAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
)
SELECT 
    t.Id,
    t.TxId,
    t.CustomerId,
    t.CustomerWalletId,
    t.TxDate,
    t.TxType,
    t.TxSubType,
    CASE 
        WHEN t.TxSubType = 'Fiat' THEN f.FirstBefore 
        ELSE NULL 
    END AS Before,
    CASE 
        WHEN t.TxSubType = 'Fiat' THEN f.FirstAmount 
        ELSE NULL 
    END AS Amount,
    CASE 
        WHEN t.TxSubType = 'Fiat' THEN f.FirstAfter 
        ELSE NULL 
    END AS [After],
    CASE WHEN t.TxSubType = 'Fiat' THEN ff.FirstToValueBefore ELSE NULL END AS ToValueBefore,
    CASE WHEN t.TxSubType = 'Fiat' THEN ff.FirstToValue ELSE NULL END AS ToValue,
    CASE WHEN t.TxSubType = 'Fiat' THEN ff.FirstToValueAfter ELSE NULL END AS ToValueAfter
FROM OrderedTx t
CROSS JOIN FirstCrypto f
CROSS JOIN FirstFiat ff
ORDER BY t.Id;
 
------------------------------------------------------------------------>>>>>>>Update Query
;WITH OrderedTx AS (
    SELECT *,
           ROW_NUMBER() OVER (ORDER BY Id) AS rn
    FROM Finance.[Transaction]
    WHERE TxType = 'Sell'
      AND State = 'Approved'
      ---AND TxId = 'S8DE4CEF60E654F1'
),
CryptoVals AS (
    SELECT TOP 1
        Before  AS CryptoBefore,
        Amount  AS CryptoAmount,
        [After] AS CryptoAfter
    FROM OrderedTx
    WHERE TxSubType = 'Crypto'
    ORDER BY Id
),
FiatVals AS (
    SELECT TOP 1
        Before  AS FiatBefore,
        Amount  AS FiatAmount,
        [After] AS FiatAfter
    FROM OrderedTx
    WHERE TxSubType = 'Fiat'
    ORDER BY Id
)
UPDATE t
SET
    -- Crypto values → main columns
    t.Before        = c.CryptoBefore,
    t.Amount        = c.CryptoAmount,
    t.[After]       = c.CryptoAfter,
 
    -- Fiat values → ToValue columns
    t.ToValueBefore = f.FiatBefore,
    t.ToValue       = f.FiatAmount,
    t.ToValueAfter  = f.FiatAfter
FROM Finance.[Transaction] t
JOIN OrderedTx ot ON t.Id = ot.Id
CROSS JOIN CryptoVals c
CROSS JOIN FiatVals f
WHERE ot.TxSubType = 'Fiat';