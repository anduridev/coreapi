IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'RainCode') AND Object_ID = Object_ID(N'Common.Occupations'))
BEGIN
alter table Common.Occupations add RainCode nvarchar(20) null
end
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'RainName') AND Object_ID = Object_ID(N'Common.Occupations'))
BEGIN
alter table Common.Occupations add RainName nvarchar(150) null
end


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'productId') AND Object_ID = Object_ID(N'Member.ProviderCustomers'))
BEGIN
alter table Member.ProviderCustomers add productId uniqueidentifier  null
end
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'Dailylimit') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add Dailylimit Decimal(36,18)  null
end
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'chainId') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add chainId nvarchar(50)  null
end

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'RainDepositAddress') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add RainDepositAddress nvarchar(256)  null
end

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'ManagedType') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
alter table Master.Products add ManagedType nvarchar(50)  null
end

IF NOT EXISTS (SELECT 1 FROM [Security].[RolePermission] rp JOIN [Security].[Role] r ON rp.RoleId = r.Id
    WHERE r.Role = 'Affiliate' AND rp.Permissionkey = 'Customer_Rewards')
BEGIN
Insert into [Security].[RolePermission](Id,RoleId,AppName,FeatureName,ScreenName,IsEnabled,Permissions,Status,CreatedDate,CreatedBy,RecOrder,Permissionkey)
values(NEWID(),(select id from Security.Role where role='Affiliate'),'Customer','Rewards','Rewards',1,'{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[{"name":"Home","isEnabled":true,"icon":""},{"name":"Quests","isEnabled":true,"icon":""},{"name":"Rewards","isEnabled":true,"icon":""}]}',1,GETDATE(),'System',51,'Customer_Rewards')
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'IndustryCodes')
BEGIN
CREATE TABLE [Common].[IndustryCodes]
(
[Id]            uniqueidentifier       NOT NULL,
[ProductId]     uniqueidentifier           NULL,
[Name]          nvarchar(150)              NULL,
[Code]          nvarchar(20)               NULL,
[Status]        int                    NOT NULL,
CONSTRAINT [PK_IndustryCodes] PRIMARY KEY CLUSTERED ([Id] ASC));
END
GO

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'Frequency') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add Frequency Nvarchar(50)  null
end

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'NoteType' AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
    ALTER TABLE Master.Products ADD NoteType NVARCHAR(100) NULL;
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'CompanyId') AND Object_ID = Object_ID(N'Member.ProviderCustomers'))
BEGIN
alter table Member.ProviderCustomers add CompanyId nvarchar(100)  null
end

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'SharedToken') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
alter table Master.Products add SharedToken nvarchar(20) null
End

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'CardsReferenceId') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add CardsReferenceId nvarchar(100) null
End


UPDATE Master.Products SET KycRequirements='[{"AccountType":"Personal","requirements":"FullName,Comms,FullAddress,IdTypes,FinancialProfile,IpAddress,IssueDate,Face"},{"AccountType":"Business","requirements":"Companyinforamtion,CompanyDocuments,CompanyAddress,Personalinformation,PersonalInformationAddress,ubo,Representatives,UBOIdentification,UBOSelfie,UBOAddress"}]' WHERE Type='cards'


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Country') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
alter table kyc.CustomerIdTypes  add Country Nvarchar(256) 
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'ProductId' AND Object_ID = Object_ID(N'[Common].[Occupations]'))
BEGIN
    ALTER TABLE [Common].[Occupations] ADD [ProductId] UNIQUEIDENTIFIER NULL;
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Description') AND Object_ID = Object_ID(N'Kyc.companyInformation'))
BEGIN
alter table Kyc.companyInformation add Description Nvarchar(max) 
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Line1') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
alter table kyc.CustomerIdTypes  add Line1 Nvarchar(256) 
END


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Line2') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
alter table kyc.CustomerIdTypes  add Line2 Nvarchar(256) 
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'City') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
alter table kyc.CustomerIdTypes  add City Nvarchar(100) 
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'State') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
alter table kyc.CustomerIdTypes  add State Nvarchar(100) 
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'PostalCode') AND Object_ID = Object_ID(N'kyc.CustomerIdTypes'))
BEGIN
alter table kyc.CustomerIdTypes  add PostalCode Nvarchar(50) 
END

IF NOT EXISTS (
    SELECT 1 
    FROM Master.Products 
    WHERE Id = 'BA2E4510-6536-46D0-846F-C2D151DCC135' 
)
BEGIN
    UPDATE Master.Products
    set Note ='[{"displayType":"checkbox","isRequired":true,"title":"<label>I accept the <a href=''#'' target=''_blank'' data-action=''E_SIGN_CONSENT''>E-Sign Consent</a>.</label>"},{"displayType":"checkbox","isRequired":true,"title":"<label>I accept the Artha Tech / Artha Money <a href=''#'' target=''_blank'' data-action=''CARD_TERMS''>Card Terms</a>, and the Artha Tech / Artha Money <a href=''#'' target=''_blank'' data-action=''PRIVACY_POLICY''>Privacy Policy</a>.</label>"},{"displayType":"checkbox","isRequired":true,"title":"<label>I certify that the information I have provided is accurate and that I will abide by all the rules and requirements related to my Artha Tech / Artha Money Spend Card.</label>"},{"displayType":"checkbox","isRequired":true,"title":"<label>I acknowledge that applying for the Artha Tech / Artha Money Spend Card does not constitute unauthorized solicitation.</label>"}]' 
    WHERE Id = 'BA2E4510-6536-46D0-846F-C2D151DCC135';
END

IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Member' 
      AND TABLE_NAME = 'CustomerCardsOperations' 
      AND COLUMN_NAME = 'NoteType'
)
BEGIN
    ALTER TABLE Member.CustomerCardsOperations 
    ADD NoteType NVARCHAR(30);
END;

IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_SCHEMA = 'Member' 
      AND TABLE_NAME = 'CustomerCardsOperations' 
      AND COLUMN_NAME = 'Note'
)
BEGIN
    ALTER TABLE Member.CustomerCardsOperations 
    ADD Note NVARCHAR(4000);
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsE-SignConsent')
BEGIN
  Insert into Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName)
values(NEWID(),'CardsE-SignConsent','Cards E-Sign Consent','<div class="space-y-4">
              <p class="text-subTextColor text-base font-semibold">E-Sign & Electronic Communications Notice</p>
              <p class="text-subTextColor text-base font-semibold">
                  Last updated: <span class="font-normal text-paraColor">October 17, 2024</span>
              </p>
              
              <p class="text-subTextColor text-base font-semibold">YOUR CONSENT TO ELECTRONIC DELIVERY ("Consent Statement")</p>
              <p class="text-paraColor text-sm">
                  You are applying for an Artha Card also referred as Artha Money. If you consent to this
                  Consent Statement for this Program, it applies even if you do not obtain (or are not
                  offered) a Artha Money Card.
              </p>
              <p class="text-paraColor text-sm">
                  Your affirmative consent to this E-sign & Electronic Communications Notice (“Consent”)
                  permits Us to provide you such Communications electronically, enables
                  you to sign and authorize Communications electronically through the use of the
                  Dashboard or API''s provided by Artha Money (the "Dashboard", "Platform" or
                  "Service"), and allows Artha Money and it''s partners to collect such e-signings. If you
                  do not consent to electronic delivery of Communications, you will not be able to use
                  the Service.
              </p>
              <p class="text-paraColor text-sm">
                  By registering for a Artha Money Account, applying for a card, or accessing
                  Artha Money Dashboard, you agree that such registration constitutes your electronic
                  signature, and you consent to us providing notices to you, your Company
                  Administrators, and Company Users, including in each case those required by law, and
                  you shall ensure that all Company Administrators and Company Users consent to
                  receiving User Notifications, electronically. You understand that this consent has the
                  same legal effect as a physical signature.
              </p>

              <p class="text-subTextColor text-base font-semibold">Duration of Consent</p>
              <p class="text-paraColor text-sm">
                  Your Consent will remain effective until: (1) you or we have terminated the Program or
                  your Card; (2) you opt-out of electronic communications. If you terminate your Card,
                  your Consent will still continue with respect to the pre-termination rights of Artha
                  Money (including rights created by your Consent to this Consent Statement). See your
                  cardholder agreement for information on how to terminate your Card.
              </p>
              
              <p class="text-subTextColor text-base font-semibold">Hardware and Software Requirements</p>
              <p class="text-paraColor text-sm">
                  To access and retain the Covered Items, you must have a computing or
                  communications device with:
              </p>
              <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                  <li>working Internet access</li>
                  <li>a Web browser that supports 128-bit encryption (we support the latest version
                  of Chrome, Firefox®, Microsoft Edge®, or Safari®)</li>
                  <li>16 MB of available memory (32 MB of RAM recommended) and</li>
                  <li>a program that can view, save and print PDF files (such as Adobe® Reader® 4.0
                  or higher).</li>
              </ul>
              
              <p class="text-subTextColor text-base font-semibold">Acknowledging Ability to Access and Consenting to Electronic Communications.</p>
              <p class="text-paraColor text-sm">
                  By confirming that you have read and agreed to these terms, you are confirming that
                  (1) you have access to a computer system that meets the requirements set forth
                  above; (2) you agree to receive Covered Items electronically; and (3) you are able to
                  access and print or store information presented to you.
              </p>
              
          </div>',1,'CardsE-SignConsent','CardsE-SignConsent','CardsE-SignConsent')
END

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsTerms')
BEGIN
 
Insert into Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName)
values(NEWID(),'CardsTerms','Cards Terms','<div class="space-y-4">
            <p class="text-subTextColor text-base font-semibold">Privacy Policy</p>
            <p class="text-subTextColor text-base font-semibold">
                Last updated: <span class="font-normal text-paraColor">January 15, 2024</span>
            </p>
            
            <p class="text-paraColor text-sm">
                [cite_start]This Privacy Policy provides a description of how Artha Money collects, uses, and shares information about you as well as your rights and choices regarding such information. [cite: 222] [cite_start]"Artha Money", "we", "our", and "us" refers to Signify Holdings, Inc., including its affiliates, successors, assigns, and subsidiaries, and "you" or "your" refers to the natural person interacting with us. [cite: 223]
            </p>
            <p class="text-paraColor text-sm">
                [cite_start]By accessing the Site or by applying for or using the Services, you represent that you have read and agree to be bound by this Privacy Policy, including consenting to our collection, use, and sharing of Personal Information. [cite: 224] [cite_start]If you do not agree, please notify us in writing, close your Artha Money Account, delete any cookies you may have on your devices, and cease all use of the Services. [cite: 225]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">1. Introduction</h3>
            <p class="text-paraColor text-sm">
                [cite_start]In general, this Privacy Policy explains: [cite: 234] [cite_start]What information we collect, how we use it, and the choices you can make about the way your information is collected and used. [cite: 235]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">2. Information We Collect</h3>
            
            <p class="text-subTextColor text-base font-semibold">A. Information you provide to us</p>
            <p class="text-paraColor text-sm">
                We collect information when you use or interact with our Services or Sites. [cite_start]This may include: [cite: 238]
            </p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                [cite_start]<li>“Personal Information” which means any information that identifies, relates to, describes, is reasonably capable of being associated with, or could be reasonably linked, directly or indirectly, with a particular consumer, device, or household. [cite: 239] [cite_start]Examples include: First name, last name, Email address, Phone number, Date of Birth, Social Security Number, driver’s license, and / or passport as needed for account creation, Shipping address. [cite: 240, 241, 242, 243, 244, 245, 246]</li>
                [cite_start]<li>“Company Information” which means any information related to, or identifying, the Company which is using the Services. [cite: 247] [cite_start]Examples include: Company name, Company address, Formation or other incorporation documents, Company jurisdiction, Company tax identification number, Company registration number, Beneficial owners, Wallet Address. [cite: 248, 249, 250, 251, 252, 253, 254, 255]</li>
            </ul>

            <p class="text-subTextColor text-base font-semibold">B. Information we collect automatically from you</p>
            <p class="text-paraColor text-sm">
                [cite_start]We or our vendors or service providers may also automatically collect information when you use the Sites or the Services to, for example, protect against fraud or to improve our products, Services, and user experience. [cite: 257] [cite_start]This information can include: Your browser type, Your device type or operating system, Your device’s location and other information sent by your device, Your device’s IP address, Your interaction with the Site or the Services, such as number of clicks, landing pages and pages viewed. [cite: 258, 259, 260, 261, 262, 263] [cite_start]We utilize session replay software to capture this information, and by using the Site or the Services you consent to our capture and use of this information. [cite: 264]
            </p>

            <p class="text-subTextColor text-base font-semibold">C. Information we collect from you with respect to your use of the Services.</p>
            <p class="text-paraColor text-sm">
                [cite_start]We may collect or have access to transactional information about your use of the Services. [cite: 266] [cite_start]This information can include: Amount, type, and size of transactions or purchase details, Date and time of transactions, Merchants where you have transacted using a Artha Money Card, Repayment history, Financial data. [cite: 268, 269, 270, 271, 272]
            </p>

            <p class="text-subTextColor text-base font-semibold">D. Tracking and Cookie Data</p>
            <p class="text-paraColor text-sm">
                [cite_start]Like many online services, we may use cookies or other tracking technologies to collect information about you. [cite: 274] [cite_start]Cookies are small pieces of data placed on your computer, phone, or similar device when you use that device to visit the Sites or use our Services. [cite: 276] [cite_start]You can decide whether to accept cookies through your internet browser’s settings. [cite: 281] [cite_start]If you do not accept cookies, however, you may not be able to use some or all portions of our Sites. [cite: 283]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">3. How We Use Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We collect and use information for business and commercial purposes in accordance with the practices described in this Privacy Policy. [cite: 291] [cite_start]Our business purposes include: [cite: 292]
            </p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                [cite_start]<li>Helping us assess your eligibility to use the Services. [cite: 293] [cite_start]Examples include verifying your identity or underwriting you for a Artha Money Account through Artha Money. [cite: 294]</li>
                [cite_start]<li>Supporting our internal business operations. [cite: 295] [cite_start]Examples include maintaining your Artha Money Account with us or improving our Services or products or building new products or services. [cite: 295]</li>
                [cite_start]<li>Contacting or communicating with you. [cite: 296] [cite_start]Examples include providing customer services to you or marketing our products and services. [cite: 296]</li>
                [cite_start]<li>Complying with our own policies and procedures. [cite: 297] [cite_start]Examples include complying with our obligations under applicable law, regulation, or other legal process or complying with our contractual or audit obligations. [cite: 297]</li>
                [cite_start]<li>Preventing and detecting potentially fraudulent or unauthorized transactions, breach of policies or terms, and threats of harm. [cite: 298]</li>
            </ul>

            <h3 class="font-bold text-lg text-subTextColor">4. Sharing Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We share information we collect, including information that identifies you, in accordance with the practices described in this Privacy Policy. [cite: 303] [cite_start]The categories of parties with whom we share information include: [cite: 304]
            </p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                [cite_start]<li>Service providers, vendors, and advisors. [cite: 305] [cite_start]This includes our Banking Partners, the Issuer, or Third Party Providers. [cite: 305]</li>
                [cite_start]<li>Our affiliates for everyday business purposes. [cite: 309]</li>
                [cite_start]<li>Our financing partners such as sources of debt or equity capital. [cite: 310]</li>
                [cite_start]<li>Issuers of your Artha Money Card. [cite: 311]</li>
                [cite_start]<li>Merchants and businesses with whom you transact or use your Artha Money Card. [cite: 312]</li>
                [cite_start]<li>Federal or state regulatory bodies, government agencies, courts, law enforcement officials, courts, or any other judicial body as required by law or to protect our legal rights. [cite: 314]</li>
            </ul>
            <p class="text-paraColor text-sm">
                [cite_start]In the event of a merger, acquisition, or other sale or transfer of any or all of our assets, your Personal Information may be transferred to a buyer or other successor of our business. [cite: 315]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">5. Aggregated or Anonymized Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We may share aggregated and/or anonymized information with any third parties at any time and without restriction to the extent such information cannot be linked back to any identifiable person. [cite: 318]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">7. Safeguarding Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We maintain reasonable safeguards designed to ensure the protection of your information from unauthorized access or use. [cite: 325] [cite_start]However, while we strive to protect your information, we cannot guarantee or warrant the security of any information you transmit to our Sites. [cite: 326] [cite_start]The safety and security of your information also depends on you. [cite: 327] [cite_start]You are responsible for keeping your password confidential. [cite: 328]
            </p>
            
            <h3 class="font-bold text-lg text-subTextColor">8. Retention of Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We will retain your Personal Information as long as permitted by our internal data retention policies, or applicable law, and as long as necessary in order to: [cite: 332] [cite_start]Provide the Services to you, [cite: 333] [cite_start]Use for any of the purposes permitted by this Privacy Policy, [cite: 334] [cite_start]To comply with any legal or regulatory requirements. [cite: 335]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">11. Company Account</h3>
            <p class="text-paraColor text-sm">
                [cite_start]The information in your Artha Money Account is governed by our agreements with the Company. [cite: 345] [cite_start]The Company Administrator is responsible for your Account and Artha Money Cards associated with the Company. [cite: 347] [cite_start]The Company Administrator has the ability to grant, restrict, suspend, or terminate your access to or use of the Artha Money Card or the Account. [cite: 348]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">14. Contact Us</h3>
            <p class="text-paraColor text-sm">
                [cite_start]If you have any questions about this Privacy Policy, our data practices, or our compliance with applicable law, please contact us: support@arthatech.net [cite: 367]
            </p>
            
            <h3 class="font-bold text-lg text-subTextColor">Additional Disclosures for Brazilian Residents</h3>
            <p class="text-paraColor text-sm">
                [cite_start]If you are a resident of Brazil, you have certain rights regarding the processing of your Personal Information under Brazilian General Data Protection Law (“LGPD”). [cite: 378] [cite_start]You have the right to withdraw consent for processing of your Personal Information. [cite: 385] [cite_start]You may exercise your data subject rights or the withdrawal of your consent for processing by emailing us at support@arthatech.net [cite: 392]
            </p>
        </div>',1,'CardsTerms','CardsTerms','CardsTerms')
END

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsPrivacyPolicy')
BEGIN
    INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName)
    VALUES (NEWID(), 'CardsPrivacyPolicy', 'Cards Privacy Policy', '<div class="space-y-4">
            <p class="text-subTextColor text-base font-semibold">Privacy Policy</p>
            <p class="text-subTextColor text-base font-semibold">
                Last updated: <span class="font-normal text-paraColor">January 15, 2024</span>
            </p>
            
            <p class="text-paraColor text-sm">
                [cite_start]This Privacy Policy provides a description of how Artha Money collects, uses, and shares information about you as well as your rights and choices regarding such information. [cite: 222] [cite_start]"Artha Money", "we", "our", and "us" refers to Signify Holdings, Inc., including its affiliates, successors, assigns, and subsidiaries, and "you" or "your" refers to the natural person interacting with us. [cite: 223]
            </p>
            <p class="text-paraColor text-sm">
                [cite_start]By accessing the Site or by applying for or using the Services, you represent that you have read and agree to be bound by this Privacy Policy, including consenting to our collection, use, and sharing of Personal Information. [cite: 224] [cite_start]If you do not agree, please notify us in writing, close your Artha Money Account, delete any cookies you may have on your devices, and cease all use of the Services. [cite: 225]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">1. Introduction</h3>
            <p class="text-paraColor text-sm">
                [cite_start]In general, this Privacy Policy explains: [cite: 234] [cite_start]What information we collect, how we use it, and the choices you can make about the way your information is collected and used. [cite: 235]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">2. Information We Collect</h3>
            
            <p class="text-subTextColor text-base font-semibold">A. Information you provide to us</p>
            <p class="text-paraColor text-sm">
                We collect information when you use or interact with our Services or Sites. [cite_start]This may include: [cite: 238]
            </p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                [cite_start]<li>“Personal Information” which means any information that identifies, relates to, describes, is reasonably capable of being associated with, or could be reasonably linked, directly or indirectly, with a particular consumer, device, or household. [cite: 239] [cite_start]Examples include: First name, last name, Email address, Phone number, Date of Birth, Social Security Number, driver’s license, and / or passport as needed for account creation, Shipping address. [cite: 240, 241, 242, 243, 244, 245, 246]</li>
                [cite_start]<li>“Company Information” which means any information related to, or identifying, the Company which is using the Services. [cite: 247] [cite_start]Examples include: Company name, Company address, Formation or other incorporation documents, Company jurisdiction, Company tax identification number, Company registration number, Beneficial owners, Wallet Address. [cite: 248, 249, 250, 251, 252, 253, 254, 255]</li>
            </ul>

            <p class="text-subTextColor text-base font-semibold">B. Information we collect automatically from you</p>
            <p class="text-paraColor text-sm">
                [cite_start]We or our vendors or service providers may also automatically collect information when you use the Sites or the Services to, for example, protect against fraud or to improve our products, Services, and user experience. [cite: 257] [cite_start]This information can include: Your browser type, Your device type or operating system, Your device’s location and other information sent by your device, Your device’s IP address, Your interaction with the Site or the Services, such as number of clicks, landing pages and pages viewed. [cite: 258, 259, 260, 261, 262, 263] [cite_start]We utilize session replay software to capture this information, and by using the Site or the Services you consent to our capture and use of this information. [cite: 264]
            </p>

            <p class="text-subTextColor text-base font-semibold">C. Information we collect from you with respect to your use of the Services.</p>
            <p class="text-paraColor text-sm">
                [cite_start]We may collect or have access to transactional information about your use of the Services. [cite: 266] [cite_start]This information can include: Amount, type, and size of transactions or purchase details, Date and time of transactions, Merchants where you have transacted using a Artha Money Card, Repayment history, Financial data. [cite: 268, 269, 270, 271, 272]
            </p>

            <p class="text-subTextColor text-base font-semibold">D. Tracking and Cookie Data</p>
            <p class="text-paraColor text-sm">
                [cite_start]Like many online services, we may use cookies or other tracking technologies to collect information about you. [cite: 274] [cite_start]Cookies are small pieces of data placed on your computer, phone, or similar device when you use that device to visit the Sites or use our Services. [cite: 276] [cite_start]You can decide whether to accept cookies through your internet browser’s settings. [cite: 281] [cite_start]If you do not accept cookies, however, you may not be able to use some or all portions of our Sites. [cite: 283]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">3. How We Use Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We collect and use information for business and commercial purposes in accordance with the practices described in this Privacy Policy. [cite: 291] [cite_start]Our business purposes include: [cite: 292]
            </p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                [cite_start]<li>Helping us assess your eligibility to use the Services. [cite: 293] [cite_start]Examples include verifying your identity or underwriting you for a Artha Money Account through Artha Money. [cite: 294]</li>
                [cite_start]<li>Supporting our internal business operations. [cite: 295] [cite_start]Examples include maintaining your Artha Money Account with us or improving our Services or products or building new products or services. [cite: 295]</li>
                [cite_start]<li>Contacting or communicating with you. [cite: 296] [cite_start]Examples include providing customer services to you or marketing our products and services. [cite: 296]</li>
                [cite_start]<li>Complying with our own policies and procedures. [cite: 297] [cite_start]Examples include complying with our obligations under applicable law, regulation, or other legal process or complying with our contractual or audit obligations. [cite: 297]</li>
                [cite_start]<li>Preventing and detecting potentially fraudulent or unauthorized transactions, breach of policies or terms, and threats of harm. [cite: 298]</li>
            </ul>

            <h3 class="font-bold text-lg text-subTextColor">4. Sharing Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We share information we collect, including information that identifies you, in accordance with the practices described in this Privacy Policy. [cite: 303] [cite_start]The categories of parties with whom we share information include: [cite: 304]
            </p>
            <ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                [cite_start]<li>Service providers, vendors, and advisors. [cite: 305] [cite_start]This includes our Banking Partners, the Issuer, or Third Party Providers. [cite: 305]</li>
                [cite_start]<li>Our affiliates for everyday business purposes. [cite: 309]</li>
                [cite_start]<li>Our financing partners such as sources of debt or equity capital. [cite: 310]</li>
                [cite_start]<li>Issuers of your Artha Money Card. [cite: 311]</li>
                [cite_start]<li>Merchants and businesses with whom you transact or use your Artha Money Card. [cite: 312]</li>
                [cite_start]<li>Federal or state regulatory bodies, government agencies, courts, law enforcement officials, courts, or any other judicial body as required by law or to protect our legal rights. [cite: 314]</li>
            </ul>
            <p class="text-paraColor text-sm">
                [cite_start]In the event of a merger, acquisition, or other sale or transfer of any or all of our assets, your Personal Information may be transferred to a buyer or other successor of our business. [cite: 315]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">5. Aggregated or Anonymized Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We may share aggregated and/or anonymized information with any third parties at any time and without restriction to the extent such information cannot be linked back to any identifiable person. [cite: 318]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">7. Safeguarding Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We maintain reasonable safeguards designed to ensure the protection of your information from unauthorized access or use. [cite: 325] [cite_start]However, while we strive to protect your information, we cannot guarantee or warrant the security of any information you transmit to our Sites. [cite: 326] [cite_start]The safety and security of your information also depends on you. [cite: 327] [cite_start]You are responsible for keeping your password confidential. [cite: 328]
            </p>
            
            <h3 class="font-bold text-lg text-subTextColor">8. Retention of Information</h3>
            <p class="text-paraColor text-sm">
                [cite_start]We will retain your Personal Information as long as permitted by our internal data retention policies, or applicable law, and as long as necessary in order to: [cite: 332] [cite_start]Provide the Services to you, [cite: 333] [cite_start]Use for any of the purposes permitted by this Privacy Policy, [cite: 334] [cite_start]To comply with any legal or regulatory requirements. [cite: 335]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">11. Company Account</h3>
            <p class="text-paraColor text-sm">
                [cite_start]The information in your Artha Money Account is governed by our agreements with the Company. [cite: 345] [cite_start]The Company Administrator is responsible for your Account and Artha Money Cards associated with the Company. [cite: 347] [cite_start]The Company Administrator has the ability to grant, restrict, suspend, or terminate your access to or use of the Artha Money Card or the Account. [cite: 348]
            </p>

            <h3 class="font-bold text-lg text-subTextColor">14. Contact Us</h3>
            <p class="text-paraColor text-sm">
                [cite_start]If you have any questions about this Privacy Policy, our data practices, or our compliance with applicable law, please contact us: support@arthatech.net [cite: 367]
            </p>
            
            <h3 class="font-bold text-lg text-subTextColor">Additional Disclosures for Brazilian Residents</h3>
            <p class="text-paraColor text-sm">
                [cite_start]If you are a resident of Brazil, you have certain rights regarding the processing of your Personal Information under Brazilian General Data Protection Law (“LGPD”). [cite: 378] [cite_start]You have the right to withdraw consent for processing of your Personal Information. [cite: 385] [cite_start]You may exercise your data subject rights or the withdrawal of your consent for processing by emailing us at support@arthatech.net [cite: 392]
            </p>
        </div>', 1, 'CardsPrivacyPolicy', 'CardsPrivacyPolicy', 'CardsPrivacyPolicy');
END


IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'ArthaPayConfiguration') 
BEGIN
    UPDATE Common.TenantConfigurations SET ValueorJson='[{"Name":"DarkThemeLogo","Url":"https://arthaonestorageprd.blob.core.windows.net/images/Artha-money-logo-DARKtheme.svg"},{"Name":"LightThemeLogo","Url":"https://arthaonestorageprd.blob.core.windows.net/images/Artha-money-logo-lighttheme.svg"},{"Name":"DocumentFavicon","Url":"https://arthaonestorageprd.blob.core.windows.net/images/Artha-money-logo-favicon-DARKtheme.svg"}]' 
    WHERE Name='ArthaPayConfiguration';
