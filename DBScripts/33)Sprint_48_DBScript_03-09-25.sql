

--09--09--2025---TermsAndConditions









IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = N'Aggrement'And Type='Personal')
BEGIN
INSERT INTO Common.Template (
      Id
    , Code
    , Subject
    , TemplateContent
    , Status
    , Type
    , AppName
    , ScreenName
    , AdminTemplateContent
)
VALUES (
      NEWID()                                  -- Id
    , N'Aggrement'                        -- Code (unique)
    , N'Aggrement'         -- Subject
    , N'<div className="h-[500px] overflow-auto mt-8">
          <div className="mb-3">
            <h1 className="text-base font-semibold text-subTextColor">
              Last Updated : <span className="font-normal">&nbsp;05/02/2025</span>
            </h1>
            <p className="text-sm text-paraColor">
              Welcome to Rapidz Money. By accessing or using our cryptocurrency-based services, you agree to be bound by this User Agreement ("Agreement"). If you do not agree, do not use our services.
            </p>
          </div>
          <hr className="border border-StrokeColor mb-3" />
          <div>
            <div>
              <h2 className="text-subTextColor text-base font-semibold">1. DEFINITIONS</h2>
              <ul className="mt-2 space-y-2 text-subTextColor text-sm list-disc pl-6">
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Platform: </span>&nbsp; The digital platform operated by the Company, including web and mobile applications.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">User:</span>&nbsp; Any person or entity using our services.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Fiat Currency:</span>&nbsp; Government-issued currency such as USD, EUR, etc.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Cryptocurrency:</span>&nbsp; Digital assets like Bitcoin, Ethereum, etc.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Vaults:</span>&nbsp; Digital wallets used for storing, depositing, and withdrawing fiat or cryptocurrency.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Exchange:</span>&nbsp; The feature that allows users to buy and sell cryptocurrencies.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Bank Module:</span>&nbsp; Services for fiat account creation, deposits, and withdrawals.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Payments Module:</span>&nbsp; Services for pay-ins, payouts, and batch payouts.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Cards:</span>&nbsp; Virtual or physical cards for top-ups, freezing/unfreezing, and transactions.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">2. ELIGIBILITY</h2>
              <p className="mt-2 text-sm text-paraColor">
                You must be at least 18 years old and comply with local laws to use our services. We may restrict access based on your jurisdiction.
              </p>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">3. ACCOUNT REGISTRATION &amp; SECURITY</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>You must provide accurate information and keep it updated.</li>
                <li>You are responsible for maintaining the security of your account.</li>
                <li>You must notify us immediately of unauthorized access.</li>
                <li>We reserve the right to suspend or terminate accounts violating this Agreement.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">4. SERVICES PROVIDED</h2>
              <ul className="mt-2 space-y-2 text-subTextColor text-sm list-disc pl-6">
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Vaults:</span>&nbsp; Securely store and manage cryptocurrencies and fiat.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Exchange:</span>&nbsp; Buy and sell cryptocurrencies at market rates.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Banking:</span>&nbsp; Create fiat accounts, deposit, and withdraw funds.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Payments:</span>&nbsp; Send and receive funds via pay-ins, payouts, and batch processing.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Cards:</span>&nbsp; Apply for, top up, freeze/unfreeze, and bind cards for transactions.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">5. FEES &amp; CHARGES</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>We charge fees for transactions, withdrawals, and certain services.</li>
                <li>Fees are disclosed prior to transactions and may change with notice.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">6. PROHIBITED ACTIVITIES</h2>
              <p className="mt-2 text-paraColor text-sm">Users must not:</p>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>Engage in fraudulent or illegal activities.</li>
                <li>Use the platform for money laundering or terrorism financing.</li>
                <li>Attempt unauthorized access or security breaches.</li>
                <li>Violate applicable financial regulations.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">7. LIMITATION OF LIABILITY</h2>
              <p className="mt-2 text-paraColor text-sm">
                We do not guarantee uninterrupted service and are not liable for losses due to market fluctuations, hacking, or user negligence.
              </p>
            </div>

            <!-- Section 8: Termination & Suspension -->
            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">8. TERMINATION &amp; SUSPENSION</h2>
              <p className="mt-2 text-paraColor text-sm">
                We may suspend or terminate accounts violating our policies, without prior notice.
              </p>
            </div>

            <!-- Section 9: Governing Law & Dispute Resolution -->
            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">9. GOVERNING LAW &amp; DISPUTE RESOLUTION</h2>
              <p className="mt-2 text-paraColor text-sm">
                This Agreement is governed by government. Disputes will be resolved through arbitration in accordance with government rules.
              </p>
            </div>

            <!-- Section 10: Changes to This Agreement -->
            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">10. CHANGES TO THIS AGREEMENT</h2>
              <p className="mt-2 text-paraColor text-sm">
                We may update this Agreement periodically. Continued use constitutes acceptance of the revised terms.
              </p>
              <p className="mt-2 text-paraColor text-sm">
                For questions, contact us at <span className="text-subTextColor">support@rapidz.money</span>.
              </p>
            </div>
          </div>
        </div>'
    , 1                                        -- Status (active)
    , N'Personal'                              -- Type
    , N'Aggrement'                           -- AppName
    , N'Aggrement'                          -- ScreenName
    , NULL                                      -- AdminTemplateContent
);
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = N'Privacy Policy' And Type='Personal')
BEGIN
INSERT INTO Common.Template (
      Id
    , Code
    , Subject
    , TemplateContent
    , Status
    , Type
    , AppName
    , ScreenName
    , AdminTemplateContent
)
VALUES (
      NEWID()                                  -- Id
    , N'Privacy Policy'                        -- Code (unique)
    , N'Privacy Policy'         -- Subject
    , N'<div className="h-[500px] overflow-auto mt-8">
            <div className="">
                <p className="text-centertext-base font-semibold text-subTextColor mb-1">Last Updated: <span className="font-normal text-paraColor">&nbsp; 05/02/2025</span></p>
                <p className="text-paraColor text-sm">
                 At Rapidz Money, we respect your privacy and are committed to protecting your personal data. This Privacy Policy explains how we collect, use, and protect your information.
                </p>
            </div>
            <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">1. INFORMATION WE COLLECT</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li><span className="text-subTextColor font-semibold">Personal Information:</span>&nbsp; Name, email, phone number, address, government-issued identification.</li>
                <li><span className="text-subTextColor font-semibold">Financial Information:</span>&nbsp; Bank details, transaction history, payment data.</li>
                <li><span className="text-subTextColor font-semibold">Technical Data:</span>&nbsp; IP address, device information, browser type, and cookies.</li>
                <li><span className="text-subTextColor font-semibold">Usage Data:</span>&nbsp; Interactions with our platform, transaction activity.</li>
              </ul>
            </div>
            <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">2. HOW WE USE YOUR INFORMATION</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>Providing and improving our services.</li>
                <li>Identity verification and fraud prevention.</li>
                <li>Processing transactions and payments.</li>
                <li>Compliance with legal and regulatory obligations.</li>
                <li>Customer support and communication.</li>
             </ul>
           </div>
           <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">3. SHARING OF INFORMATION</h2>
              <p className="mt-2 text-paraColor text-sm">We do not sell your personal data. However, we may share information with:</p>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                 <li><span className="text-subTextColor font-semibold">Service Providers:</span>&nbsp; Payment processors, identity verification partners.</li>
                 <li><span className="text-subTextColor font-semibold">Regulatory Authorities:</span>&nbsp; As required by law or legal processes.</li>
                 <li><span className="text-subTextColor font-semibold">Business Partners:</span>&nbsp; For service integrations and collaborations.</li>
              </ul>
           </div>
            <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">4. DATA SECURITY</h2>
              <p className="mt-2 text-paraColor text-sm">
                  We implement industry-standard security measures, including encryption and access controls, to protect your information from unauthorized access or misuse.
              </p>
             </div>
             <div className="py-4">
                <h2 className="text-subTextColor text-base font-semibold">5. YOUR RIGHTS</h2>
                <p className="mt-2 text-paraColor text-sm">Depending on your jurisdiction, you may have rights such as:</p>
                <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                    <li>Accessing your personal data.</li>
                    <li>Requesting corrections or deletions.</li>
                    <li>Objecting to certain data processing.</li>
                    <li>Withdrawing consent where applicable.</li>
                </ul>
              </div>
              <div className="py-4">
                <h2 className="text-subTextColor text-base font-semibold">6. COOKIES & TRACKING TECHNOLOGIES</h2>
                 <p className="mt-2 text-paraColor text-sm">
                     We use cookies to enhance user experience and track website analytics. You can manage cookie preferences in your browser settings.
                 </p>
               </div>
               <div className="py-4">
                 <h2 className="font-bold text-lg">7. RETENTION OF DATA</h2>
                 <p className="mt-2 text-paraColor text-sm">
                   We retain personal data for as long as necessary to provide services, comply with legal obligations, and resolve disputes.
                  </p>
               </div>
               <div className="py-4">
                  <h2 className="text-subTextColor text-base font-semibold">8. CHANGES TO THIS POLICY</h2>
                  <p className="mt-2 text-paraColor text-sm">
                   We may update this Privacy Policy periodically. Continued use of our services constitutes acceptance of changes.
                   </p>
               </div>
 
               <div className="py-4">
                <p className="text-paraColor text-sm">
                    For any questions or requests, contact us at <span className="text-sm text-subTextColor">support@rapidz.money</span>.
                </p>
               </div>
        </div>'
    , 1                                        -- Status (active)
    , N'Personal'                              -- Type
    , N'Privacy Policy'                           -- AppName
    , N'Privacy Policy'                          -- ScreenName
    , NULL                                      -- AdminTemplateContent
);
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = N'Aggrement'And Type='Business')
BEGIN
INSERT INTO Common.Template (
      Id
    , Code
    , Subject
    , TemplateContent
    , Status
    , Type
    , AppName
    , ScreenName
    , AdminTemplateContent
)
VALUES (
      NEWID()                                  -- Id
    , N'Aggrement'                        -- Code (unique)
    , N'Aggrement'         -- Subject
    , N'<div className="h-[500px] overflow-auto mt-8">
          <div className="mb-3">
            <h1 className="text-base font-semibold text-subTextColor">
              Last Updated : <span className="font-normal">&nbsp;05/02/2025</span>
            </h1>
            <p className="text-sm text-paraColor">
              Welcome to Rapidz Money. By accessing or using our cryptocurrency-based services, you agree to be bound by this User Agreement ("Agreement"). If you do not agree, do not use our services.
            </p>
          </div>
          <hr className="border border-StrokeColor mb-3" />
          <div>
            <div>
              <h2 className="text-subTextColor text-base font-semibold">1. DEFINITIONS</h2>
              <ul className="mt-2 space-y-2 text-subTextColor text-sm list-disc pl-6">
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Platform: </span>&nbsp; The digital platform operated by the Company, including web and mobile applications.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">User:</span>&nbsp; Any person or entity using our services.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Fiat Currency:</span>&nbsp; Government-issued currency such as USD, EUR, etc.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Cryptocurrency:</span>&nbsp; Digital assets like Bitcoin, Ethereum, etc.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Vaults:</span>&nbsp; Digital wallets used for storing, depositing, and withdrawing fiat or cryptocurrency.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Exchange:</span>&nbsp; The feature that allows users to buy and sell cryptocurrencies.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Bank Module:</span>&nbsp; Services for fiat account creation, deposits, and withdrawals.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Payments Module:</span>&nbsp; Services for pay-ins, payouts, and batch payouts.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Cards:</span>&nbsp; Virtual or physical cards for top-ups, freezing/unfreezing, and transactions.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">2. ELIGIBILITY</h2>
              <p className="mt-2 text-sm text-paraColor">
                You must be at least 18 years old and comply with local laws to use our services. We may restrict access based on your jurisdiction.
              </p>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">3. ACCOUNT REGISTRATION &amp; SECURITY</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>You must provide accurate information and keep it updated.</li>
                <li>You are responsible for maintaining the security of your account.</li>
                <li>You must notify us immediately of unauthorized access.</li>
                <li>We reserve the right to suspend or terminate accounts violating this Agreement.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">4. SERVICES PROVIDED</h2>
              <ul className="mt-2 space-y-2 text-subTextColor text-sm list-disc pl-6">
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Vaults:</span>&nbsp; Securely store and manage cryptocurrencies and fiat.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Exchange:</span>&nbsp; Buy and sell cryptocurrencies at market rates.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Banking:</span>&nbsp; Create fiat accounts, deposit, and withdraw funds.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Payments:</span>&nbsp; Send and receive funds via pay-ins, payouts, and batch processing.</li>
                <li className="text-paraColor"><span className="text-subTextColor text-sm font-semibold">Cards:</span>&nbsp; Apply for, top up, freeze/unfreeze, and bind cards for transactions.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">5. FEES &amp; CHARGES</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>We charge fees for transactions, withdrawals, and certain services.</li>
                <li>Fees are disclosed prior to transactions and may change with notice.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">6. PROHIBITED ACTIVITIES</h2>
              <p className="mt-2 text-paraColor text-sm">Users must not:</p>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>Engage in fraudulent or illegal activities.</li>
                <li>Use the platform for money laundering or terrorism financing.</li>
                <li>Attempt unauthorized access or security breaches.</li>
                <li>Violate applicable financial regulations.</li>
              </ul>
            </div>

            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">7. LIMITATION OF LIABILITY</h2>
              <p className="mt-2 text-paraColor text-sm">
                We do not guarantee uninterrupted service and are not liable for losses due to market fluctuations, hacking, or user negligence.
              </p>
            </div>

            <!-- Section 8: Termination & Suspension -->
            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">8. TERMINATION &amp; SUSPENSION</h2>
              <p className="mt-2 text-paraColor text-sm">
                We may suspend or terminate accounts violating our policies, without prior notice.
              </p>
            </div>

            <!-- Section 9: Governing Law & Dispute Resolution -->
            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">9. GOVERNING LAW &amp; DISPUTE RESOLUTION</h2>
              <p className="mt-2 text-paraColor text-sm">
                This Agreement is governed by government. Disputes will be resolved through arbitration in accordance with government rules.
              </p>
            </div>

            <!-- Section 10: Changes to This Agreement -->
            <div className="py-4">
              <h2 className="text-base font-semibold text-subTextColor">10. CHANGES TO THIS AGREEMENT</h2>
              <p className="mt-2 text-paraColor text-sm">
                We may update this Agreement periodically. Continued use constitutes acceptance of the revised terms.
              </p>
              <p className="mt-2 text-paraColor text-sm">
                For questions, contact us at <span className="text-subTextColor">support@rapidz.money</span>.
              </p>
            </div>
          </div>
        </div>'
    , 1                                        -- Status (active)
    , N'Business'                              -- Type
    , N'Aggrement'                           -- AppName
    , N'Aggrement'                          -- ScreenName
    , NULL                                      -- AdminTemplateContent
);
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = N'Privacy Policy' And Type='Business')
BEGIN
INSERT INTO Common.Template (
      Id
    , Code
    , Subject
    , TemplateContent
    , Status
    , Type
    , AppName
    , ScreenName
    , AdminTemplateContent
)
VALUES (
      NEWID()                                  -- Id
    , N'Privacy Policy'                        -- Code (unique)
    , N'Privacy Policy'         -- Subject
    , N'<div className="h-[500px] overflow-auto mt-8">
            <div className="">
                <p className="text-centertext-base font-semibold text-subTextColor mb-1">Last Updated: <span className="font-normal text-paraColor">&nbsp; 05/02/2025</span></p>
                <p className="text-paraColor text-sm">
                 At Rapidz Money, we respect your privacy and are committed to protecting your personal data. This Privacy Policy explains how we collect, use, and protect your information.
                </p>
            </div>
            <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">1. INFORMATION WE COLLECT</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li><span className="text-subTextColor font-semibold">Personal Information:</span>&nbsp; Name, email, phone number, address, government-issued identification.</li>
                <li><span className="text-subTextColor font-semibold">Financial Information:</span>&nbsp; Bank details, transaction history, payment data.</li>
                <li><span className="text-subTextColor font-semibold">Technical Data:</span>&nbsp; IP address, device information, browser type, and cookies.</li>
                <li><span className="text-subTextColor font-semibold">Usage Data:</span>&nbsp; Interactions with our platform, transaction activity.</li>
              </ul>
            </div>
            <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">2. HOW WE USE YOUR INFORMATION</h2>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                <li>Providing and improving our services.</li>
                <li>Identity verification and fraud prevention.</li>
                <li>Processing transactions and payments.</li>
                <li>Compliance with legal and regulatory obligations.</li>
                <li>Customer support and communication.</li>
             </ul>
           </div>
           <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">3. SHARING OF INFORMATION</h2>
              <p className="mt-2 text-paraColor text-sm">We do not sell your personal data. However, we may share information with:</p>
              <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                 <li><span className="text-subTextColor font-semibold">Service Providers:</span>&nbsp; Payment processors, identity verification partners.</li>
                 <li><span className="text-subTextColor font-semibold">Regulatory Authorities:</span>&nbsp; As required by law or legal processes.</li>
                 <li><span className="text-subTextColor font-semibold">Business Partners:</span>&nbsp; For service integrations and collaborations.</li>
              </ul>
           </div>
            <div className="py-4">
              <h2 className="text-subTextColor text-base font-semibold">4. DATA SECURITY</h2>
              <p className="mt-2 text-paraColor text-sm">
                  We implement industry-standard security measures, including encryption and access controls, to protect your information from unauthorized access or misuse.
              </p>
             </div>
             <div className="py-4">
                <h2 className="text-subTextColor text-base font-semibold">5. YOUR RIGHTS</h2>
                <p className="mt-2 text-paraColor text-sm">Depending on your jurisdiction, you may have rights such as:</p>
                <ul className="mt-2 space-y-2 text-paraColor text-sm list-disc pl-6">
                    <li>Accessing your personal data.</li>
                    <li>Requesting corrections or deletions.</li>
                    <li>Objecting to certain data processing.</li>
                    <li>Withdrawing consent where applicable.</li>
                </ul>
              </div>
              <div className="py-4">
                <h2 className="text-subTextColor text-base font-semibold">6. COOKIES & TRACKING TECHNOLOGIES</h2>
                 <p className="mt-2 text-paraColor text-sm">
                     We use cookies to enhance user experience and track website analytics. You can manage cookie preferences in your browser settings.
                 </p>
               </div>
               <div className="py-4">
                 <h2 className="font-bold text-lg">7. RETENTION OF DATA</h2>
                 <p className="mt-2 text-paraColor text-sm">
                   We retain personal data for as long as necessary to provide services, comply with legal obligations, and resolve disputes.
                  </p>
               </div>
               <div className="py-4">
                  <h2 className="text-subTextColor text-base font-semibold">8. CHANGES TO THIS POLICY</h2>
                  <p className="mt-2 text-paraColor text-sm">
                   We may update this Privacy Policy periodically. Continued use of our services constitutes acceptance of changes.
                   </p>
               </div>
 
               <div className="py-4">
                <p className="text-paraColor text-sm">
                    For any questions or requests, contact us at <span className="text-sm text-subTextColor">support@rapidz.money</span>.
                </p>
               </div>
        </div>'
    , 1                                        -- Status (active)
    , N'Business'                              -- Type
    , N'Privacy Policy'                           -- AppName
    , N'Privacy Policy'                          -- ScreenName
    , NULL                                      -- AdminTemplateContent
);
END;



IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'kyc'
      AND TABLE_NAME   = 'CompanyInformation'
      AND COLUMN_NAME  = 'Line2'
)
BEGIN
    ALTER TABLE kyc.CompanyInformation
    ADD Line2 NVARCHAR(200) NULL;
END


IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'kyc'
      AND TABLE_NAME   = 'CompanyBeneficiaries'
      AND COLUMN_NAME  = 'Line2'
)
BEGIN
    ALTER TABLE kyc.CompanyBeneficiaries
    ADD Line2 NVARCHAR(200) NULL;
END

IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
     WHERE TABLE_SCHEMA = 'kyc'
   AND TABLE_NAME   = 'CompanyInformation'
      AND COLUMN_NAME = 'Street'
)
BEGIN
    ALTER TABLE kyc.CompanyInformation 
    ALTER COLUMN Street NVARCHAR(256);
END
--09--09--2025---TermsAndConditions

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE Name='Types' and Code='Types')
BEGIN
    INSERT INTO Common.JsonList(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status) VALUES (NEWID(),'Banks','Banks','Types', 
        'Types','{"Type":[{"Name":"LIMITED","Code":"LIMITED","Recorder":1}]}',GETUTCDATE(),'System',1);
END


IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE Name='Sector' and Code='Sector')
BEGIN
    INSERT INTO Common.JsonList(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status) VALUES (NEWID(),'Banks','Banks','Sector', 
        'Sector','{"Sector":[{"Name":"OTHER_PRODUCTS_SERVICES","Code":"OTHER_PRODUCTS_SERVICES","Recorder":1},{"Name":"BLOCKCHAIN","Code":"BLOCKCHAIN","Recorder":2},{"Name":"CRYPTOCURRENCY","Code":"CRYPTOCURRENCY","Recorder":3},{"Name":"ART_MARKET_PARTICIPANTS","Code":"ART_MARKET_PARTICIPANTS","Recorder":4},{"Name":"LICENSED_ALCOHOL_SERVICES","Code":"LICENSED_ALCOHOL_SERVICES","Recorder":5},{"Name":"LEGAL_SERVICES","Code":"LEGAL_SERVICES","Recorder":6},{"Name":"LICENSED_PHARMACEUTICALS","Code":"LICENSED_PHARMACEUTICALS","Recorder":7},{"Name":"LICENSED_TELECOM_SERVICES","Code":"LICENSED_TELECOM_SERVICES","Recorder":8},{"Name":"MEDICAL_SERVICES","Code":"MEDICAL_SERVICES","Recorder":9},{"Name":"PRECIOUS_METALS_DEALERS","Code":"PRECIOUS_METALS_DEALERS","Recorder":10},{"Name":"TICKET_BROKERS","Code":"TICKET_BROKERS","Recorder":11},{"Name":"TRAVEL_SERVICES","Code":"TRAVEL_SERVICES","Recorder":12},{"Name":"TRUST","Code":"TRUST","Recorder":13}]}',GETUTCDATE(),'System',1);
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'kyc' AND TABLE_NAME = 'CompanyInformation' AND COLUMN_NAME  = 'CompanyType')
BEGIN
    ALTER TABLE kyc.CompanyInformation ADD CompanyType NVARCHAR(100) NULL;
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'kyc' AND TABLE_NAME = 'CompanyInformation' AND COLUMN_NAME  = 'Industry')
BEGIN
    ALTER TABLE kyc.CompanyInformation ADD Industry NVARCHAR(100) NULL;
