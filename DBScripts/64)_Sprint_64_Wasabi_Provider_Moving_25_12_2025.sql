IF NOT EXISTS (
    SELECT CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) AS TABLENAME
    FROM INFORMATION_SCHEMA.TABLES
    WHERE CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) = 'Cards.ActivationCodes'
)
BEGIN
    CREATE TABLE [Cards].[ActivationCodes](
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [CardNo] NVARCHAR(100) NULL,
        [TradeNo] NVARCHAR(100) NULL,
        [Values] NVARCHAR(1000) NULL,
        [Type] NVARCHAR(100) NULL,

        [TransactionTime] DATETIME2(7) NULL,
        [ExpirationTime] NVARCHAR(256) NULL,

        [CreatedDate] DATETIME2(7) NOT NULL,
        [CreatedBy] UNIQUEIDENTIFIER NULL,
        [ModifiedDate] DATETIME2(7) NULL,
        [ModifiedBy] UNIQUEIDENTIFIER NULL,

        CONSTRAINT [PK_ActivationCodes_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    )

    CREATE NONCLUSTERED INDEX [IX_ActivationCodes_cardNo_tradeNo_type]   ON [Cards].[ActivationCodes] ([cardNo], [tradeNo], [type])
END
GO


-------------------------------------------------------------------------------------------------

IF NOT EXISTS (
    SELECT CONCAT(TABLE_SCHEMA, '.', TABLE_NAME)
    FROM INFORMATION_SCHEMA.TABLES
    WHERE CONCAT(TABLE_SCHEMA, '.', TABLE_NAME) = 'Finance.MerchantTransactions'
)
BEGIN
    CREATE TABLE [Finance].[MerchantTransactions] (
        [Id] UNIQUEIDENTIFIER NOT NULL,
        [TxId] NVARCHAR(100) NULL,
        [TxRef] NVARCHAR(100) NULL,
		[TxTradeNo] NVARCHAR(100) NULL,
        [TxSource] NVARCHAR(100) NULL,
        [TxType] NVARCHAR(100) NULL,
        [TxSubType] NVARCHAR(100) NULL,
        [Currency] NVARCHAR(100) NULL,
        [Network] NVARCHAR(100) NULL,
        [BalanceBefore] DECIMAL(32, 8) NULL,
        [BalanceAfter] DECIMAL(32, 8) NULL,
		[State] NVARCHAR(100) NULL,
        [Status] INT NULL,
        [Remarks] NVARCHAR(1000) NULL,
        [Provider] NVARCHAR(100) NULL,
        [CreatedDate] DATETIME2(7) NOT NULL,
        [CreatedBy] NVARCHAR(100) NULL,
        [ModifiedDate] DATETIME2(7) NULL,
        [ModifiedBy] NVARCHAR(100) NULL,

        CONSTRAINT [PK_MerchantTransactions_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END
GO


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in('[Version]') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN 
ALTER TABLE Master.Products add [Version] NVARCHAR(50)
END 
GO

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in('CardHolderModel') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN 
ALTER TABLE Master.Products add CardHolderModel NVARCHAR(50)
END 
GO

--->>> For TownCode need to do Migration 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in('TownCode') AND Object_ID = Object_ID(N'Common.Towns'))
BEGIN 
ALTER TABLE Common.Towns add TownCode NVARCHAR(50) NULL
END 
GO

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in('OriginalTransCurrency') AND Object_ID = Object_ID(N'[Finance].[Transaction]'))
BEGIN 
ALTER TABLE [Finance].[Transaction] add OriginalTransCurrency NVARCHAR(50) NULL
END 
GO

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in('OriginalTransAmount') AND Object_ID = Object_ID(N'[Finance].[Transaction]'))
BEGIN 
ALTER TABLE [Finance].[Transaction] add OriginalTransAmount DECIMAL(36,18) NULL
END 
GO