END

IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'kyc' AND TABLE_NAME = 'CompanyInformation')
BEGIN
    ALTER TABLE kyc.CompanyInformation ALTER COLUMN Industry NVARCHAR(516);
END




IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'CardConcerns')
BEGIN 
CREATE TABLE Member.CardConcerns
(
    ID UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    CardId UNIQUEIDENTIFIER NOT NULL,
    CustomerId UNIQUEIDENTIFIER NOT NULL,
    Note NVARCHAR(MAX) NULL,
    NoteType NVARCHAR(100) NULL,
    CreateDate DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
     CreatedBy NVARCHAR(100) NULL,
     ModifiedDate DATETIME2  NULL ,
     ModifiedBy NVARCHAR(100) NULL,
)
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'BusinessNote') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
    ALTER TABLE Master.Products add   BusinessNote NVARCHAR(4000);
END

IF  EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Industry') AND Object_ID = Object_ID(N'kyc.CompanyInformation'))
BEGIN
alter table  kyc.CompanyInformation  alter column Industry nvarchar(516)
END

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Cards' AND ScreenName = 'Applycard' AND Code = 'COMPANYTYPE')
BEGIN
INSERT INTO Common.JsonList(Id,ModuleName,ScreenName,Code,Name, JsonData,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,Status)
VALUES(NEWID(),'Cards','Applycard','COMPANYTYPE','Company Types Lookup','{"Type":[{"Name":"LLC","Code":"LLC","Recorder":1},{"Name":"SCorp","Code":"S_CORP","Recorder":1},{"Name":"C Corp","Code":"C_CORP","Recorder":1},{"Name":"Partnership","Code":"PARTNERSHIP","Recorder":1},{"Name":"Sole Proprietor","Code":"SOLE_PROPRIETOR","Recorder":1},{"Name":"Nonprofit","Code":"NONPROFIT","Recorder":1}]}',SYSDATETIME(),'system',NULL,NULL,1);
END;


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member'  AND TABLE_NAME = 'CustomerWallet' AND COLUMN_NAME = 'ShippingAddressId')
BEGIN
    ALTER TABLE Member.CustomerWallet ADD ShippingAddressId UNIQUEIDENTIFIER NULL;
END


IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Cards' AND ScreenName = 'Applycard' AND Code = 'docutypes')
BEGIN
INSERT INTO Common.JsonList(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,CreatedBy,ModifiedDate,ModifiedBy,Status)
VALUES(NEWID(),'Cards','Applycard','docutypes','Company Types Lookup','{"Type":[{"Name":"Passport","Code":"Passport"},{"Name":"Driving License","Code":"Driving License"},{"Name":"National Id","Code":"National Id"}]}',SYSDATETIME(),'system',NULL,NULL,1);
END

IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'AccountType') AND Object_ID = Object_ID(N'Common.Template'))
BEGIN
alter table Common.Template  add AccountType nvarchar(50) null
End


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsPrivacyPolicy' AND AccountType='Personal')
BEGIN
INSERT INTO Common.Template ( Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State,AccountType)
VALUES (NEWID(),'CardsPrivacyPolicy','Cards Privacy Policy','<div class="h-[500px] overflow-auto mt-8"><div class="mb-3"><h1 class="text-base font-semibold text-subTextColor">Privacy Policy - Last Updated :&nbsp;<span class="font-normal">May 9, 2025</span></h1><p class="text-sm text-paraColor mt-2">This Privacy Policy provides a description of how Third National collects, uses, and shares information about you as well as your rights and choices regarding such information. "Third National", "we", "our", and "us" refers to Third National, including its affiliates, successors, assigns, and subsidiaries, and "you" or "your" refers to the natural person interacting with us.</p><p class="text-sm text-paraColor mt-2">By accessing the Site or by applying for or using the Services, you represent that you have read and agree to be bound by this Privacy Policy, including consenting to our collection, use, and sharing of Personal Information. If you do not agree, please notify us in writing, close your Third National Account, delete any cookies you may have on your devices, and cease all use of the Services.</p><p class="text-sm text-paraColor mt-2">This Privacy Policy applies to the Third National website at&nbsp;<a href="https://3rdnational.com/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://3rdnational.com/</a>&nbsp;(including any subdomains or mobile applications of such sites) (the “Sites”) or use of any Services (as defined in the Dashboard Agreement). Any capitalized terms not defined herein will have the meaning assigned to them in the Dashboard Agreement or accompanying agreements including but not limited to the Card Terms, the Authorized User Agreement, the Privacy Policy, and the Bill Pay Agreement. This Privacy Policy does not apply to any other website operated by any third party.</p><p class="text-sm text-paraColor mt-2">We reserve the right to amend this Privacy Policy at any time. When we make changes to this Privacy Policy, they will be posted on this page and the “Last Updated” date, above, will be modified. Notwithstanding the foregoing, by continuing to use the Services, you agree to be bound by such amendments, additional obligations or restrictions.</p><p class="text-sm text-paraColor mt-2">If you are a Brazilian resident, please see the additional disclosures at the end of this Privacy Policy.</p></div><hr class="border border-StrokeColor mb-3"><div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">1. Introduction</h2><p class="text-sm text-paraColor mt-2">In general, this Privacy Policy explains:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">What information we collect, how we use it, and the choices you can make about the way your information is collected and used.</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">2. Information We Collect</h2><p class="text-sm text-subTextColor font-semibold mt-2">A. Information you provide to us</p><p class="text-sm text-paraColor mt-2">We collect information when you use or interact with our Services or Sites. This may include:</p><ol class="list-decimal pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor"><span class="font-semibold text-subTextColor">“Personal Information”</span>&nbsp;which means any information that identifies, relates to, describes, or could be reasonably linked to a particular consumer, device, or household. Examples include:<ul class="list-disc pl-6 text-sm mt-2 space-y-1"><li class="text-paraColor">First name, last name</li><li class="text-paraColor">Email address</li><li class="text-paraColor">Phone number</li><li class="text-paraColor">Date of Birth</li><li class="text-paraColor">Social Security Number, driver’s license, passport</li><li class="text-paraColor">Shipping address</li></ul></li><li class="text-paraColor"><span class="font-semibold text-subTextColor">“Company Information”</span>&nbsp;means any information relating to the Company using the Services. Examples include:<ul class="list-disc pl-6 text-sm mt-2 space-y-1"><li class="text-paraColor">Company name</li><li class="text-paraColor">Company address</li><li class="text-paraColor">Incorporation documents</li><li class="text-paraColor">Company jurisdiction</li><li class="text-paraColor">Company tax identification number</li><li class="text-paraColor">Company registration number</li><li class="text-paraColor">Beneficial owners</li><li class="text-paraColor">Wallet Address</li></ul></li></ol><p class="text-sm text-subTextColor font-semibold mt-4">B. Information we collect automatically from you</p><p class="text-sm text-paraColor mt-2">We or our vendors may automatically collect information when you use the Sites or Services.</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li>Your browser type</li><li>Your device type or OS</li><li>Your device location</li><li>Your IP address</li><li>Your interactions such as clicks, pages visited, session replay activities</li></ul><p class="text-sm text-subTextColor font-semibold mt-4">C. Information related to your use of Services</p><p class="text-sm text-paraColor mt-2">We may collect transactional information including:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li>Transaction amounts and types</li><li>Transaction dates and times</li><li>Merchants used with your Third National Card</li><li>Repayment history</li><li>Financial data</li></ul><p class="text-sm text-subTextColor font-semibold mt-4">D. Tracking & Cookie Data</p><p class="text-sm text-paraColor mt-2">Like many online services, we use cookies and tracking technologies. Third parties may also place cookies to collect identifiers, IP addresses, and interaction data.</p><p class="text-sm text-paraColor mt-2">Examples include:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li><strong>Session cookies:</strong>&nbsp;identify returning users.</li><li><strong>Tracking cookies:</strong>&nbsp;remember preferences.</li><li><strong>Security cookies:</strong>&nbsp;help prevent fraud.</li></ul><p class="text-sm text-paraColor mt-2">You may disable cookies in your browser settings, but some parts of the Sites may not function properly.</p><p class="text-sm text-subTextColor font-semibold mt-4">E. Information from third parties</p><p class="text-sm text-paraColor mt-2">We may receive additional information from credit bureaus, analytics providers, fraud detection services, and others.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">3. How We Use Information</h2><p class="text-sm text-paraColor mt-2">We collect and use information for business and commercial purposes in accordance with this Privacy Policy.</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">Assessing your eligibility to use the Services (identity verification, underwriting).</li><li class="text-paraColor">Supporting internal operations, including improving Services or developing new offerings.</li><li class="text-paraColor">Communicating with you (customer support, product updates, marketing).</li><li class="text-paraColor">Complying with legal obligations and internal policies.</li><li class="text-paraColor">Preventing or detecting fraud, unauthorized transactions, or policy violations.</li></ul><p class="text-sm text-paraColor mt-2">If you provide your email address, we may send promotional offers, service updates, or transactional messages. We may also receive confirmations when you open our emails to improve our communication effectiveness.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">4. Sharing Information</h2><p class="text-sm text-paraColor mt-2">We share your information in accordance with this Privacy Policy with:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">Service providers, vendors, and advisors, including Banking Partners, Issuers, and Third Party Providers.</li><li class="text-paraColor">Biometric verification providers (e.g., driver''s license/passport match). Their privacy policy:&nbsp;<a href="https://sumsub.com/privacy-notice-service/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://sumsub.com/privacy-notice-service/</a></li><li class="text-paraColor">Affiliates for everyday business operations.</li><li class="text-paraColor">Financing partners such as capital providers.</li><li class="text-paraColor">Issuers of your Third National Card.</li><li class="text-paraColor">Merchants and businesses where you use your Third National Card.</li><li class="text-paraColor">Third parties as part of due diligence for partnerships, financing, or business sale.</li><li class="text-paraColor">Government agencies, regulatory bodies, courts, and law enforcement where required by law.</li></ul><p class="text-sm text-paraColor mt-2">In the case of a merger, acquisition, or asset transfer, your Personal Information may be transferred to a successor entity.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">5. Aggregated or Anonymized Information</h2><p class="text-sm text-paraColor mt-2">We may share aggregated and anonymized information at any time without restriction, provided it cannot be linked back to any individual.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">6. Analytics and Advertising</h2><p class="text-sm text-paraColor mt-2">We use analytics services to understand how users access and interact with our Services. Portions of the site use Google Analytics:&nbsp;<a href="https://policies.google.com/technologies/partner-sites" target="_blank" class="text-primaryColor hover:text-primaryColor">https://policies.google.com/technologies/partner-sites</a>.</p><p class="text-sm text-paraColor mt-2">Third parties may use tracking technologies across time and services to associate devices and deliver ads. Please review their privacy policies for more details.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">7. Safeguarding Information</h2><p class="text-sm text-paraColor mt-2">We maintain reasonable safeguards to protect your information. However, no method of transmission or storage is completely secure.</p><p class="text-sm text-paraColor mt-2">You are responsible for maintaining the confidentiality of passwords associated with your account.</p><p class="text-sm text-paraColor mt-2">Notify us immediately if you believe your information has been compromised.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">8. Retention of Information</h2><p class="text-sm text-paraColor mt-2">We retain Personal Information as long as necessary to:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li>Provide the Services</li><li>Fulfill permitted uses under this Privacy Policy</li><li>Comply with legal or regulatory obligations</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">9. Children’s online privacy</h2><p class="text-sm text-paraColor mt-2">We do not knowingly collect Personal Information from children under the age of 13. If you believe a child has provided us information, contact us immediately.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">10. Do Not Track Signals</h2><p class="text-sm text-paraColor mt-2">Our Sites do not support Do Not Track (DNT) signals. For more information, visit:&nbsp;<a href="https://www.donottrack.us/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://www.donottrack.us/</a></p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">11. Company Account</h2><p class="text-sm text-paraColor mt-2">Your Third National Account is governed by agreements with the Company. The Company Administrator controls access, permissions, and data associated with your account.</p><p class="text-sm text-paraColor mt-2">If you delete information from your account, we may still retain necessary information to comply with legal obligations and resolve disputes.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">12. Data Transfer to the United States</h2><p class="text-sm text-paraColor mt-2">If you are outside the United States, your information will be transferred to and processed in the U.S., which may not offer the same data protection laws. By using the Sites, you consent to this transfer.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">13. Choices About Your Personal Information</h2><p class="text-sm text-paraColor mt-2">You have choices regarding how we use your information:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li><strong class="text-subTextColor">Tracking Technologies & Advertising:</strong>&nbsp;You can disable browser cookies, though some site functions may not work properly.</li><li><strong class="text-subTextColor">Promotional Emails:</strong>&nbsp;You may opt out by emailing&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a>.</li></ul><p class="text-sm text-paraColor mt-2">You may opt out of interest-based advertising via the Network Advertising Initiative (NAI).</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">14. Contact Us</h2><p class="text-sm text-paraColor mt-2">For questions regarding this Privacy Policy, contact:&nbsp;<a href="mailto:support@artha.money" class="text-primaryColor hover:text-primaryColor">support@artha.money</a></p><p class="text-sm text-subTextColor font-semibold mt-4">Additional Disclosures for Nevada Residents</p><p class="text-sm text-paraColor mt-2">Nevada residents may request that we do not sell their Personal Information by contacting:&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a></p><p class="text-sm text-subTextColor font-semibold mt-4">Shine the Light (California Residents)</p><p class="text-sm text-paraColor mt-2">California residents may request categories of Personal Information disclosed for direct marketing purposes by emailing:&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a>&nbsp;and specifying "California Shine the Light Request."</p><p class="text-sm text-subTextColor font-semibold mt-4">Additional Disclosures for Brazilian Residents</p><p class="text-sm text-paraColor mt-2">Under LGPD, Brazilian residents have rights including access, correction, anonymization, portability, deletion, and withdrawal of consent.</p><p class="text-sm text-paraColor mt-2">You may exercise these rights by emailing:&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a></p></div></div></div>',1,'CardsPrivacyPolicy','CardsPrivacyPolicy','CardsPrivacyPolicy',null,null,null,'Personal')
END


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsE-SignConsent' AND AccountType='Personal')
BEGIN
INSERT INTO Common.Template ( Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State,AccountType)
VALUES (NEWID(),'CardsE-SignConsent','Cards E-Sign Consent','<div class="h-[500px] overflow-auto mt-8"><div class="mb-3"><h1 class="text-base font-semibold text-subTextColor">E-Sign &amp; Electronic Communications Notice - Last Updated :&nbsp;<span class="font-normal">October 17, 2024</span></h1><p class="text-sm text-paraColor mt-2">YOUR CONSENT TO ELECTRONIC DELIVERY ("Consent Statement")</p><p class="text-sm text-paraColor mt-2">You are applying for an Artha Card also referred as Artha Money. If you consent to this Consent Statement for this Program, it applies even if you do not obtain (or are not offered) an Artha Money Card.</p><p class="text-sm text-paraColor mt-2">Your affirmative consent to this E-sign &amp; Electronic Communications Notice (“Consent”) permits Us to provide you such Communications electronically, enables you to sign and authorize Communications electronically through the use of the Dashboard or API''s provided by Artha Money (the “Dashboard”, "Platform" or “Service”), and allows Artha Money and its partners to collect such e-signings. If you do not consent to electronic delivery of Communications, you will not be able to use the Service. By registering for an Artha Money Account, applying for a card, or accessing Artha Money Dashboard, you agree that such registration constitutes your electronic signature, and you consent to us providing notices to you, your Company Administrators, and Company Users, including in each case those required by law, and you shall ensure that all Company Administrators and Company Users consent to receiving User Notifications, electronically. You understand that this consent has the same legal effect as a physical signature.</p><p class="text-sm text-paraColor mt-2">You have the right to receive legal disclosures, notices, and communications (together, the "Covered Items") in paper form by mail. We may instead provide these Covered Items to you electronically if you: give us your Consent to do so and satisfy the System Requirements below. For purposes of this Consent Statement, the Covered Items include all servicing and collection communications on your account, as well as all legal disclosures, notices and communications that Artha Money is required to provide in writing regarding the account.</p><p class="text-sm text-paraColor mt-2">In this Consent Statement, “we,” “us,” and “our” refer to: Third National, Inc and our service providers.</p></div><hr class="border border-StrokeColor mb-3"><div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Duration of Consent</h2><p class="text-sm text-paraColor mt-2">Your Consent will remain effective until: (1) you or we have terminated the Program or your Card; (2) you opt-out of electronic communications. If you terminate your Card, your Consent will still continue with respect to the pre-termination rights of Artha Money (including rights created by your Consent to this Consent Statement). See your cardholder agreement for information on how to terminate your Card.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Methods of Providing Covered Items</h2><p class="text-sm text-paraColor mt-2">In this document, "provide" means to deliver, make available, send, notify or similar term. We may provide the Covered Items electronically through files, including those in PDF format, downloaded from our website. It is your responsibility to review the Covered Items promptly, so you can take appropriate action.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Access to Paper Copies</h2><p class="text-sm text-paraColor mt-2">You may make copies of the Covered Items by using the "print" or "save" functionality of the application in which you are viewing the Covered Items (e.g. Web browser, Adobe® Reader® software). We retain copies of the Covered Items for the time periods required by law and will provide you with copies upon request within those time periods. We do not necessarily retain copies for longer than is required by law. Save or print copies of Covered Items to ensure you have them when needed.</p><p class="text-sm text-paraColor mt-2">You may request a paper copy at no cost of any Covered Item by calling us at&nbsp;<span class="font-medium">+65 90045838</span>, emailing us at&nbsp;<a href="mailto:support@artha.money" class="text-primaryColor hover:text-primaryColor">support@artha.money</a>.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Our Right to Send Paper</h2><p class="text-sm text-paraColor mt-2">We reserve the right to provide the Covered Items in paper form at all times at our discretion even if you have given us Consent to provide it electronically. For example, but without limitation, we may do this if we have a system outage or if we suspect fraud.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Hardware and Software Requirements</h2><p class="text-sm text-paraColor mt-2">To access and retain the Covered Items, you must have a computing or communications device with:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">Working Internet access</li><li class="text-paraColor">A Web browser that supports 128-bit encryption (we support the latest version of Chrome®, Firefox®, Microsoft Edge®, or Safari®)</li><li class="text-paraColor">16 MB of available memory (32 MB of RAM recommended)</li><li class="text-paraColor">A program that can view, save and print PDF files (such as Adobe® Reader® 4.0 or higher)</li></ul><p class="text-sm text-paraColor mt-2">You can download Adobe® Reader® by clicking here (clicking will open another browser window and take you to Adobe''s website). By providing us your Consent, you confirm you meet all of the above System Requirements.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Withdrawing Consent</h2><p class="text-sm text-paraColor mt-2">You are free to withdraw Your Consent at any time and at no charge to you. If you do withdraw Your Consent prior to the approval of your application, this will prevent you from receiving credit from us over the Internet. If at any time you wish to withdraw Your Consent, you may do this by emailing us at&nbsp;<a href="mailto:support@artha.money" class="text-primaryColor hover:text-primaryColor">support@artha.money</a>. If you decide to withdraw Your Consent, the legal effectiveness, validity and/or enforceability of any prior electronic Disclosures will not be affected.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Acknowledging Ability to Access and Consenting to Electronic Communications</h2><p class="text-sm text-paraColor mt-2">By confirming that you have read and agreed to these terms, you are confirming that (1) you have access to a computer system that meets the requirements set forth above; (2) you agree to receive Covered Items electronically; and (3) you are able to access and print or store information presented to you.</p></div></div></div>',1,'CardsE-SignConsent','CardsE-SignConsent','CardsE-SignConsent',null,null,null,'Personal')
END


IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsPrivacyPolicy' AND AccountType IS NULL)
BEGIN
    UPDATE Common.Template SET AccountType = 'Business' WHERE Code = 'CardsPrivacyPolicy' AND AccountType IS NULL;
END

IF EXISTS (SELECT 1 FROM Common.Template  WHERE Code = 'CardsE-SignConsent' AND AccountType IS NULL)
BEGIN
    UPDATE Common.Template SET AccountType = 'Business' WHERE Code = 'CardsE-SignConsent' AND AccountType IS NULL;
END




IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'ShippingFee') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
alter table Master.Products add ShippingFee Decimal(36,18)  null
end



IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'Metadata') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
alter table Master.Products add Metadata nvarchar(516) null
END



IF NOT EXISTS (SELECT 1 FROM [Master].[Products]  WHERE [Provider] = 'Rain' and Type='CARDS' and [CardType]='Physical')
BEGIN
INSERT [Master].[Products] ([Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId], [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms], [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations], [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements], [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress], [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard], [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber], [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country], [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate], [ModifiedDate], [UserCreated], [ModifiedBy], [State], [Status], [RecOrder], [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork], [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId], [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields], [SharedFeatures], [SupportedActions], [IsDefaultCard], [ManagedType], [NoteType], [SharedToken], [BusinessNote], [DashBoardProvider], [ShippingFee], [Metadata]) VALUES (NEWID(), N'CARDS', N'rain', N'Rapidz Money Physical Card', N'USD', N'SWIFT', NULL, N'Fiat', N'https://rapidzstoragespacetst.blob.core.windows.net/rapidztstcontainer/rapidznewlogo_638997573552127757.jpg', N'Physical', N'3CD58B04-A8A7-C3A9-E414-3A1C4A32857E', N'632', N'Amazon, Alipay, Shopee', N'#000', N'VISA', N'Debit', N'Within 24 hours', N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":false},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsShowPin","IsEnabled":true},{"Name":"IsFreezEnable","IsEnabled":true}]', N'[
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I accept the <a href=''#'' target=''_blank'' data-action=''E_SIGN_CONSENT''>E-Sign Consent</a>.</label>"
  },
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I accept the Rapidz Money <strong>Card Terms</strong>, and the Rapidz Money <a href=''#'' target=''_blank'' data-action=''PRIVACY_POLICY''>Privacy Policy</a>.</label>"
  },
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I certify that the information I have provided is accurate and that I will abide by all the rules and requirements related to my Rapidz Money Spend Card.</label>"
  },
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I acknowledge that applying for the Rapidz Money Spend Card does not constitute unauthorized solicitation.</label>"
  }]', N'UserVault', 1, N'[{"AccountType":"Personal","requirements":"FullName,Comms,FullAddress,Passport,Face,FinancialProfile,IssueDate,IpAddress"},{"AccountType":"Business","requirements":"Companyinforamtion,CompanyDocuments,CompanyAddress,Representatives,RepresentativeAddress,RepresentativeIdentification,RepresentativeSelfie,Ubo,UboSelfie,UboAddress,UboIdentification,Personalinformation,PersonalIdentification,personalinformationaddress"}]', N'FullName,FullAddress,comms,passportonly', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, 1, NULL, CAST(0.000000000000000000 AS Decimal(36, 18)), NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, N'Cards', NULL, GetUTCDATE(), GetUTCDATE(), NULL, NULL, N'Active', 1, 5, N'personal,business', N'USDT', NULL, N'ABC physical Card', NULL, N'Free,Basic,Premium,VIP', NULL, NULL, NULL, NULL, NULL, NULL, N'{"IsAllowDecimalValue":true,"IsCardAssignedValue":true,"WalletType":"TopUp"}', NULL, N'CARDS', NULL, N'Rain-managed', N'Dynamic', NULL, N'[
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I accept the <a href=''#'' target=''_blank'' data-action=''E_SIGN_CONSENT''>E-Sign Consent</a>.</label>"
    },
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I accept the Artha Money <strong>Card Terms</strong>, and the Artha Money <a href=''#'' target=''_blank'' data-action=''PRIVACY_POLICY''>Privacy Policy</a>.</label>"
    },
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I certify that the information I have provided is accurate and that I will abide by all the rules and requirements related to my Artha Money Spend Card.</label>"
    },
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I acknowledge that applying for the Artha Money Spend Card does not constitute unauthorized solicitation.</label>"
    }
  ]
 ', N'RAIN', NULL, N'{"PhysicalCardActivate":[{"field":"CardLastFourDigits","label":"Card Last 4 Digits","isMandatory":"true","validation":"^[0-9]{4}$","fieldType":"string","maxLength":"4"},{"field":"ExpiryDate","label":"Expiry Date (MM/YY)","isMandatory":"true","validation":"^(0[1-9]|1[0-2])\\/([0-9]{2})$","fieldType":"date","maxLength":"5"}],"SetPinFlow":"API","CardViewFlow":"API"}')