END




--09--09--2025---TermsAndConditions



------------------------------------------------------
-- kyc.UserProfile
------------------------------------------------------
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'kyc'
      AND TABLE_NAME = 'UserProfile'
      AND COLUMN_NAME = 'Provider'
)
BEGIN
    ALTER TABLE kyc.UserProfile ADD Provider NVARCHAR(200) NULL;
END;
IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'kyc'
      AND TABLE_NAME = 'UserProfile'
      AND COLUMN_NAME = 'ProviderId'
)
BEGIN
    ALTER TABLE kyc.UserProfile ADD ProviderId NVARCHAR(100) NULL;
END;


IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'kyc'
      AND TABLE_NAME = 'UserProfile'
      AND COLUMN_NAME = 'ProviderStatus'
)
BEGIN
    ALTER TABLE kyc.UserProfile ADD ProviderStatus NVARCHAR(50) NULL;
END;



IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'kyc'
      AND TABLE_NAME = 'CompanyInformation'
      AND COLUMN_NAME = 'Provider'
)
BEGIN
    ALTER TABLE kyc.CompanyInformation ADD Provider NVARCHAR(200) NULL;
END;

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Payments' AND ScreenName = 'AddressProof' AND Code = 'AddressProof') 
INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, Status) 
VALUES 
(NEWID(), 'Payments', 'AddressProof', 'AddressProof', 'AddressProof', '{"Documents":[{"Name":"Utility Bill - Electricity","Code":"Utility Bill - Electricity","Recorder":1},{"Name":"Utility Bill - GasGD","Code":"Utility Bill - Gas","Recorder":2},{"Name":"Utility Bill - Water","Code":"Utility Bill - Water","Recorder":3},{"Name":"Utility Bill - Landline","Code":"Utility Bill - Landline","Recorder":4},{"Name":"Lease Agreement","Code":"Lease Agreement","Recorder":5},{"Name":"Tax Receipt","Code":"Tax Receipt","Recorder":6},{"Name":"GST","Code":"GST","Recorder":7},{"Name":"Bank Statement with Business Name + Address","Code":"Bank Statement with Business Name + Address","Recorder":8}]}', GETDATE(), 'System', null , 'System', 1);



IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Payments' AND ScreenName = 'PayOutBusinessTypes' AND Code = 'MestaBusinessTypes') 
INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, Status) 
VALUES 
(NEWID(), 'Payments', 'PayOutBusinessTypes', 'PayOutBusinessTypes', 'PayOutBusinessTypes', '{"BusinessTypes":[{"Name":"sole_proprietorship","Code":"sole_proprietorship","Recorder":1},{"Name":"partnership","Code":"partnership","Recorder":2},{"Name":"corporation","Code":"corporation","Recorder":3}]}', GETDATE(), 'System', null , 'System', 1);


IF NOT EXISTS (  SELECT 1  FROM Common.TenantConfigurations  WHERE Name = 'ProvidersAndServices')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, CreatedBy, Status)
    VALUES (
        NEWID(),
        'ProvidersAndServices','{"PayoutCrypto":[{"Provider":"Mesta","isEnabled":true},{"Provider":"Ayolinx","isEnabled":false}]}',

        GETDATE(),'System', 1);
        END


        IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Payments' AND ScreenName = 'BusinessRegistrationProof' AND Code = 'BusinessRegistrationProof') 
INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, Status) 
VALUES 
(NEWID(), 'Payments', 'BusinessRegistrationProof', 'BusinessRegistrationProof', 'BusinessRegistrationProof', 
'{"BusinessRegistrationProof":[{"Name":"Certificate of Incorporation","Code":"Certificate of Incorporation","Recorder":1},{"Name":"Shareholder registry","Code":"Shareholder registry","Recorder":2},{"Name":"incorporation_articles","Code":"incorporation_articles","Recorder":3}]}',
GETDATE(), 'System', null , 'System', 1);
 


update Master.Products set TransactionAdditionalFields='{"Payment Schemes":[{"Type":"ACH"},{"Type":"ACH-SAME-DAY"}]}' where Type='BANKFIAT'
 


 ----15-09-2025--
 IF EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'Member'
      AND TABLE_NAME   = 'Customer'
      AND COLUMN_NAME  = 'UserCreated'
)
BEGIN
    ALTER TABLE Member.Customer
    ALTER COLUMN UserCreated NVARCHAR(256) NULL;
END
ELSE
BEGIN
    ALTER TABLE Member.Customer
    ADD UserCreated NVARCHAR(256) NULL;
END
 ----15-09-2025--

 IF NOT EXISTS (
    SELECT 1
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE 
        TABLE_SCHEMA = 'Member' AND
        TABLE_NAME = 'CustomerWallet' AND
        COLUMN_NAME = 'BankDetails'
)
BEGIN
    ALTER TABLE Member.CustomerWallet
    ADD BankDetails NVARCHAR(2000) 
END