SELECT * FROM Master.ProviderKeys

	IF NOT EXISTS (
    SELECT 1
    FROM Master.ProviderKeys
    WHERE Provider = 'Wasabi'
)
BEGIN
INSERT INTO Master.ProviderKeys
VALUES
(NEWID(),'-----BEGIN PUBLIC KEY-----
    MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCyyPUFA1Zu2GFS2DdPL6xP5bGmPG9dFMSXpDy3GykW/lL4VR24UsjKs5h6g8OfSOuOze3yC4jWE/IBW5/L9xM9kGvFQK/S1zr44hMnDn+7S5MSi+jnZDRIrCRQJTqkwfpy39h2cQ4xlHKfbEjkkeo5ZQ0VFgRHYPr7b10l+3j8gwIDAQAB
    -----END PUBLIC KEY-----','-----BEGIN PRIVATE KEY-----
    MIICdgIBADANBgkqhkiG9w0BAQEFAASCAmAwggJcAgEAAoGBAJQmoPM33LuH9TVbVQ78s6I2ua9EX2XNwYVtoFeXebqiffQ4h9Kz7KN/RdlfwIh5Wtjf/qRzStXMlCjYTc8K2jFmVZN9EbU9n/H17pWqghH9NeCKJI1ztAW7RNm0qLO8Gp99ZO2eehAQCfpK+XzlkjROzbaiqTE6/PZgzd9b/zrjAgMBAAECgYBhYg70MSkoIBN/8jw0MMnHfB+MZO4sVha6JTh7uzcqBjuy+CHXz6tiQXvhij5dtx+PZZXV9W8goGxXeO+Ug/at9jHtBy8zRlWfmuwIXyrMXe9dy2idQtWA3htKbYXg3Lz6DoOoZLGVwmLNjRfzLWNeQ1HRZrrqT0uVx9oiRSQBQQJBANxYls7kvh3XNZDti8IxM7Y+qyyb17JRadq7/XkYlouwR/nl390nLPR8lHHmF+LQEBjgqdw2xtynQ+Ma4bIYNmECQQCsH36E2YLWNbMCC2mlpSqZZw+mMoVZuvb9q4s8jbR6NIuDoPTmuHLsiAg2I656DV7akgLpx5KCYg0neptm0i/DAkBdfrl+0FBbGRYBiMnkfDwU+EJpizba0vC3f0zuNSCr5QClaIS0sgrBMptKOPeppd8uryVj61o2BkMn+iAKEXwBAkBBNFEejLPG6GLe5GnqSW6g3G0OPddMjcphgKnnj5sOLHeprsD34moO9t19fPjs3cHQNT4LSAJViEWJbiYOxpM3AkEArA/JjeGq0mnjHABRzcEwOhJK/W1Xk1yTznEwt94KvzGu13xHJ9b4SLG2xPdBwHdCx7THwtDOtAL6L/FiarEAsQ==
    -----END PRIVATE KEY-----','f6854e7d-1d8b-4dcd-8c53-a2b42240f9ad-16dd5482-faf6-4926-9a1d-617558f2e57d','',1,'System','System',GETDATE(),'Wasabi')


END





IF NOT EXISTS (SELECT 1 FROM [Master].[Products]  WHERE [Provider] = 'Wasabi' and Type='CARDS' and [CardType]='Virtual')
BEGIN
INSERT [Master].[Products] ([Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId], [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms], [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations], [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements], [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress], [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard], [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber], [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country], [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate], [ModifiedDate], [UserCreated], [ModifiedBy], [State], [Status], [RecOrder], [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork], [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId], [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields], [SharedFeatures], [SupportedActions], [IsDefaultCard],[SharedToken], [ManagedType], [NoteType], [DashBoardProvider], [Version], [CardHolderModel]) 

VALUES (NEWID(), N'CARDS', N'Wasabi', N'FastXE Wasabi Virtual Card', N'USD', N'SWIFT', NULL, N'Fiat', N'https://rapidzstoragespacetst.blob.core.windows.net/rapidztstcontainer/rapidznewlogo_638997573810606298.jpg', N'Virtual', N'111028', N'633', N'Amazon, Alipay, Shopee,ApplePay', N'#000', N'VISA', N'Debit', N'Within 24 hours', N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":true},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsFreezEnable","IsEnabled":true}]', N'<p><strong>Important Information for Card Applicants</strong></p><p>If you are applying for this card, please review the following requirements carefully before submission:</p><h3><br></h3><h3><strong>Card Application Rules</strong></h3><ul><li>Only <strong>passports</strong> are accepted as valid identification (ID cards are not accepted).</li></ul><h3><br></h3><h3><strong>Card KYC Requirements</strong></h3><ul><li>Documents details must be <strong>clear, complete, and intact</strong>.</li><li>A handheld photo must be provided with your <strong>full face visible, in colour</strong>.</li><li>Passport must be <strong>valid</strong> and not close to expiry.</li><li>All application information must <strong>match the documents</strong> details.</li><li>Additional required details:</li><li class="ql-indent-1">Occupation</li><li class="ql-indent-1">Annual Salary</li><li class="ql-indent-1">Purpose of Account</li><li class="ql-indent-1">Expected Monthly Transaction Volume</li><li class="ql-indent-1">Passport Issue Date</li></ul><h3><br></h3><h3><strong>Review &amp; Approval Process</strong></h3><ul><li>The bank will review your application within <strong>24–48 hours</strong> of submission.</li><li>You will receive a <strong>notification once your application is approved</strong>.</li></ul>', N'UserVault', 1, N'FullName,Comms,FullAddress,Passport,FinancialProfile,IpAddress,IssueDate', N'FullName,Comms,FullAddress,Passport,FinancialProfile,IpAddress,IssueDate', 1, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, NULL, CAST0, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, N'Cards', NULL, GetUTCDATE(), GetUTCDATE(), NULL, NULL, N'Active', 1, 5, N'personal,business', N'USDT', NULL, N'FastXE virtual Card', NULL, N'Free,Basic,Premium,VIP', NULL, NULL, NULL, NULL, NULL, NULL, N'{"IsAllowDecimalValue":true,"IsCardAssignedValue":true,"WalletType":"TopUp"}', NULL, N'CARDS', NULL, NULL, NULL, NULL, N'WASABI', 'b2b', 'B2B')
END



IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'USD/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'FastXE Wasabi Virtual Card'))
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'FastXE Wasabi Virtual Card'),
        'Wasabi', 
        'USDT', 
        'USD/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Cards MerchantBalance' AND AppName = 'Cards')
BEGIN
INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
VALUES
(NEWID(),'Cards MerchantBalance','Insufficient merchant balance','<!DOCTYPE html>
<html>
  <head>
    <meta charset="UTF-8" />
    <title>{{EmailTitle}}</title>
  </head>
  <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
      <tr>
        <td align="center">
          <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px;                         overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);">
            <!-- Header -->
            <tr>
              <td style="padding:20px; text-align:center;">
                <img src="{{CompanyLogo}}" alt="{{CompanyName}}" style="margin:auto; display:block; width:120px; border:none;">
              </td>
            </tr>
            <!-- Body -->
            <tr>
              <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                <p>Dear Team,</p>
                <p> A transaction could not be processed due to <strong>insufficient merchant balance</strong>. </p>
                <p style="margin-top:15px;">
                  <strong>Provider:</strong> {{ProviderName}}
                </p>
                <table width="100%" cellpadding="8" cellspacing="0" style="border-collapse:collapse; margin:20px 0;">
                  <tr style="background:#f9f9f9;">
                    <td style="border:1px solid #ddd;">
                      <strong>Transaction Amount</strong>
                    </td>
                    <td style="border:1px solid #ddd;"> {{TransactionAmount}} </td>
                  </tr>
                  <tr>
                    <td style="border:1px solid #ddd;">
                      <strong>Available Merchant Balance</strong>
                    </td>
                    <td style="border:1px solid #ddd; color:#d9534f;">
                      <strong>{{AvailableBalance}}</strong>
                    </td>
                  </tr>
                </table>
                <p> Please ensure sufficient balance is maintained to avoid transaction interruptions. </p>
                <p style="margin-top:30px;"> Warm regards, <br />
                  <strong>{{CompanyName}}</strong>
                </p>
              </td>
            </tr>
            <!-- Footer -->
            <tr>
              <td style="background:#f0f0f0; padding:15px;                          text-align:center; color:#777; font-size:12px;"> © {{CurrentYear}} {{CompanyName}}. All rights reserved. </td>
            </tr>
          </table>
        </td>
      </tr>
    </table>
  </body>
</html>',1,'Cards','Cards','ApplyCardTopUp',NULL,'ApplyCardTopUp','Approved')
END
GO


IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'CardsMerchantBalance')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'CardsMerchantBalance','{"Balance":20.00}',GETDATE(),'System',1)
END
GO