END


IF NOT EXISTS (SELECT 1 FROM [Master].[Products]  WHERE [Provider] = 'Rain' and Type='CARDS' and [CardType]='Virtual')
BEGIN
INSERT [Master].[Products] ([Id], [Type], [Provider], [Name], [Code], [Network], [CoinNetworkId], [CurrencyType], [Logo], [CardType], [ProviderId], [Bin], [Platforms], [ColorCode], [Assoc], [ConsumptionMethod], [ReviewTime], [ApplicableOperations], [Note], [SourceDeduction], [IsAllowMultipleCards], [KycRequirements], [KycNote], [KycRequiredWhileApplyCard], [EnvelopeNoRequired], [IsDummyAddress], [NeedSignforFreezeCard], [CardSetPinAmountFee], [CardSetPinNote], [AdditionalDocforActiveCard], [SetPinRequiredDocs], [IsAutoSend], [IsEnvelopeVerfiy], [FreightFee], [AccountNumber], [RoutingNumber], [ReferenceNo], [SwiftRouteBICNumber], [BeneficiaryName], [Country], [Address], [hexId], [chainId], [decimals], [AppName], [Remarks], [CreatedDate], [ModifiedDate], [UserCreated], [ModifiedBy], [State], [Status], [RecOrder], [ApplicableFor], [PrimaryCurrency], [StableCurrency], [Lable], [DfnsCoinNetwork], [MembershipApplicableFor], [DfnsCoinCode], [IsAutoSettlemet], [BankFiatAccountId], [Explorer], [PayeeAccountTypes], [RecipientAdditionalRequirements], [TransactionAdditionalFields], [SharedFeatures], [SupportedActions], [IsDefaultCard], [ManagedType], [NoteType], [SharedToken], [BusinessNote], [DashBoardProvider], [ShippingFee], [Metadata]) VALUES (NEWID(), N'CARDS', N'rain', N'Rapidz Money Virtual Card', N'USD', N'SWIFT', NULL, N'Fiat', N'https://rapidzstoragespacetst.blob.core.windows.net/rapidztstcontainer/rapidznewlogo_638997573810606298.jpg', N'Virtual', N'096E5FB1-0F3B-18CE-18EA-3A1B8C2EDF6F', N'632', N'Amazon, Alipay, Shopee,ApplePay', N'#000', N'VISA', N'Debit', N'Within 24 hours', N'[{"Name":"NeedPhotoForActiveCard","IsEnabled":true},{"Name":"CardSetPinNeedSign","IsEnabled":true},{"Name":"IsFreezEnable","IsEnabled":true}]', N'[
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I accept the <a href=''#'' target=''_blank'' data-action=''E_SIGN_CONSENT''>E-Sign Consent</a>.</label>"
  },
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I accept the Rapidz Money <strong>Card Terms</strong>, and the Rapidz Money <a href=''#'' target=''_blank'' data-action=''PRIVACY_POLICY''>Privacy Policy</a>.</label>"
  },
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I certify that the information I have provided is accurate and that I will abide by all the rules and requirements related to my Rapidz Money Spend Card.</label>"
  },
  {
    "displayType": "checkbox",
    "isRequired": true,
    "title": "<label>I acknowledge that applying for the Rapidz Money Spend Card does not constitute unauthorized solicitation.</label>"
  }]', N'UserVault', 1, N'[{"AccountType":"Personal","requirements":"FullName,Comms,FullAddress,Passport,Face,FinancialProfile,IssueDate,IpAddress"},{"AccountType":"Business","requirements":"Companyinforamtion,CompanyDocuments,CompanyAddress,Representatives,RepresentativeAddress,RepresentativeIdentification,RepresentativeSelfie,Ubo,UboSelfie,UboAddress,UboIdentification,Personalinformation,PersonalIdentification,personalinformationaddress"}]', N'FullName,Basic,Address', 1, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 1, NULL, CAST(0.000000000000000000 AS Decimal(36, 18)), NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, N'Cards', NULL, GetUTCDATE(), GetUTCDATE(), NULL, NULL, N'Active', 1, 5, N'personal,business', N'USDT', NULL, N'Air-Wallex Mesh Card', NULL, N'Free,Basic,Premium,VIP', NULL, NULL, NULL, NULL, NULL, NULL, N'{"IsAllowDecimalValue":true,"IsCardAssignedValue":true,"WalletType":"TopUp"}', NULL, N'CARDS', NULL, N'Rain-managed', N'Dynamic', NULL, N'[
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I accept the <a href=''#'' target=''_blank'' data-action=''E_SIGN_CONSENT''>E-Sign Consent</a>.</label>"
    },
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I accept the Artha Money <strong>Card Terms</strong>, and the Artha Money <a href=''#'' target=''_blank'' data-action=''PRIVACY_POLICY''>Privacy Policy</a>.</label>"
    },
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I certify that the information I have provided is accurate and that I will abide by all the rules and requirements related to my Artha Money Spend Card.</label>"
    },
    {
      "displayType": "checkbox",
      "isRequired": true,
      "title": "<label>I acknowledge that applying for the Artha Money Spend Card does not constitute unauthorized solicitation.</label>"
    }
  ]
 ', N'RAIN', NULL, NULL)
END


IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'USD/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'Rapidz Money Physical Card' )
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'Rapidz Money Physical Card'),
        'Rain', 
        'USDT', 
        'USD/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;
 
 
IF NOT EXISTS ( SELECT 1 FROM master.ProductPairs  WHERE [Pair] = 'USDT' AND [PairName] = 'USD/USDT' AND NETWORK='TRC-20' AND ProductId = (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'Rapidz Money Virtual Card')
)
BEGIN
    INSERT INTO master.ProductPairs (
        Id, ProductId, Provider, Pair, PairName,Network, Explorer,
        Status, GasCoinNetworkId, Logo
    )
    VALUES (
        NEWID(),
        (SELECT TOP 1 Id FROM master.Products  WHERE [Type] = 'CARDS'  AND NAME = 'Rapidz Money Virtual Card'),
        'Rain', 
        'USDT', 
        'USD/USDT',
        'TRC-20',
        'https://shasta.tronscan.org/#/transaction/', 
        1, 
        NULL, 
        NULL
    );	 
END;








Declare @Membershipid uniqueidentifier;
declare @MembershipType nvarchar(100);
DECLARE db_cursor CURSOR FOR
(select id,Name from common.commissionsMaster )
OPEN db_cursor  
        FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
        WHILE @@FETCH_STATUS = 0  
        BEGIN
				Declare @ProduceId uniqueidentifier;
				declare @currency nvarchar(50);
				declare @currencytype nvarchar(50);
				DECLARE db_cursor1 CURSOR FOR
				(select Id,code,currencytype from Master.Products where SupportedActions  like '%CARDS%' and Provider='rain' and Status=1 )
				OPEN db_cursor1  
						FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
						WHILE @@FETCH_STATUS = 0  
						BEGIN
						if not exists (select * from Common.Commissions where CommissionsMasterId = @Membershipid and ProductId = @ProduceId and Action='CARDS')
                        BEGIN
    INSERT INTO Common.Commissions 

    (Id, ProductId,  MembershipType, AppName, Action, Currency, CurrencyType, IsMinMax, MinFee, MaxFee, IsFlat, FlatFee, Issuingfee, FirstRechargeAmount, PRFirstRechargeAmount, PRIssuingfee, CommonCardIssuingFee, PRCommonCardIssuingFee, FreightFee, MaintenanceFee, PRMaintenanceFee, NonEEAConsumptionFee, PRNonEEAConsumptionFee, RechargeMinFee, PRRechargeMinFee, RechargeMaxFee, PRRechargeMaxFee, ATMBalanceInquiryFee, PRATMBalanceInquiryFee, AtmWithdrawlFee, PRAtmWithdrawlFee, CardCancellationFee, PRCardCancellationFee, TransactionFee, PRTransactionFee, AccountBalanceLimit, PRAccountBalanceLimit, MonthlyRechargeLimit, PRMonthlyRechargeLimit, DailyRechargeLimit, PRDailyRechargeLimit, DailyPaymentLimit, PRDailyPaymentLimit, ATMDailyWithdrawalLimit, PRATMDailyWithdrawalLimit, SpendingLimit, PRSpendingLimit, RechargeMinLimit, PRRechargeMinLimit, RechargeMaxLimit, PRRechargeMaxLimit, CreatedDate, UserCreated, ModifiedDate, Modifiedby, Remarks, Status, RecOrder, CommissionsMasterId, PRMinFee, PRMaxFee, MinLimit, PRMinLimit, MaxLimit, PRMaxLimit, PRFlatFee, RewardMultiplier, XP)
    VALUES
    (newid(),  @ProduceId, @MembershipType,'CARDS', 'CARDS', @Currency, @CurrencyType, 1, 10, 1, 1, 2, 15, 10, 10, 1, 0.75, 0.5, 0.25, 5, 3, 0.1, 0.05, 10, 8, 1000, 900, 2, 1.5, 2.5, 2, 5, 4.5, 1, 0.75, 5000, 4800, 20000, 18000, 500, 450, 1000, 900, 2000, 1800, 5000, 4800, 10, 90, 10000, 900, GETUTCDATE(), 'System', NULL, NULL, NULL, 1, 1, @Membershipid, NULL, NULL, 0.01, 0.01, 300, 300, 2, 1.5, 10000);
END
				   FETCH NEXT FROM db_cursor1 INTO @ProduceId,@currency,@currencytype
				END CLOSE db_cursor1  
				DEALLOCATE db_cursor1
   FETCH NEXT FROM db_cursor INTO @Membershipid,@MembershipType
END CLOSE db_cursor  
DEALLOCATE db_cursor
 







DECLARE @CoinNetworkId NVARCHAR(50)
DECLARE @Network NVARCHAR(50)
DECLARE @ProductId UNIQUEIDENTIFIER
DECLARE @walletCode NVARCHAR(50)
-- Declare a cursor to iterate through each network from Master.Products table where Type is 'Exchange'
DECLARE network_cursor CURSOR FOR
SELECT CoinNetworkId, Network, Id, Code 
FROM Master.Products
WHERE Type = 'Crypto' and Code in ('USDT','USDC') 
-- Open the cursor
OPEN network_cursor
-- Fetch the first record
FETCH NEXT FROM network_cursor INTO @CoinNetworkId, @Network, @ProductId, @walletCode
-- Loop through all the records
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Master.ProviderAccounts 
                   WHERE ProviderWalletName = 'Rapidz Money Virtual Card' 
                     AND WalletCode = @walletCode
                     AND WalletType = 'CardFee'
                     AND Network = @Network)
    BEGIN
        -- Insert new record into Master.ProviderAccounts if it doesn't already exist
        INSERT INTO Master.ProviderAccounts 
        (Id, ProductId, Provider, ProviderId, OutProviderAddress, ProviderWalletName, WalletCode, WalletType, CoinNetworkId, Status, Network)
        VALUES 
        (NEWID(), 'CAB4A136-6F58-467B-8FC0-C99D76FB0712', 'FireBlocks', '259', 'TGg1hJ9XCN2UKLCjfLoEh1rG9spWkAxkt2', 
         'Rapidz Money Virtual Card', @walletCode, 'CardFee', @CoinNetworkId, 1, @Network)
    END
    -- Fetch the next record
    FETCH NEXT FROM network_cursor INTO @CoinNetworkId, @Network, @ProductId, @walletCode
END
CLOSE network_cursor
DEALLOCATE network_cursor
 








DECLARE @CoinNetworkId NVARCHAR(50)
DECLARE @Network NVARCHAR(50)
DECLARE @ProductId UNIQUEIDENTIFIER
DECLARE @walletCode NVARCHAR(50)
-- Declare a cursor to iterate through each network from Master.Products table where Type is 'Exchange'
DECLARE network_cursor CURSOR FOR
SELECT CoinNetworkId, Network, Id, Code 
FROM Master.Products
WHERE Type = 'Crypto' and Code in ('USDT','USDC') 
-- Open the cursor
OPEN network_cursor
-- Fetch the first record
FETCH NEXT FROM network_cursor INTO @CoinNetworkId, @Network, @ProductId, @walletCode
-- Loop through all the records
WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Master.ProviderAccounts 
                   WHERE ProviderWalletName = 'Rapidz Money Virtual Card' 
                     AND WalletCode = @walletCode
                     AND WalletType = 'CardFee'
                     AND Network = @Network)
    BEGIN
        -- Insert new record into Master.ProviderAccounts if it doesn't already exist
        INSERT INTO Master.ProviderAccounts 
        (Id, ProductId, Provider, ProviderId, OutProviderAddress, ProviderWalletName, WalletCode, WalletType, CoinNetworkId, Status, Network)
        VALUES 
        (NEWID(), 'CAB4A136-6F58-467B-8FC0-C99D76FB0712', 'FireBlocks', '259', 'TGg1hJ9XCN2UKLCjfLoEh1rG9spWkAxkt2', 
         'Rapidz Money Virtual Card', @walletCode, 'CardFee', @CoinNetworkId, 1, @Network)

    END
    -- Fetch the next record
    FETCH NEXT FROM network_cursor INTO @CoinNetworkId, @Network, @ProductId, @walletCode
END
CLOSE network_cursor
DEALLOCATE network_cursor
 




IF NOT EXISTS (SELECT 1 FROM [Master].[ProviderKeys]  WHERE [Provider] = 'Rain')
BEGIN
INSERT [Master].[ProviderKeys] ([Id], [PublicKey], [PrivateKey], [ApiKey], [Kid], [Status], [CreatedBy], [ModifiedBy], [CreationTime], [Provider]) VALUES (NEWID(), N'-----BEGIN PUBLIC KEY-----  MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCAP192809jZyaw62g/eTzJ3P9H  +RmT88sXUYjQ0K8Bx+rJ83f22+9isKx+lo5UuV8tvOlKwvdDS/pVbzpG7D7NO45c  0zkLOXwDHZkou8fuj8xhDO5Tq3GzcrabNLRLVz3dkx0znfzGOhnY4lkOMIdKxlQb  LuVM/dGDC9UpulF+UwIDAQAB  -----END PUBLIC KEY-----', N'', N'5116863396f3badd552b654c6c91865d7fd544ae', N'', 1, N'System', N'System', GetDate(), N'Rain')
END






IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_SCHEMA = 'kyc' AND TABLE_NAME = 'CustomerIdTypes' AND COLUMN_NAME = 'IsCustomerCreated')
BEGIN
    ALTER TABLE kyc.CustomerIdTypes ADD IsCustomerCreated BIT NULL;
END;

update Common.Template set TemplateContent='<div class="h-[500px] overflow-auto mt-8"><div class="mb-3"><h1 class="text-base font-semibold text-subTextColor">Privacy Policy - Last Updated :&nbsp;<span class="font-normal">January 15, 2024</span></h1><p class="text-sm text-paraColor">This Privacy Policy provides a description of how Artha Money collects, uses, and shares information about you as well as your rights and choices regarding such information. "Artha Money", "we", "our", and "us" refers to Signify Holdings, Inc., including its affiliates, successors, assigns, and subsidiaries, and "you" or "your" refers to the natural person interacting with us.</p><p class="mt-2 text-sm text-paraColor">By accessing the Site or by applying for or using the Services, you represent that you have read and agree to be bound by this Privacy Policy, including consenting to our collection, use, and sharing of Personal Information. If you do not agree, please notify us in writing, close your Artha Money Account, delete any cookies you may have on your devices, and cease all use of the Services.</p><p class="mt-2 text-sm text-paraColor">This Privacy Policy applies to the Artha Money website at&nbsp;<a href="https://artha.money/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://artha.money/</a>&nbsp;(including any subdomains or mobile applications of such sites) (the “Sites”) or use of any Services (as defined in the Dashboard Agreement). Any capitalized terms not defined herein will have the meaning assigned to them in the Dashboard Agreement or accompanying agreements including but not limited to the Card Terms, the Authorized User Agreement, the Privacy Policy, and the Bill Pay Agreement. This Privacy Policy does not apply to any other website operated by any third party.</p><p class="mt-2 text-sm text-paraColor">We reserve the right to amend this Privacy Policy at any time. When we make changes to this Privacy Policy, they will be posted on this page and the “Last Updated” date, above, will be modified. Notwithstanding the foregoing, by continuing to use the Services, you agree to be bound by such amendments, additional obligations or restrictions.</p><p class="mt-2 text-sm text-paraColor">If you are a Brazilian resident, please see the additional disclosures at the end of this Privacy Policy.</p></div><hr class="border border-StrokeColor mb-3"><div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">1. Introduction</h2><p class="mt-2 text-sm text-paraColor">In general, this Privacy Policy explains:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">What information we collect, how we use it, and the choices you can make about the way your information is collected and used.</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">2. Information We Collect</h2><p class="mt-2 text-sm text-subTextColor font-semibold">A. Information you provide to us</p><p class="mt-2 text-sm text-paraColor">We collect information when you use or interact with our Services or Sites. This may include:</p><ol class="mt-2 space-y-2 text-sm list-decimal pl-6"><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">“Personal Information”</span>&nbsp;which means any information that identifies, relates to, describes, is reasonably capable of being associated with, or could be reasonably linked, directly or indirectly, with a particular consumer, device, or household. Examples include:<ul class="mt-2 space-y-1 text-sm list-disc pl-6"><li class="text-paraColor">First name, last name</li><li class="text-paraColor">Email address</li><li class="text-paraColor">Phone number</li><li class="text-paraColor">Date of Birth</li><li class="text-paraColor">Social Security Number, driver’s license, and / or passport as needed for account creation</li><li class="text-paraColor">Shipping address</li></ul></li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">“Company Information”</span>&nbsp;which means any information related to, or identifying, the Company which is using the Services. Examples include:<ul class="mt-2 space-y-1 text-sm list-disc pl-6"><li class="text-paraColor">Company name</li><li class="text-paraColor">Company address</li><li class="text-paraColor">Formation or other incorporation documents</li><li class="text-paraColor">Company jurisdiction</li><li class="text-paraColor">Company tax identification number</li><li class="text-paraColor">Company registration number</li><li class="text-paraColor">Beneficial owners</li><li class="text-paraColor">Wallet Address</li></ul></li></ol><p class="mt-4 text-sm text-subTextColor font-semibold">B. Information we collect automatically from you</p><p class="mt-2 text-sm text-paraColor">We or our vendors or service providers may also automatically collect information when you use the Sites or the Services to, for example, protect against fraud or to improve our products, Services, and user experience.</p><p class="mt-2 text-sm text-paraColor">This information can include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Your browser type;</li><li class="text-paraColor">Your device type or operating system;</li><li class="text-paraColor">Your device’s location and other information sent by your device;</li><li class="text-paraColor">Your device’s IP address;</li><li class="text-paraColor">Your interaction with the Site or the Services, such as number of clicks, landing pages and pages viewed. We utilize session replay software to capture this information, and by using the Site or the Services you consent to our capture and use of this information.</li></ul><p class="mt-4 text-sm text-subTextColor font-semibold">C. Information we collect from you with respect to your use of the Services.</p><p class="mt-2 text-sm text-paraColor">We may collect or have access to transactional information about your use of the Services.</p><p class="mt-2 text-sm text-paraColor">This information can include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Amount, type, and size of transactions or purchase details</li><li class="text-paraColor">Date and time of transactions</li><li class="text-paraColor">Merchants where you have transacted using a Artha Money Card</li><li class="text-paraColor">Repayment history</li><li class="text-paraColor">Financial data</li></ul><p class="mt-4 text-sm text-subTextColor font-semibold">D. Tracking and Cookie Data</p><p class="mt-2 text-sm text-paraColor">Like many online services, we may use cookies or other tracking technologies to collect information about you. In addition, third parties may place cookies on your device to enable the collection of certain device identifier information, IP address, and information about your interactions with the Site and the Services. Cookies are small pieces of data placed on your computer, phone, or similar device when you use that device to visit the Sites or use our Services.</p><p class="mt-2 text-sm text-paraColor">Examples of cookies we may use:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Session cookies:</span>&nbsp;Session cookies help us recognize users who visit our Sites.</li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Tracking cookies:</span>&nbsp;Tracking cookies help us remember preferences and other settings.</li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Security cookies:</span>&nbsp;Security cookies help us prevent fraud.</li></ul><p class="mt-2 text-sm text-paraColor">You can decide whether to accept cookies through your internet browser’s settings. Most browsers have an option for turning off the cookie feature, which will prevent your browser from accepting new cookies. If you do not accept cookies, however, you may not be able to use some or all portions of our Sites.</p><p class="mt-4 text-sm text-subTextColor font-semibold">E. Information that we may collect from third parties</p><p class="mt-2 text-sm text-paraColor">We may also supplement any of the information that you provide to us or that we obtain with information that we receive from third parties, such as credit bureaus, data providers, fraud detection services and data analytics providers. Some of these third parties may obtain your Personal Information through your use of the Sites or the Services, and other third parties may already have your Personal Information that they then share with us.</p><p class="mt-2 text-sm text-paraColor">We do not control these third parties'' tracking technologies or how they may be used. If you have any questions about an advertisement or other targeted content, you should contact the responsible provider directly. For information about how you can opt out of receiving targeted advertising from many providers, see the “Choices About Your Personal Information” section.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">3. How We Use Information</h2><p class="mt-2 text-sm text-paraColor">We collect and use information for business and commercial purposes in accordance with the practices described in this Privacy Policy. Our business purposes for collecting and using information include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Helping us assess your eligibility to use the Services. Examples include verifying your identity or underwriting you for a Artha Money Account through Artha Money.</li><li class="text-paraColor">Supporting our internal business operations. Examples include maintaining your Artha Money Account with us or improving our Services or products or building new products or services.</li><li class="text-paraColor">Contacting or communicating with you. Examples include providing customer services to you or marketing our products and services.</li><li class="text-paraColor">Complying with our own policies and procedures. Examples include complying with our obligations under applicable law, regulation, or other legal process or complying with our contractual or audit obligations.</li><li class="text-paraColor">Preventing and detecting potentially fraudulent or unauthorized transactions, breach of policies or terms, and threats of harm.</li></ul><p class="mt-2 text-sm text-paraColor">As described above, we may communicate with you if you’ve provided us the means to do so. For example, if you’ve given us your email address (either directly or through the Company), we may send you promotional email offers or email you about your use of the Services. Also, we may receive a confirmation when you open an email from us, which helps us improve the Services.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">4. Sharing Information</h2><p class="mt-2 text-sm text-paraColor">We share information we collect, including information that identifies you, in accordance with the practices described in this Privacy Policy. The categories of parties with whom we share information include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Service providers, vendors, and advisors. For example, we may share your Personal Information or Company Information with third parties who provide services or products to us and/or who help us provide the Services to you, including our Banking Partners, the Issuer, or Third Party Providers. Such service providers may further require your consent to obtain your Personal Information.</li><li class="text-paraColor">In connection with verifying your identity, we utilize a service provider that collects and uses biometric information from your driver’s license and / or passport photo to match against your image. This biometric information is held by the service provider pursuant to its privacy policy, which can be found here:&nbsp;<a href="https://sumsub.com/privacy-notice-service/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://sumsub.com/privacy-notice-service/</a>.</li><li class="text-paraColor">Our affiliates for everyday business purposes.</li><li class="text-paraColor">Our financing partners such as sources of debt or equity capital.</li><li class="text-paraColor">Issuers of your Artha Money Card.</li><li class="text-paraColor">Merchants and businesses with whom you transact or use your Artha Money Card.</li><li class="text-paraColor">A third party as part of any due diligence process in relation to a partnership, financing arrangement, or potential purchase of Artha Money or its assets provided such party agrees to use such information only for such particular purpose.</li><li class="text-paraColor">Federal or state regulatory bodies, government agencies, courts, law enforcement officials, courts, or any other judicial body as required by law or to protect our legal rights.</li></ul><p class="mt-2 text-sm text-paraColor">In the event of a merger, acquisition, or other sale or transfer of any or all of our assets, your Personal Information may be transferred to a buyer or other successor of our business. If that happens, we may not be able to limit how such other party may use or further transfer your information.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">5. Aggregated or Anonymized Information</h2><p class="mt-2 text-sm text-paraColor">We may share aggregated and/or anonymized information with any third parties at any time and without restriction to the extent such information cannot be linked back to any identifiable person.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">6. Analytics and Advertising</h2><p class="mt-2 text-sm text-paraColor">We may use analytics services to help us understand how users access and use the Services. Portions of the Site use Google Analytics. To learn more about Google Analytics, visit&nbsp;<a href="https://policies.google.com/technologies/partner-sites" target="_blank" class="text-primaryColor hover:text-primaryColor">https://policies.google.com/technologies/partner-sites</a>. As part of this process, we may incorporate tracking technologies into our own Services (including our Sites and emails) as well as into our ads displayed on other sites and services. Some of these tracking technologies may track your activities across time and services for purposes of associating the different devices you use, and delivering relevant ads and/or other content to you.</p><p class="mt-2 text-sm text-paraColor">Third parties independently decide how to process your information. As we do not control these third parties, we encourage you to familiarize yourself with and consult their privacy policies and terms of use.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">7. Safeguarding Information</h2><p class="mt-2 text-sm text-paraColor">We maintain reasonable safeguards designed to ensure the protection of your information from unauthorized access or use. However, while we strive to protect your information, we cannot guarantee or warrant the security of any information you transmit to our Sites.</p><p class="mt-2 text-sm text-paraColor">The safety and security of your information also depends on you. Where we have given you (or where you have chosen) a password for access to certain parts of our Sites, you are responsible for keeping this password confidential. We ask you not to share your password with anyone.</p><p class="mt-2 text-sm text-paraColor">Please notify us immediately if you believe your information with Artha Money has been compromised in any way.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">8. Retention of Information</h2><p class="mt-2 text-sm text-paraColor">We will retain your Personal Information as long as permitted by our internal data retention policies, or applicable law, and as long as necessary in order to:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Provide the Services to you.</li><li class="text-paraColor">Use for any of the purposes permitted by this Privacy Policy.</li><li class="text-paraColor">To comply with any legal or regulatory requirements.</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">9. Children’s online privacy</h2><p class="mt-2 text-sm text-paraColor">Protecting children on the Internet is very important to Artha Money. For that reason, we do not knowingly solicit or collect Personal Information from anyone under the age of thirteen (13), and no part of the Sites is intended to attract anyone under the age of thirteen (13). If you believe that a child under the age of thirteen (13) may have provided us Personal Information to us, please contact us immediately at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@artha.money">support@artha.money</a>.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">10. Do Not Track Signals</h2><p class="mt-2 text-sm text-paraColor">At this time, our Sites do not support Do Not Track (“DNT”). DNT is a privacy preference you can set in your web browser to indicate that you do not want certain information about your web page visits tracked and collected across the Sites. For more details, including how to turn on Do Not Track, visit&nbsp;<a href="https://www.donottrack.us/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://www.donottrack.us/</a>.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">11. Company Account</h2><p class="mt-2 text-sm text-paraColor">The information in your Artha Money Account is governed by our agreements with the Company. You may access, update, or delete certain information within your Artha Money Account, provided that the Company will make the ultimate decision around the processing. The Company Administrator is responsible for your Account and Artha Money Cards associated with the Company. The Company Administrator has the ability to grant, restrict, suspend, or terminate your access to or use of the Artha Money Card or the Account.</p><p class="mt-2 text-sm text-paraColor">The Company and Company Administrator can also access information about you, access and retain information we have stored on its behalf, and limit your ability to edit, modify, delete, or use information associated with your use of the Services. Please note that if you delete information through your Account, we will retain and use information about you as necessary to comply with our legal obligations, resolve disputes, and enforce our agreements.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">12. Data Transfer to the United States.</h2><p class="mt-2 text-sm text-paraColor">If you are outside of the United States and submit your Personal Information to us, please be advised that your information will be transferred to, stored, and processed in the United States. Please be advised that U.S. law may not offer the same privacy protections as the law of your jurisdiction. If you visit our Sites and use our Services, or contact us from outside of the United States, please be advised that (i) any Personal Information you provide to us or that we automatically collect will be transferred to the United States; and (ii) by using our Sites or submitting Personal Information, you explicitly authorize its transfer to and subsequent processing in the United States in accordance with this Privacy Policy.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">13. Choices About Your Personal Information</h2><p class="mt-2 text-sm text-paraColor">We strive to provide you with choices regarding the Personal Information you provide to us. We have created mechanisms to provide you with the following control over your information:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Tracking Technologies and Advertising.</span>&nbsp;You can set your browser to refuse all or some browser cookies, or to alert you when cookies are being sent. If you disable or refuse cookies, please note that some parts of this site may then be inaccessible or not function properly.</li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Promotional Offers from the Company.</span>&nbsp;If you do not wish to have your email address or contact information used by the Company to promote our own or third parties'' products or services, you can opt-out by sending us an email stating your request to&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@artha.money">support@artha.money</a>. If we have sent you a promotional email, you may send us a return email asking to be omitted from future email distributions.</li></ul><p class="mt-2 text-sm text-paraColor">We do not control third parties'' collection or use of your information to serve interest-based advertising. However these third parties may provide you with ways to choose not to have your information collected or used in this way. You can opt out of receiving targeted ads from members of the Network Advertising Initiative ("NAI") on the NAI''s website.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">14. Contact Us</h2><p class="mt-2 text-sm text-paraColor">If you have any questions about this Privacy Policy, our data practices, or our compliance with applicable law, please contact us:&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@artha.money">support@artha.money</a></p><p class="mt-4 text-sm text-subTextColor font-semibold">Additional Disclosures for Nevada Residents</p><p class="mt-2 text-sm text-paraColor">If you are a resident of Nevada, you may submit requests directing us not to sell Personal Information, pursuant to Nev. Rev. Stat. 603A.340, that the business has collected or will collect about you. Nevada residents may submit a request relating to our compliance with Nevada law by contacting us at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@artha.money">support@artha.money</a>.</p><p class="mt-4 text-sm text-subTextColor font-semibold">Shine the Light.</p><p class="mt-2 text-sm text-paraColor">If you are a resident of California, pursuant to California Civil Code 1798.83, you may request (i) a list of the categories of Personal Information disclosed by us to third parties during the immediately preceding calendar year for those third parties'' own direct marketing purposes; and (ii) a list of the categories of third parties to whom we disclosed such information. To exercise a request, please write to us at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@artha.money">support@artha.money</a>&nbsp;and specify that you are making a "California Shine the Light Request." We may require additional information from you to allow us to verify your identity and are only required to respond to requests once during any calendar year.</p><p class="mt-4 text-sm text-subTextColor font-semibold">Additional Disclosures for Brazilian Residents</p><p class="mt-2 text-sm text-paraColor">If you are a resident of Brazil, you have certain rights regarding the processing of your Personal Information under Brazilian General Data Protection Law (“LGPD”).</p><p class="mt-2 text-sm text-paraColor">Subject to certain conditions, you have the right to obtain the following from us regarding the Personal Information that we collect and maintain about you:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">confirmation of processing;</li><li class="text-paraColor">access to information;</li><li class="text-paraColor">correction of incomplete;</li><li class="text-paraColor">inaccurate or out-of-date information;</li><li class="text-paraColor">the anonymization, blocking or deletion of unnecessary or excessive data processed in noncompliance with the LGPD;</li><li class="text-paraColor">the portability to another provider;</li><li class="text-paraColor">the deletion of information processed;</li><li class="text-paraColor">information on the entities to whom we have disclosed the data and the consequences of not providing consent for the processing; and</li><li class="text-paraColor">the review of decisions made exclusively on the basis of the automated processing of your Personal Information.</li></ul><p class="mt-2 text-sm text-paraColor">You have the right to withdraw consent for processing of your Personal Information. Please be advised that if you withdraw consent to the processing of your Personal Information for the purposes described in this Privacy Policy, we may not be able to provide you with some, or all, of our Services. In certain situations, we may continue to process your Personal Information after you withdraw your consent where may be required to do so, such as to comply with legal obligation to which we are subject.</p><p class="mt-2 text-sm text-paraColor">We rely on the following lawful bases to process your Personal Information: · valid consent; to fulfill our legitimate interests or those of a third party, such as a contractual arrangement with you, unless your fundamental rights outweigh those interests; · when we are required to comply with a regulatory or legal obligations or exercise our rights in legal, administrative, or arbitration proceedings.</p><p class="mt-2 text-sm text-paraColor">If you are a resident of Brazil and have a concern about the processing of your Personal Information, you have the right to lodge a complaint with the National Data Protection Authority (ANPD). You may exercise your data subject rights or the withdrawal of your consent for processing by emailing us at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@artha.money">support@artha.money</a></p></div></div></div>' where Code='CardsPrivacyPolicy' and AccountType='Business'







update Master.Products set Metadata='{"PhysicalCardActivate":[{"field":"CardLastFourDigits","label":"Card Last 4 Digits","isMandatory":"true","validation":"^[0-9]{4}$","fieldType":"string","maxLength":"4"},{"field":"ExpiryDate","label":"Expiry Date (MM/YY)","isMandatory":"true","validation":"^(0[1-9]|1[0-2])\\/([0-9]{2})$","fieldType":"string","maxLength":"5"}],"SetPinFlow":"API","CardViewFlow":"API"}' where Type='Cards' and Provider='Rain' and CardType='Physical'







---------------------------------------------- rapidz privacy policy ----------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsPrivacyPolicy' AND AccountType='Personal')
BEGIN
INSERT INTO Common.Template ( Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State,AccountType)
VALUES (NEWID(),'CardsPrivacyPolicy','Cards Privacy Policy','<div class="h-[500px] overflow-auto mt-8"><div class="mb-3"><h1 class="text-base font-semibold text-subTextColor">Privacy Policy - Last Updated :&nbsp;<span class="font-normal">May 9, 2025</span></h1><p class="text-sm text-paraColor mt-2">This Privacy Policy provides a description of how Third National collects, uses, and shares information about you as well as your rights and choices regarding such information. "Third National", "we", "our", and "us" refers to Third National, including its affiliates, successors, assigns, and subsidiaries, and "you" or "your" refers to the natural person interacting with us.</p><p class="text-sm text-paraColor mt-2">By accessing the Site or by applying for or using the Services, you represent that you have read and agree to be bound by this Privacy Policy, including consenting to our collection, use, and sharing of Personal Information. If you do not agree, please notify us in writing, close your Third National Account, delete any cookies you may have on your devices, and cease all use of the Services.</p><p class="text-sm text-paraColor mt-2">This Privacy Policy applies to the Third National website at&nbsp;<a href="https://3rdnational.com/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://3rdnational.com/</a>&nbsp;(including any subdomains or mobile applications of such sites) (the “Sites”) or use of any Services (as defined in the Dashboard Agreement). Any capitalized terms not defined herein will have the meaning assigned to them in the Dashboard Agreement or accompanying agreements including but not limited to the Card Terms, the Authorized User Agreement, the Privacy Policy, and the Bill Pay Agreement. This Privacy Policy does not apply to any other website operated by any third party.</p><p class="text-sm text-paraColor mt-2">We reserve the right to amend this Privacy Policy at any time. When we make changes to this Privacy Policy, they will be posted on this page and the “Last Updated” date, above, will be modified. Notwithstanding the foregoing, by continuing to use the Services, you agree to be bound by such amendments, additional obligations or restrictions.</p><p class="text-sm text-paraColor mt-2">If you are a Brazilian resident, please see the additional disclosures at the end of this Privacy Policy.</p></div><hr class="border border-StrokeColor mb-3"><div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">1. Introduction</h2><p class="text-sm text-paraColor mt-2">In general, this Privacy Policy explains:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">What information we collect, how we use it, and the choices you can make about the way your information is collected and used.</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">2. Information We Collect</h2><p class="text-sm text-subTextColor font-semibold mt-2">A. Information you provide to us</p><p class="text-sm text-paraColor mt-2">We collect information when you use or interact with our Services or Sites. This may include:</p><ol class="list-decimal pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor"><span class="font-semibold text-subTextColor">“Personal Information”</span>&nbsp;which means any information that identifies, relates to, describes, or could be reasonably linked to a particular consumer, device, or household. Examples include:<ul class="list-disc pl-6 text-sm mt-2 space-y-1"><li class="text-paraColor">First name, last name</li><li class="text-paraColor">Email address</li><li class="text-paraColor">Phone number</li><li class="text-paraColor">Date of Birth</li><li class="text-paraColor">Social Security Number, driver’s license, passport</li><li class="text-paraColor">Shipping address</li></ul></li><li class="text-paraColor"><span class="font-semibold text-subTextColor">“Company Information”</span>&nbsp;means any information relating to the Company using the Services. Examples include:<ul class="list-disc pl-6 text-sm mt-2 space-y-1"><li class="text-paraColor">Company name</li><li class="text-paraColor">Company address</li><li class="text-paraColor">Incorporation documents</li><li class="text-paraColor">Company jurisdiction</li><li class="text-paraColor">Company tax identification number</li><li class="text-paraColor">Company registration number</li><li class="text-paraColor">Beneficial owners</li><li class="text-paraColor">Wallet Address</li></ul></li></ol><p class="text-sm text-subTextColor font-semibold mt-4">B. Information we collect automatically from you</p><p class="text-sm text-paraColor mt-2">We or our vendors may automatically collect information when you use the Sites or Services.</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li>Your browser type</li><li>Your device type or OS</li><li>Your device location</li><li>Your IP address</li><li>Your interactions such as clicks, pages visited, session replay activities</li></ul><p class="text-sm text-subTextColor font-semibold mt-4">C. Information related to your use of Services</p><p class="text-sm text-paraColor mt-2">We may collect transactional information including:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li>Transaction amounts and types</li><li>Transaction dates and times</li><li>Merchants used with your Third National Card</li><li>Repayment history</li><li>Financial data</li></ul><p class="text-sm text-subTextColor font-semibold mt-4">D. Tracking & Cookie Data</p><p class="text-sm text-paraColor mt-2">Like many online services, we use cookies and tracking technologies. Third parties may also place cookies to collect identifiers, IP addresses, and interaction data.</p><p class="text-sm text-paraColor mt-2">Examples include:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li><strong>Session cookies:</strong>&nbsp;identify returning users.</li><li><strong>Tracking cookies:</strong>&nbsp;remember preferences.</li><li><strong>Security cookies:</strong>&nbsp;help prevent fraud.</li></ul><p class="text-sm text-paraColor mt-2">You may disable cookies in your browser settings, but some parts of the Sites may not function properly.</p><p class="text-sm text-subTextColor font-semibold mt-4">E. Information from third parties</p><p class="text-sm text-paraColor mt-2">We may receive additional information from credit bureaus, analytics providers, fraud detection services, and others.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">3. How We Use Information</h2><p class="text-sm text-paraColor mt-2">We collect and use information for business and commercial purposes in accordance with this Privacy Policy.</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">Assessing your eligibility to use the Services (identity verification, underwriting).</li><li class="text-paraColor">Supporting internal operations, including improving Services or developing new offerings.</li><li class="text-paraColor">Communicating with you (customer support, product updates, marketing).</li><li class="text-paraColor">Complying with legal obligations and internal policies.</li><li class="text-paraColor">Preventing or detecting fraud, unauthorized transactions, or policy violations.</li></ul><p class="text-sm text-paraColor mt-2">If you provide your email address, we may send promotional offers, service updates, or transactional messages. We may also receive confirmations when you open our emails to improve our communication effectiveness.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">4. Sharing Information</h2><p class="text-sm text-paraColor mt-2">We share your information in accordance with this Privacy Policy with:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">Service providers, vendors, and advisors, including Banking Partners, Issuers, and Third Party Providers.</li><li class="text-paraColor">Biometric verification providers (e.g., driver''s license/passport match). Their privacy policy:&nbsp;<a href="https://sumsub.com/privacy-notice-service/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://sumsub.com/privacy-notice-service/</a></li><li class="text-paraColor">Affiliates for everyday business operations.</li><li class="text-paraColor">Financing partners such as capital providers.</li><li class="text-paraColor">Issuers of your Third National Card.</li><li class="text-paraColor">Merchants and businesses where you use your Third National Card.</li><li class="text-paraColor">Third parties as part of due diligence for partnerships, financing, or business sale.</li><li class="text-paraColor">Government agencies, regulatory bodies, courts, and law enforcement where required by law.</li></ul><p class="text-sm text-paraColor mt-2">In the case of a merger, acquisition, or asset transfer, your Personal Information may be transferred to a successor entity.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">5. Aggregated or Anonymized Information</h2><p class="text-sm text-paraColor mt-2">We may share aggregated and anonymized information at any time without restriction, provided it cannot be linked back to any individual.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">6. Analytics and Advertising</h2><p class="text-sm text-paraColor mt-2">We use analytics services to understand how users access and interact with our Services. Portions of the site use Google Analytics:&nbsp;<a href="https://policies.google.com/technologies/partner-sites" target="_blank" class="text-primaryColor hover:text-primaryColor">https://policies.google.com/technologies/partner-sites</a>.</p><p class="text-sm text-paraColor mt-2">Third parties may use tracking technologies across time and services to associate devices and deliver ads. Please review their privacy policies for more details.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">7. Safeguarding Information</h2><p class="text-sm text-paraColor mt-2">We maintain reasonable safeguards to protect your information. However, no method of transmission or storage is completely secure.</p><p class="text-sm text-paraColor mt-2">You are responsible for maintaining the confidentiality of passwords associated with your account.</p><p class="text-sm text-paraColor mt-2">Notify us immediately if you believe your information has been compromised.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">8. Retention of Information</h2><p class="text-sm text-paraColor mt-2">We retain Personal Information as long as necessary to:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li>Provide the Services</li><li>Fulfill permitted uses under this Privacy Policy</li><li>Comply with legal or regulatory obligations</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">9. Children’s online privacy</h2><p class="text-sm text-paraColor mt-2">We do not knowingly collect Personal Information from children under the age of 13. If you believe a child has provided us information, contact us immediately.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">10. Do Not Track Signals</h2><p class="text-sm text-paraColor mt-2">Our Sites do not support Do Not Track (DNT) signals. For more information, visit:&nbsp;<a href="https://www.donottrack.us/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://www.donottrack.us/</a></p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">11. Company Account</h2><p class="text-sm text-paraColor mt-2">Your Third National Account is governed by agreements with the Company. The Company Administrator controls access, permissions, and data associated with your account.</p><p class="text-sm text-paraColor mt-2">If you delete information from your account, we may still retain necessary information to comply with legal obligations and resolve disputes.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">12. Data Transfer to the United States</h2><p class="text-sm text-paraColor mt-2">If you are outside the United States, your information will be transferred to and processed in the U.S., which may not offer the same data protection laws. By using the Sites, you consent to this transfer.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">13. Choices About Your Personal Information</h2><p class="text-sm text-paraColor mt-2">You have choices regarding how we use your information:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li><strong class="text-subTextColor">Tracking Technologies & Advertising:</strong>&nbsp;You can disable browser cookies, though some site functions may not work properly.</li><li><strong class="text-subTextColor">Promotional Emails:</strong>&nbsp;You may opt out by emailing&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a>.</li></ul><p class="text-sm text-paraColor mt-2">You may opt out of interest-based advertising via the Network Advertising Initiative (NAI).</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">14. Contact Us</h2><p class="text-sm text-paraColor mt-2">For questions regarding this Privacy Policy, contact:&nbsp;<a href="mailto:support@rapidz.money" class="text-primaryColor hover:text-primaryColor">support@rapidz.money</a></p><p class="text-sm text-subTextColor font-semibold mt-4">Additional Disclosures for Nevada Residents</p><p class="text-sm text-paraColor mt-2">Nevada residents may request that we do not sell their Personal Information by contacting:&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a></p><p class="text-sm text-subTextColor font-semibold mt-4">Shine the Light (California Residents)</p><p class="text-sm text-paraColor mt-2">California residents may request categories of Personal Information disclosed for direct marketing purposes by emailing:&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a>&nbsp;and specifying "California Shine the Light Request."</p><p class="text-sm text-subTextColor font-semibold mt-4">Additional Disclosures for Brazilian Residents</p><p class="text-sm text-paraColor mt-2">Under LGPD, Brazilian residents have rights including access, correction, anonymization, portability, deletion, and withdrawal of consent.</p><p class="text-sm text-paraColor mt-2">You may exercise these rights by emailing:&nbsp;<a href="mailto:info@3rdnational.com" class="text-primaryColor hover:text-primaryColor">info@3rdnational.com</a></p></div></div></div>',1,'CardsPrivacyPolicy','CardsPrivacyPolicy','CardsPrivacyPolicy',null,null,null,'Personal')
END


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'CardsE-SignConsent' AND AccountType='Personal')
BEGIN
INSERT INTO Common.Template ( Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State,AccountType)
VALUES (NEWID(),'CardsE-SignConsent','Cards E-Sign Consent','<div class="h-[500px] overflow-auto mt-8"><div class="mb-3"><h1 class="text-base font-semibold text-subTextColor">E-Sign &amp; Electronic Communications Notice - Last Updated :&nbsp;<span class="font-normal">October 17, 2024</span></h1><p class="text-sm text-paraColor mt-2">YOUR CONSENT TO ELECTRONIC DELIVERY ("Consent Statement")</p><p class="text-sm text-paraColor mt-2">You are applying for an Rapidz Card also referred as Rapidz Money. If you consent to this Consent Statement for this Program, it applies even if you do not obtain (or are not offered) an Rapidz Money Card.</p><p class="text-sm text-paraColor mt-2">Your affirmative consent to this E-sign &amp; Electronic Communications Notice (“Consent”) permits Us to provide you such Communications electronically, enables you to sign and authorize Communications electronically through the use of the Dashboard or API''s provided by Rapidz Money (the “Dashboard”, "Platform" or “Service”), and allows Rapidz Money and its partners to collect such e-signings. If you do not consent to electronic delivery of Communications, you will not be able to use the Service. By registering for an Rapidz Money Account, applying for a card, or accessing Rapidz Money Dashboard, you agree that such registration constitutes your electronic signature, and you consent to us providing notices to you, your Company Administrators, and Company Users, including in each case those required by law, and you shall ensure that all Company Administrators and Company Users consent to receiving User Notifications, electronically. You understand that this consent has the same legal effect as a physical signature.</p><p class="text-sm text-paraColor mt-2">You have the right to receive legal disclosures, notices, and communications (together, the "Covered Items") in paper form by mail. We may instead provide these Covered Items to you electronically if you: give us your Consent to do so and satisfy the System Requirements below. For purposes of this Consent Statement, the Covered Items include all servicing and collection communications on your account, as well as all legal disclosures, notices and communications that Rapidz Money is required to provide in writing regarding the account.</p><p class="text-sm text-paraColor mt-2">In this Consent Statement, “we,” “us,” and “our” refer to: Third National, Inc and our service providers.</p></div><hr class="border border-StrokeColor mb-3"><div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Duration of Consent</h2><p class="text-sm text-paraColor mt-2">Your Consent will remain effective until: (1) you or we have terminated the Program or your Card; (2) you opt-out of electronic communications. If you terminate your Card, your Consent will still continue with respect to the pre-termination rights of Rapidz Money (including rights created by your Consent to this Consent Statement). See your cardholder agreement for information on how to terminate your Card.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Methods of Providing Covered Items</h2><p class="text-sm text-paraColor mt-2">In this document, "provide" means to deliver, make available, send, notify or similar term. We may provide the Covered Items electronically through files, including those in PDF format, downloaded from our website. It is your responsibility to review the Covered Items promptly, so you can take appropriate action.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Access to Paper Copies</h2><p class="text-sm text-paraColor mt-2">You may make copies of the Covered Items by using the "print" or "save" functionality of the application in which you are viewing the Covered Items (e.g. Web browser, Adobe® Reader® software). We retain copies of the Covered Items for the time periods required by law and will provide you with copies upon request within those time periods. We do not necessarily retain copies for longer than is required by law. Save or print copies of Covered Items to ensure you have them when needed.</p><p class="text-sm text-paraColor mt-2">You may request a paper copy at no cost of any Covered Item by calling us at&nbsp;<span class="font-medium">+65 90045838</span>, emailing us at&nbsp;<a href="mailto:support@rapidz.money" class="text-primaryColor hover:text-primaryColor">support@rapidz.money</a>.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Our Right to Send Paper</h2><p class="text-sm text-paraColor mt-2">We reserve the right to provide the Covered Items in paper form at all times at our discretion even if you have given us Consent to provide it electronically. For example, but without limitation, we may do this if we have a system outage or if we suspect fraud.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Hardware and Software Requirements</h2><p class="text-sm text-paraColor mt-2">To access and retain the Covered Items, you must have a computing or communications device with:</p><ul class="list-disc pl-6 text-sm mt-2 space-y-2"><li class="text-paraColor">Working Internet access</li><li class="text-paraColor">A Web browser that supports 128-bit encryption (we support the latest version of Chrome®, Firefox®, Microsoft Edge®, or Safari®)</li><li class="text-paraColor">16 MB of available memory (32 MB of RAM recommended)</li><li class="text-paraColor">A program that can view, save and print PDF files (such as Adobe® Reader® 4.0 or higher)</li></ul><p class="text-sm text-paraColor mt-2">You can download Adobe® Reader® by clicking here (clicking will open another browser window and take you to Adobe''s website). By providing us your Consent, you confirm you meet all of the above System Requirements.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Withdrawing Consent</h2><p class="text-sm text-paraColor mt-2">You are free to withdraw Your Consent at any time and at no charge to you. If you do withdraw Your Consent prior to the approval of your application, this will prevent you from receiving credit from us over the Internet. If at any time you wish to withdraw Your Consent, you may do this by emailing us at&nbsp;<a href="mailto:support@rapidz.money" class="text-primaryColor hover:text-primaryColor">support@rapidz.money</a>. If you decide to withdraw Your Consent, the legal effectiveness, validity and/or enforceability of any prior electronic Disclosures will not be affected.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">Acknowledging Ability to Access and Consenting to Electronic Communications</h2><p class="text-sm text-paraColor mt-2">By confirming that you have read and agreed to these terms, you are confirming that (1) you have access to a computer system that meets the requirements set forth above; (2) you agree to receive Covered Items electronically; and (3) you are able to access and print or store information presented to you.</p></div></div></div>',1,'CardsE-SignConsent','CardsE-SignConsent','CardsE-SignConsent',null,null,null,'Personal')
END



update Common.Template set TemplateContent='<div class="h-[500px] overflow-auto mt-8"><div class="mb-3"><h1 class="text-base font-semibold text-subTextColor">Privacy Policy - Last Updated :&nbsp;<span class="font-normal">January 15, 2024</span></h1><p class="text-sm text-paraColor">This Privacy Policy provides a description of how Rapidz Money collects, uses, and shares information about you as well as your rights and choices regarding such information. "Rapidz Money", "we", "our", and "us" refers to Signify Holdings, Inc., including its affiliates, successors, assigns, and subsidiaries, and "you" or "your" refers to the natural person interacting with us.</p><p class="mt-2 text-sm text-paraColor">By accessing the Site or by applying for or using the Services, you represent that you have read and agree to be bound by this Privacy Policy, including consenting to our collection, use, and sharing of Personal Information. If you do not agree, please notify us in writing, close your Rapidz Money Account, delete any cookies you may have on your devices, and cease all use of the Services.</p><p class="mt-2 text-sm text-paraColor">This Privacy Policy applies to the Rapidz Money website at&nbsp;<a href="https://www.rapidz.money/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://www.rapidz.money/</a>&nbsp;(including any subdomains or mobile applications of such sites) (the “Sites”) or use of any Services (as defined in the Dashboard Agreement). Any capitalized terms not defined herein will have the meaning assigned to them in the Dashboard Agreement or accompanying agreements including but not limited to the Card Terms, the Authorized User Agreement, the Privacy Policy, and the Bill Pay Agreement. This Privacy Policy does not apply to any other website operated by any third party.</p><p class="mt-2 text-sm text-paraColor">We reserve the right to amend this Privacy Policy at any time. When we make changes to this Privacy Policy, they will be posted on this page and the “Last Updated” date, above, will be modified. Notwithstanding the foregoing, by continuing to use the Services, you agree to be bound by such amendments, additional obligations or restrictions.</p><p class="mt-2 text-sm text-paraColor">If you are a Brazilian resident, please see the additional disclosures at the end of this Privacy Policy.</p></div><hr class="border border-StrokeColor mb-3"><div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">1. Introduction</h2><p class="mt-2 text-sm text-paraColor">In general, this Privacy Policy explains:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">What information we collect, how we use it, and the choices you can make about the way your information is collected and used.</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">2. Information We Collect</h2><p class="mt-2 text-sm text-subTextColor font-semibold">A. Information you provide to us</p><p class="mt-2 text-sm text-paraColor">We collect information when you use or interact with our Services or Sites. This may include:</p><ol class="mt-2 space-y-2 text-sm list-decimal pl-6"><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">“Personal Information”</span>&nbsp;which means any information that identifies, relates to, describes, is reasonably capable of being associated with, or could be reasonably linked, directly or indirectly, with a particular consumer, device, or household. Examples include:<ul class="mt-2 space-y-1 text-sm list-disc pl-6"><li class="text-paraColor">First name, last name</li><li class="text-paraColor">Email address</li><li class="text-paraColor">Phone number</li><li class="text-paraColor">Date of Birth</li><li class="text-paraColor">Social Security Number, driver’s license, and / or passport as needed for account creation</li><li class="text-paraColor">Shipping address</li></ul></li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">“Company Information”</span>&nbsp;which means any information related to, or identifying, the Company which is using the Services. Examples include:<ul class="mt-2 space-y-1 text-sm list-disc pl-6"><li class="text-paraColor">Company name</li><li class="text-paraColor">Company address</li><li class="text-paraColor">Formation or other incorporation documents</li><li class="text-paraColor">Company jurisdiction</li><li class="text-paraColor">Company tax identification number</li><li class="text-paraColor">Company registration number</li><li class="text-paraColor">Beneficial owners</li><li class="text-paraColor">Wallet Address</li></ul></li></ol><p class="mt-4 text-sm text-subTextColor font-semibold">B. Information we collect automatically from you</p><p class="mt-2 text-sm text-paraColor">We or our vendors or service providers may also automatically collect information when you use the Sites or the Services to, for example, protect against fraud or to improve our products, Services, and user experience.</p><p class="mt-2 text-sm text-paraColor">This information can include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Your browser type;</li><li class="text-paraColor">Your device type or operating system;</li><li class="text-paraColor">Your device’s location and other information sent by your device;</li><li class="text-paraColor">Your device’s IP address;</li><li class="text-paraColor">Your interaction with the Site or the Services, such as number of clicks, landing pages and pages viewed. We utilize session replay software to capture this information, and by using the Site or the Services you consent to our capture and use of this information.</li></ul><p class="mt-4 text-sm text-subTextColor font-semibold">C. Information we collect from you with respect to your use of the Services.</p><p class="mt-2 text-sm text-paraColor">We may collect or have access to transactional information about your use of the Services.</p><p class="mt-2 text-sm text-paraColor">This information can include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Amount, type, and size of transactions or purchase details</li><li class="text-paraColor">Date and time of transactions</li><li class="text-paraColor">Merchants where you have transacted using a Rapidz Money Card</li><li class="text-paraColor">Repayment history</li><li class="text-paraColor">Financial data</li></ul><p class="mt-4 text-sm text-subTextColor font-semibold">D. Tracking and Cookie Data</p><p class="mt-2 text-sm text-paraColor">Like many online services, we may use cookies or other tracking technologies to collect information about you. In addition, third parties may place cookies on your device to enable the collection of certain device identifier information, IP address, and information about your interactions with the Site and the Services. Cookies are small pieces of data placed on your computer, phone, or similar device when you use that device to visit the Sites or use our Services.</p><p class="mt-2 text-sm text-paraColor">Examples of cookies we may use:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Session cookies:</span>&nbsp;Session cookies help us recognize users who visit our Sites.</li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Tracking cookies:</span>&nbsp;Tracking cookies help us remember preferences and other settings.</li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Security cookies:</span>&nbsp;Security cookies help us prevent fraud.</li></ul><p class="mt-2 text-sm text-paraColor">You can decide whether to accept cookies through your internet browser’s settings. Most browsers have an option for turning off the cookie feature, which will prevent your browser from accepting new cookies. If you do not accept cookies, however, you may not be able to use some or all portions of our Sites.</p><p class="mt-4 text-sm text-subTextColor font-semibold">E. Information that we may collect from third parties</p><p class="mt-2 text-sm text-paraColor">We may also supplement any of the information that you provide to us or that we obtain with information that we receive from third parties, such as credit bureaus, data providers, fraud detection services and data analytics providers. Some of these third parties may obtain your Personal Information through your use of the Sites or the Services, and other third parties may already have your Personal Information that they then share with us.</p><p class="mt-2 text-sm text-paraColor">We do not control these third parties'' tracking technologies or how they may be used. If you have any questions about an advertisement or other targeted content, you should contact the responsible provider directly. For information about how you can opt out of receiving targeted advertising from many providers, see the “Choices About Your Personal Information” section.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">3. How We Use Information</h2><p class="mt-2 text-sm text-paraColor">We collect and use information for business and commercial purposes in accordance with the practices described in this Privacy Policy. Our business purposes for collecting and using information include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Helping us assess your eligibility to use the Services. Examples include verifying your identity or underwriting you for a Rapidz Money Account through Rapidz Money.</li><li class="text-paraColor">Supporting our internal business operations. Examples include maintaining your Rapidz Money Account with us or improving our Services or products or building new products or services.</li><li class="text-paraColor">Contacting or communicating with you. Examples include providing customer services to you or marketing our products and services.</li><li class="text-paraColor">Complying with our own policies and procedures. Examples include complying with our obligations under applicable law, regulation, or other legal process or complying with our contractual or audit obligations.</li><li class="text-paraColor">Preventing and detecting potentially fraudulent or unauthorized transactions, breach of policies or terms, and threats of harm.</li></ul><p class="mt-2 text-sm text-paraColor">As described above, we may communicate with you if you’ve provided us the means to do so. For example, if you’ve given us your email address (either directly or through the Company), we may send you promotional email offers or email you about your use of the Services. Also, we may receive a confirmation when you open an email from us, which helps us improve the Services.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">4. Sharing Information</h2><p class="mt-2 text-sm text-paraColor">We share information we collect, including information that identifies you, in accordance with the practices described in this Privacy Policy. The categories of parties with whom we share information include:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Service providers, vendors, and advisors. For example, we may share your Personal Information or Company Information with third parties who provide services or products to us and/or who help us provide the Services to you, including our Banking Partners, the Issuer, or Third Party Providers. Such service providers may further require your consent to obtain your Personal Information.</li><li class="text-paraColor">In connection with verifying your identity, we utilize a service provider that collects and uses biometric information from your driver’s license and / or passport photo to match against your image. This biometric information is held by the service provider pursuant to its privacy policy, which can be found here:&nbsp;<a href="https://sumsub.com/privacy-notice-service/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://sumsub.com/privacy-notice-service/</a>.</li><li class="text-paraColor">Our affiliates for everyday business purposes.</li><li class="text-paraColor">Our financing partners such as sources of debt or equity capital.</li><li class="text-paraColor">Issuers of your Rapidz Money Card.</li><li class="text-paraColor">Merchants and businesses with whom you transact or use your Rapidz Money Card.</li><li class="text-paraColor">A third party as part of any due diligence process in relation to a partnership, financing arrangement, or potential purchase of Rapidz Money or its assets provided such party agrees to use such information only for such particular purpose.</li><li class="text-paraColor">Federal or state regulatory bodies, government agencies, courts, law enforcement officials, courts, or any other judicial body as required by law or to protect our legal rights.</li></ul><p class="mt-2 text-sm text-paraColor">In the event of a merger, acquisition, or other sale or transfer of any or all of our assets, your Personal Information may be transferred to a buyer or other successor of our business. If that happens, we may not be able to limit how such other party may use or further transfer your information.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">5. Aggregated or Anonymized Information</h2><p class="mt-2 text-sm text-paraColor">We may share aggregated and/or anonymized information with any third parties at any time and without restriction to the extent such information cannot be linked back to any identifiable person.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">6. Analytics and Advertising</h2><p class="mt-2 text-sm text-paraColor">We may use analytics services to help us understand how users access and use the Services. Portions of the Site use Google Analytics. To learn more about Google Analytics, visit&nbsp;<a href="https://policies.google.com/technologies/partner-sites" target="_blank" class="text-primaryColor hover:text-primaryColor">https://policies.google.com/technologies/partner-sites</a>. As part of this process, we may incorporate tracking technologies into our own Services (including our Sites and emails) as well as into our ads displayed on other sites and services. Some of these tracking technologies may track your activities across time and services for purposes of associating the different devices you use, and delivering relevant ads and/or other content to you.</p><p class="mt-2 text-sm text-paraColor">Third parties independently decide how to process your information. As we do not control these third parties, we encourage you to familiarize yourself with and consult their privacy policies and terms of use.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">7. Safeguarding Information</h2><p class="mt-2 text-sm text-paraColor">We maintain reasonable safeguards designed to ensure the protection of your information from unauthorized access or use. However, while we strive to protect your information, we cannot guarantee or warrant the security of any information you transmit to our Sites.</p><p class="mt-2 text-sm text-paraColor">The safety and security of your information also depends on you. Where we have given you (or where you have chosen) a password for access to certain parts of our Sites, you are responsible for keeping this password confidential. We ask you not to share your password with anyone.</p><p class="mt-2 text-sm text-paraColor">Please notify us immediately if you believe your information with Rapidz Money has been compromised in any way.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">8. Retention of Information</h2><p class="mt-2 text-sm text-paraColor">We will retain your Personal Information as long as permitted by our internal data retention policies, or applicable law, and as long as necessary in order to:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">Provide the Services to you.</li><li class="text-paraColor">Use for any of the purposes permitted by this Privacy Policy.</li><li class="text-paraColor">To comply with any legal or regulatory requirements.</li></ul></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">9. Children’s online privacy</h2><p class="mt-2 text-sm text-paraColor">Protecting children on the Internet is very important to Rapidz Money. For that reason, we do not knowingly solicit or collect Personal Information from anyone under the age of thirteen (13), and no part of the Sites is intended to attract anyone under the age of thirteen (13). If you believe that a child under the age of thirteen (13) may have provided us Personal Information to us, please contact us immediately at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@rapidz.money">support@rapidz.money</a>.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">10. Do Not Track Signals</h2><p class="mt-2 text-sm text-paraColor">At this time, our Sites do not support Do Not Track (“DNT”). DNT is a privacy preference you can set in your web browser to indicate that you do not want certain information about your web page visits tracked and collected across the Sites. For more details, including how to turn on Do Not Track, visit&nbsp;<a href="https://www.donottrack.us/" target="_blank" class="text-primaryColor hover:text-primaryColor">https://www.donottrack.us/</a>.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">11. Company Account</h2><p class="mt-2 text-sm text-paraColor">The information in your Rapidz Money Account is governed by our agreements with the Company. You may access, update, or delete certain information within your Rapidz Money Account, provided that the Company will make the ultimate decision around the processing. The Company Administrator is responsible for your Account and Rapidz Money Cards associated with the Company. The Company Administrator has the ability to grant, restrict, suspend, or terminate your access to or use of the Rapidz Money Card or the Account.</p><p class="mt-2 text-sm text-paraColor">The Company and Company Administrator can also access information about you, access and retain information we have stored on its behalf, and limit your ability to edit, modify, delete, or use information associated with your use of the Services. Please note that if you delete information through your Account, we will retain and use information about you as necessary to comply with our legal obligations, resolve disputes, and enforce our agreements.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">12. Data Transfer to the United States.</h2><p class="mt-2 text-sm text-paraColor">If you are outside of the United States and submit your Personal Information to us, please be advised that your information will be transferred to, stored, and processed in the United States. Please be advised that U.S. law may not offer the same privacy protections as the law of your jurisdiction. If you visit our Sites and use our Services, or contact us from outside of the United States, please be advised that (i) any Personal Information you provide to us or that we automatically collect will be transferred to the United States; and (ii) by using our Sites or submitting Personal Information, you explicitly authorize its transfer to and subsequent processing in the United States in accordance with this Privacy Policy.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">13. Choices About Your Personal Information</h2><p class="mt-2 text-sm text-paraColor">We strive to provide you with choices regarding the Personal Information you provide to us. We have created mechanisms to provide you with the following control over your information:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Tracking Technologies and Advertising.</span>&nbsp;You can set your browser to refuse all or some browser cookies, or to alert you when cookies are being sent. If you disable or refuse cookies, please note that some parts of this site may then be inaccessible or not function properly.</li><li class="text-paraColor"><span class="text-subTextColor text-sm font-semibold">Promotional Offers from the Company.</span>&nbsp;If you do not wish to have your email address or contact information used by the Company to promote our own or third parties'' products or services, you can opt-out by sending us an email stating your request to&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@rapidz.money">support@rapidz.money</a>. If we have sent you a promotional email, you may send us a return email asking to be omitted from future email distributions.</li></ul><p class="mt-2 text-sm text-paraColor">We do not control third parties'' collection or use of your information to serve interest-based advertising. However these third parties may provide you with ways to choose not to have your information collected or used in this way. You can opt out of receiving targeted ads from members of the Network Advertising Initiative ("NAI") on the NAI''s website.</p></div><div class="py-4"><h2 class="text-base font-semibold text-subTextColor">14. Contact Us</h2><p class="mt-2 text-sm text-paraColor">If you have any questions about this Privacy Policy, our data practices, or our compliance with applicable law, please contact us:&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@rapidz.money">support@rapidz.money</a></p><p class="mt-4 text-sm text-subTextColor font-semibold">Additional Disclosures for Nevada Residents</p><p class="mt-2 text-sm text-paraColor">If you are a resident of Nevada, you may submit requests directing us not to sell Personal Information, pursuant to Nev. Rev. Stat. 603A.340, that the business has collected or will collect about you. Nevada residents may submit a request relating to our compliance with Nevada law by contacting us at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@rapidz.money">support@rapidz.money</a>.</p><p class="mt-4 text-sm text-subTextColor font-semibold">Shine the Light.</p><p class="mt-2 text-sm text-paraColor">If you are a resident of California, pursuant to California Civil Code 1798.83, you may request (i) a list of the categories of Personal Information disclosed by us to third parties during the immediately preceding calendar year for those third parties'' own direct marketing purposes; and (ii) a list of the categories of third parties to whom we disclosed such information. To exercise a request, please write to us at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@rapidz.money">support@rapidz.money</a>&nbsp;and specify that you are making a "California Shine the Light Request." We may require additional information from you to allow us to verify your identity and are only required to respond to requests once during any calendar year.</p><p class="mt-4 text-sm text-subTextColor font-semibold">Additional Disclosures for Brazilian Residents</p><p class="mt-2 text-sm text-paraColor">If you are a resident of Brazil, you have certain rights regarding the processing of your Personal Information under Brazilian General Data Protection Law (“LGPD”).</p><p class="mt-2 text-sm text-paraColor">Subject to certain conditions, you have the right to obtain the following from us regarding the Personal Information that we collect and maintain about you:</p><ul class="mt-2 space-y-2 text-sm list-disc pl-6"><li class="text-paraColor">confirmation of processing;</li><li class="text-paraColor">access to information;</li><li class="text-paraColor">correction of incomplete;</li><li class="text-paraColor">inaccurate or out-of-date information;</li><li class="text-paraColor">the anonymization, blocking or deletion of unnecessary or excessive data processed in noncompliance with the LGPD;</li><li class="text-paraColor">the portability to another provider;</li><li class="text-paraColor">the deletion of information processed;</li><li class="text-paraColor">information on the entities to whom we have disclosed the data and the consequences of not providing consent for the processing; and</li><li class="text-paraColor">the review of decisions made exclusively on the basis of the automated processing of your Personal Information.</li></ul><p class="mt-2 text-sm text-paraColor">You have the right to withdraw consent for processing of your Personal Information. Please be advised that if you withdraw consent to the processing of your Personal Information for the purposes described in this Privacy Policy, we may not be able to provide you with some, or all, of our Services. In certain situations, we may continue to process your Personal Information after you withdraw your consent where may be required to do so, such as to comply with legal obligation to which we are subject.</p><p class="mt-2 text-sm text-paraColor">We rely on the following lawful bases to process your Personal Information: · valid consent; to fulfill our legitimate interests or those of a third party, such as a contractual arrangement with you, unless your fundamental rights outweigh those interests; · when we are required to comply with a regulatory or legal obligations or exercise our rights in legal, administrative, or arbitration proceedings.</p><p class="mt-2 text-sm text-paraColor">If you are a resident of Brazil and have a concern about the processing of your Personal Information, you have the right to lodge a complaint with the National Data Protection Authority (ANPD). You may exercise your data subject rights or the withdrawal of your consent for processing by emailing us at&nbsp;<a class="text-primaryColor hover:text-primaryColor" href="mailto:support@rapidz.money">support@rapidz.money</a></p></div></div></div>' where Code='CardsPrivacyPolicy' and AccountType='Business'



update Common.Template set TemplateContent='<div class="space-y-4"><p class="text-subTextColor text-base font-semibold">E-Sign & Electronic Communications Notice</p><p class="text-subTextColor text-base font-semibold">Last updated:<span class="font-normal text-paraColor">October 17, 2024</span></p><p class="text-subTextColor text-base font-semibold">YOUR CONSENT TO ELECTRONIC DELIVERY ("Consent Statement")</p><p class="text-paraColor text-sm">You are applying for an Rapidz Card also referred as Rapidz Money. If you consent to this Consent Statement for this Program, it applies even if you do not obtain (or are not offered) a Rapidz Money Card.</p><p class="text-paraColor text-sm">Your affirmative consent to this E-sign & Electronic Communications Notice (“Consent”) permits Us to provide you such Communications electronically, enables you to sign and authorize Communications electronically through the use of the Dashboard or API''s provided by Rapidz Money (the "Dashboard", "Platform" or "Service"), and allows Rapidz Money and it''s partners to collect such e-signings. If you do not consent to electronic delivery of Communications, you will not be able to use the Service.</p><p class="text-paraColor text-sm">By registering for a Rapidz Money Account, applying for a card, or accessing Rapidz Money Dashboard, you agree that such registration constitutes your electronic signature, and you consent to us providing notices to you, your Company Administrators, and Company Users, including in each case those required by law, and you shall ensure that all Company Administrators and Company Users consent to receiving User Notifications, electronically. You understand that this consent has the same legal effect as a physical signature.</p><p class="text-subTextColor text-base font-semibold">Duration of Consent</p><p class="text-paraColor text-sm">Your Consent will remain effective until: (1) you or we have terminated the Program or your Card; (2) you opt-out of electronic communications. If you terminate your Card, your Consent will still continue with respect to the pre-termination rights of Rapidz Money (including rights created by your Consent to this Consent Statement). See your cardholder agreement for information on how to terminate your Card.</p><p class="text-subTextColor text-base font-semibold">Hardware and Software Requirements</p><p class="text-paraColor text-sm">To access and retain the Covered Items, you must have a computing or communications device with:</p><ul class="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6"><li>working Internet access</li><li>a Web browser that supports 128-bit encryption (we support the latest version of Chrome, Firefox®, Microsoft Edge®, or Safari®)</li><li>16 MB of available memory (32 MB of RAM recommended) and</li><li>a program that can view, save and print PDF files (such as Adobe® Reader® 4.0 or higher).</li></ul><p class="text-subTextColor text-base font-semibold">Acknowledging Ability to Access and Consenting to Electronic Communications.</p><p class="text-paraColor text-sm">By confirming that you have read and agreed to these terms, you are confirming that (1) you have access to a computer system that meets the requirements set forth above; (2) you agree to receive Covered Items electronically; and (3) you are able to access and print or store information presented to you.</p></div>' where Code='CardsE-SignConsent' and AccountType='Business'



IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'Common' AND TABLE_NAME = 'CardLimitHistory')
BEGIN 
    CREATE TABLE [Common].[CardLimitHistory]
	(
		[Id] [uniqueidentifier] NOT NULL,
	    [CustomerId] [uniqueidentifier] NOT NULL,
		[CardId] [uniqueidentifier] NOT NULL,
		[LimitAmount] DECIMAL(36,18) NULL,
		[LimitType]	[nvarchar](100)  NULL,		
		[Status] [int] NULL,
		[CreatedBy] [nvarchar](100) NULL,
		[CreatedDate] [datetime2](7) NOT NULL,
		[ModifiedBy] [nvarchar](100) NULL,
		[ModifiedDate] [datetime2](7) NULL,	
		CONSTRAINT [PK_CardLimitHistory_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    )
END
GO


if exists(select 1 from Security.RolePermission where AppName='Customer' and FeatureName='Cards')
begin 
update Security.RolePermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"My Cards","IsEnabled":true,"Icon":"","Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Assign Card","IsEnabled":true,"Icon":"assigncard-permission"},{"Name":"Top Up","IsEnabled":true,"Icon":"topup-permission"},{"Name":"Freeze","IsEnabled":true,"Icon":"freeze-permission"},{"Name":"View Card","IsEnabled":true,"Icon":"viewcard-permission"},{"Name":"Set Pin","IsEnabled":true,"Icon":"setpin-permission"},{"Name":"Show Pin","IsEnabled":true,"Icon":"showpin-permission"},{"Name":"Set Limit","IsEnabled":true,"Icon":"setlimit-permission"}]},{"Name":"Apply Cards","IsEnabled":true,"Icon":"","Actions":null}]}' where AppName='Customer' and FeatureName='Cards'
end;


IF EXISTS (SELECT 1 FROM sys.columns  WHERE Name = 'Metadata' AND Object_ID = OBJECT_ID('Master.Products'))
BEGIN
    ALTER TABLE Master.Products ALTER COLUMN Metadata NVARCHAR(MAX);
END


update Master.Products set Metadata = '{"PhysicalCardActivate":[{"field":"linkcardnumber","label":"Linking Card Name","isMandatory":"true","validation":"^[0-9]{16}$","fieldType":"string","maxLength":"16"},{"field":"envelopenumber","label":"Member Number","isMandatory":"true","validation":"^(0[1-9]|1[0-2])\\/([0-9]{2})$","fieldType":"string","maxLength":"5"},{"field":"handHoldingIdPhoto","label":"Hand Holding ID Photo","isMandatory":"false","validation":null,"fieldType":"upload","maxLength":null}],"SetPinFlow":"API","CardViewFlow":"API","CardLimitTypes":[{"limitType":"DailyLimit","displayName":"Daily Limit","min":100,"max":5000,"limitAmount":3000,"isEditable":true,"remainingLimit":1750,"resetAt":"2025-12-05T00:00:00Z"},{"limitType":"MonthlyLimit","displayName":"Monthly Limit","min":500,"max":20000,"limitAmount":15000,"isEditable":true,"remainingLimit":1750,"resetAt":"2025-12-05T00:00:00Z"}]}' where Type='cards' and CardType='Physical'


update Master.Products set Metadata = '{"CardLimitTypes":[{"limitType":"DailyLimit","displayName":"Daily Limit","min":100,"max":5000,"limitAmount":3000,"isEditable":true,"remainingLimit":1750,"resetAt":"2025-12-05T00:00:00Z"},{"limitType":"MonthlyLimit","displayName":"Monthly Limit","min":500,"max":20000,"limitAmount":15000,"isEditable":true,"remainingLimit":1750,"resetAt":"2025-12-05T00:00:00Z"}]}' where Type='cards' and CardType='Virtual'


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'MonthlyLimit') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add MonthlyLimit Decimal(36,18)  null
end

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'ATMWithdrawalLimit') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add ATMWithdrawalLimit Decimal(36,18)  null
end

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'IsLimitSet') AND Object_ID = Object_ID(N'Master.Products'))
BEGIN
alter table Master.Products add IsLimitSet bit null
end


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'HoldAmount') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
BEGIN
alter table Member.CustomerWallet add HoldAmount decimal(36,18) 
end

if exists(select 1 from Security.RolePermission where AppName='Customer' and ScreenName='Cards' and FeatureName='Cards')
begin 
update Security.RolePermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}],"Tabs":[{"Name":"My Cards","IsEnabled":true,"Icon":"","Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Assign Card","IsEnabled":true,"Icon":"assigncard-permission"},{"Name":"Top Up","IsEnabled":true,"Icon":"topup-permission"},{"Name":"Freeze","IsEnabled":true,"Icon":"freeze-permission"},{"Name":"View Card","IsEnabled":true,"Icon":"viewcard-permission"},{"Name":"Set Pin","IsEnabled":true,"Icon":"setpin-permission"},{"Name":"Show Pin","IsEnabled":true,"Icon":"showpin-permission"},{"Name":"Withdraw","IsEnabled":true,"Icon":"withdraw-permission"}]},{"Name":"Apply Cards","IsEnabled":true,"Icon":"","Actions":null}]}' where AppName='Customer' and ScreenName='Cards' and FeatureName='Cards'
end;


IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'HoldAmount') AND Object_ID = Object_ID(N'ember.CustomerWalletMaster'))
BEGIN
Alter table Member.CustomerWalletMaster add HoldAmount decimal(36,18)
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'CreatedDate') AND Object_ID = Object_ID(N'Common.CardLimitHistory'))
BEGIN
alter table [Common].[CardLimitHistory] add  CreatedDate DATETIME2(2) null  
END

IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'LimitAmount') AND Object_ID = Object_ID(N'Common.CardLimitHistory'))
BEGIN
alter table [Common].[CardLimitHistory] add  LimitAmount Decimal(36,18) 
END
 
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'LimitType') AND Object_ID = Object_ID(N'Common.CardLimitHistory'))
BEGIN
alter table [Common].[CardLimitHistory] add  LimitType Nvarchar(50) 
END

update Master.Products set Metadata = '{"PhysicalCardActivate":[{"field":"linkcardnumber","label":"Linking Card Name","isMandatory":"true","validation":"^[0-9]{16}$","fieldType":"string","maxLength":"16"},{"field":"envelopenumber","label":"Member Number","isMandatory":"true","validation":"^[A-Za-z0-9]+$","fieldType":"string","maxLength":"13"}],"SetPinFlow":"IFrame","CardViewFlow":"IFrame","CardLimitTypes":[{"limitType":"DailyLimit","displayName":"Daily Limit","min":null,"max":null,"limitAmount":3000,"isEditable":true,"remainingLimit":1750,"resetAt":"2025-12-05T00:00:00Z"},{"limitType":"MonthlyLimit","displayName":"Monthly Limit","min":null,"max":null,"limitAmount":15000,"isEditable":true,"remainingLimit":1750,"resetAt":"2025-12-05T00:00:00Z"},{"limitType":"YearlyLimit","displayName":"Yearly Limit","min":null,"max":null,"limitAmount":100000,"isEditable":true,"remainingLimit":85000,"resetAt":"2025-12-31T00:00:00Z"},{"limitType":"LifetimeLimit","displayName":"Lifetime Limit","min":null,"max":null,"limitAmount":500000,"isEditable":true,"remainingLimit":320000,"resetAt":"2025-12-31T00:00:00Z"},{"limitType":"PerTransactionLimit","displayName":"Per Transaction Limit","min":null,"max":null,"limitAmount":5000,"isEditable":true,"remainingLimit":5000,"resetAt":"2025-12-31T00:00:00Z"}]}' where Type='cards' and Provider='straitsx'


if not exists(select 1 from sys.columns where name in( N'YearlyLimit') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
begin
alter table Member.CustomerWallet add YearlyLimit decimal(36,18)  null
end

if not exists(select 1 from sys.columns where name in( N'LifetimeLimit') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
begin
alter table Member.CustomerWallet add LifetimeLimit decimal(36,18)  null
end

if not exists(select 1 from sys.columns where name in( N'PerTransactionLimit') AND Object_ID = Object_ID(N'Member.CustomerWallet'))
begin
alter table Member.CustomerWallet add PerTransactionLimit decimal(36,18)  null
end

if not exists(select 1 from Common.Metadata where Type='Cards' and TypeId = (Select Id from Master.Products where Type='cards' and Provider='wasabi' and CardType='virtual'))
begin
insert into Common.Metadata(Id,Type,TypeId,Data,CreatedDate)
values(NEWID(),'Cards',(Select Id from Master.Products where Type='cards' and Provider='wasabi' and CardType='virtual'),'["MasterCard","ApplePay","GooglePay","Wechat","AliPay","DiDi","Macys","Maxi","Zara","McDonalds","eBay","Wechat","Booking","Grab","Noon","CalvinKlein","Lazada","TemporaryHold","Nike","Starbucks","Bandcamp","Steam","Homedepot","NewBalance","Wolt","Amazon","Instashop","Lime","Taobao","Talabat","Yandex","Yango","Vinted","Glovo","Lawson","Airalo","Adidas","DPD","ElCorteIngles","TikTok","DubaiDutyFree","Sephora","GitHub","iHerb","Deliveroo","AliExpress","OnlyFans","Facebook","Trip","TurkishAirlines","Meituan","Coach","Proton","Fiverr","Tencent","Foodpanda","Careem","VictoriasSecret","Temu","Alibaba","Disney","Alipay","Telegram","FS","Patreon","Etsy","Microsoft","Cloudflare","Discord","Webshare","Paypal","EMTValencia","Rappi","Sakaoff5th","Hetzner","OVH","Godaddy","Midjourney","Gojek","Xsolla","FLEXCLIP","AdsPower","RackNerd","Cathay","Riser","IBERIA","NopeCHA","DMIT","ChatBot"]',GETUTCDATE())
end;

if not exists(select 1 from Common.Metadata where Type='Cards' and TypeId = (Select Id from Master.Products where Type='cards' and Provider='wasabi' and CardType='physical'))
begin
insert into Common.Metadata(Id,Type,TypeId,Data,CreatedDate)
values(NEWID(),'Cards',(Select Id from Master.Products where Type='cards' and Provider='wasabi' and CardType='physical'),'["MasterCard","ApplePay","GooglePay","Wechat","AliPay","DiDi","Macys","Maxi","Zara","McDonalds","eBay","Wechat","Booking","Grab","Noon","CalvinKlein","Lazada","TemporaryHold","Nike","Starbucks","Bandcamp","Steam","Homedepot","NewBalance","Wolt","Amazon","Instashop","Lime","Taobao","Talabat","Yandex","Yango","Vinted","Glovo","Lawson","Airalo","Adidas","DPD","ElCorteIngles","TikTok","DubaiDutyFree","Sephora","GitHub","iHerb","Deliveroo","AliExpress","OnlyFans","Facebook","Trip","TurkishAirlines","Meituan","Coach","Proton","Fiverr","Tencent","Foodpanda","Careem","VictoriasSecret","Temu","Alibaba","Disney","Alipay","Telegram","FS","Patreon","Etsy","Microsoft","Cloudflare","Discord","Webshare","Paypal","EMTValencia","Rappi","Sakaoff5th","Hetzner","OVH","Godaddy","Midjourney","Gojek","Xsolla","FLEXCLIP","AdsPower","RackNerd","Cathay","Riser","IBERIA","NopeCHA","DMIT","ChatBot"]',GETUTCDATE())
end;