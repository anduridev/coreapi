

---------------------- Need to run in allDBs  ---------------------

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'PaymentStatus' AND Object_ID = Object_ID(N'Member.Customer'))
BEGIN
    ALTER TABLE Member.Customer ADD PaymentStatus NVARCHAR(50);
END

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = 'Member' AND TABLE_NAME = 'Customer' AND COLUMN_NAME = 'RegisteredAmount')
BEGIN
    alter table member.customer add RegisteredAmount decimal(36,18)
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE name='DocumentState' AND object_id=OBJECT_ID('Member.Customer'))
BEGIN
    ALTER TABLE Member.Customer ADD DocumentState NVARCHAR(50) NULL;
END

IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'Registration Process')
BEGIN
update Common.TenantConfigurations set ValueorJson='{"IsKycRequired":true,"IsEmailApprovalRequired":true,"IsPhNoApprovalRequired":false,"IsCustAdminApproval":true,"AccountType":"Personal","IsReferralRequiredOrNot":false,"IsReferralMandatory":false,"IsApprovalRequireWhileSignup":true,"isAddressRequiredWhileSignup":false,"IsInitialKycRequired":true,"IsInitialVaultRequired":false,"ReferralValueType":"netprofit","kycType":"Sumsub","chooseAccount":{"web":{"chooseAccount":"Personal"},"mobile":{"chooseAccount":"Personal"}},"IsSumsubShowOnPending":true,"IsAssignPersonalRoleOnInvite":true,"IsWalletsRequired":false,"IsShowReferral":true,"IsPaymentRequired":true,"IsInitialPaymentRequired":true,"IsExternalDocmentRequired":false,"IsInitialExternalDocmentRequired":false,"IsWalletsRequired": false}' where Name='Registration Process';
END

-----------------------------------
IF EXISTS (
    SELECT 1
    FROM Security.RolePermission rp
    WHERE rp.Appname = 'Admin'
      AND rp.Featurename = 'Customers'
      AND rp.RoleId IN (
          SELECT Id 
          FROM Security.Role 
          WHERE Role = 'Admin'
      )
)
BEGIN
update Security.RolePermission set Permissions='{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"},{"Name":"Document State","IsEnabled":true,"Icon":"documentstate"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}' where Appname='Admin' and  Featurename ='Customers' and  roleid 
  in (select Id from Security.Role where Role ='Admin')
End

-------------------------------------------

IF EXISTS (SELECT 1 FROM Security.RolePermission rp WHERE rp.FeatureName = 'Customers'AND rp.ScreenName = 'Customers'
      AND rp.PermissionKey = 'Admin_Customers'
      AND rp.RoleId = (SELECT TOP 1 Id FROM Security.[Role] WHERE Role = 'Admin'))
BEGIN
    UPDATE Security.RolePermission
    SET Permissions = '{"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Phone Verification","IsEnabled":true,"Icon":"verfiryphonenumber"},{"Name":"Email Verification","IsEnabled":true,"Icon":"verfiryemail"},{"Name":"KYC-KYB","IsEnabled":true,"Icon":"verifykyc"},{"Name":"State Change","IsEnabled":true,"Icon":"statechange"},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Create Case","IsEnabled":true,"Icon":"createcases"},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""},{"Name":"Rekyc","IsEnabled":false,"Icon":"rekyc"},{"Name":"Document State","IsEnabled":true,"Icon":"documentstate"},{"name":"Payment State","isEnabled":true,"icon":"paymentstate"}],"Tabs":[{"Name":"Wallets","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Exchange","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Accounts","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cards","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Freeze/Unfreeze","IsEnabled":true,"Icon":""}]},{"Name":"Payments","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Transactions","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Payees","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Cases","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"KYC/KYB","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":"kyc-kyb-icon"}]},{"Name":"Personal Information","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Fee","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Edit","IsEnabled":true,"Icon":""}]},{"Name":"Referral","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]},{"Name":"Teams","IsEnabled":true,"Icon":null,"Actions":[{"Name":"View","IsEnabled":true,"Icon":""}]}]}'
    WHERE FeatureName = 'Customers'
      AND ScreenName = 'Customers'
      AND PermissionKey = 'Admin_Customers'
      AND RoleId = (SELECT TOP 1 Id FROM Security.[Role] WHERE Role = 'Admin');
END;

---------------------------- for support mail

IF EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'MetafConfiguration')
BEGIN
update Common.TenantConfigurations set ValueorJson='{"FetchFromExchange":false,"FixedValue":1,"SupportEmail":"support@fortexx.net"}' where name ='MetafConfiguration'
END

---------------------------------

IF NOT EXISTS (SELECT 1 FROM sys.tables t 
               JOIN sys.schemas s ON t.schema_id = s.schema_id
               WHERE t.name = 'UniversityDetails' AND s.name = 'Member')
BEGIN
    CREATE TABLE Member.UniversityDetails
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        CustomerId UNIQUEIDENTIFIER NOT NULL,
        ApplicantType NVARCHAR(50)  NULL,
        CurrentUniversity NVARCHAR(100)  NULL,
        IntendedStartDate DATETIME2(7)  NULL,
        UniversityOrInstitution NVARCHAR(100)  NULL,
        ProgramType NVARCHAR(50)  NULL,
        DestinationCountry NVARCHAR(100) NULL,
        AdditionalMessage NVARCHAR(256) NULL,
        Documents NVARCHAR(4000) NULL,
        CreatedDate DATETIME2(7) NULL,
        CONSTRAINT FK_UniversityDetails_Customer 
        FOREIGN KEY (CustomerId) REFERENCES Member.Customer(Id)
    );
END


------Agent --Only for FOrtexx No need of Remaining Database

IF NOT EXISTS (SELECT 1  FROM Security.[Role] WHERE Role = 'Agent' AND AppName = 'Agent')
BEGIN
    INSERT INTO Security.[Role]
    (Id,Role,CreatedBy,CreatedDate,ModifiedBy,ModifiedDate,Remarks,Status,AppId,AppName)
    VALUES
    (NEWID(),'Agent','System',GETUTCDATE(),NULL,GETUTCDATE(),NULL,1,NULL,'Agent');
END;

--SELECT *  FROM Security.[Role] WHERE Role = 'Agent' AND AppName = 'Agent'

IF NOT EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'Agent'AND FeatureName = 'Students'AND ScreenName = 'Students'
      AND PermissionKey = 'Agent_Students')
BEGIN
    INSERT INTO Security.RolePermission (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, Permissions, PermissionKey, Status, RecOrder, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, ParentId, Path, ClassName, IsAnalytics, IsEnableHelpLink, HelpLinkURL)
    VALUES (NEWID(), (SELECT Id FROM Security.[Role] WHERE Role = 'Agent'), 'Agent', 'Students', 'Students', 1, '{"actions":[{"name":"View","isEnabled":true,"icon":"view-permission"},{"name":"Invite","isEnabled":true,"icon":"invite-permission"},{"name":"Payment Status","isEnabled":true,"icon":"paymentstatus"},{"name":"Excel Export","isEnabled":true,"icon":"excelexport-permission"}]}', 'Agent_Students', 1,1, GETUTCDATE(), 'System', NULL, NULL, NULL, '/students', 'icon students-icon', 0, 0, NULL);
END;

------------University -- Only fot FOrtexx No need of Remaining Database

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Student'AND ScreenName = 'Student'AND Code = 'Universities')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, Status)
    VALUES
    (NEWID(),'Student','Student','Universities','Universities',
        '{"Universities":[{"Name":"University of Colombo","Code":"University of Colombo","Recorder":1},{"Name":"University of Peradeniya","Code":"University of Peradeniya","Recorder":2},{"Name":"University of Sri Jayewardenepura","Code":"University of Sri Jayewardenepura","Recorder":3},{"Name":"University of Kelaniya","Code":"University of Kelaniya","Recorder":4},{"Name":"University of Moratuwa","Code":"University of Moratuwa","Recorder":5},{"Name":"University of Ruhuna","Code":"University of Ruhuna","Recorder":6},{"Name":"University of Jaffna","Code":"University of Jaffna","Recorder":7},{"Name":"Eastern University, Sri Lanka","Code":"Eastern University, Sri Lanka","Recorder":8},{"Name":"South Eastern University of Sri Lanka","Code":"South Eastern University of Sri Lanka","Recorder":9},{"Name":"Wayamba University of Sri Lanka","Code":"Wayamba University of Sri Lanka","Recorder":10},{"Name":"Rajarata University of Sri Lanka","Code":"Rajarata University of Sri Lanka","Recorder":11},{"Name":"Sabaragamuwa University of Sri Lanka","Code":"Sabaragamuwa University of Sri Lanka","Recorder":12},{"Name":"Uva Wellassa University","Code":"Uva Wellassa University","Recorder":13},{"Name":"University of Vavuniya","Code":"University of Vavuniya","Recorder":14},{"Name":"Open University of Sri Lanka","Code":"Open University of Sri Lanka","Recorder":15},{"Name":"University of the Visual and Performing Arts","Code":"University of the Visual and Performing Arts","Recorder":16},{"Name":"University of Vocational Technology","Code":"University of Vocational Technology","Recorder":17},{"Name":"Ocean University of Sri Lanka","Code":"Ocean University of Sri Lanka","Recorder":18},{"Name":"Buddhist and Pali University of Sri Lanka","Code":"Buddhist and Pali University of Sri Lanka","Recorder":19},{"Name":"Bhiksu University of Sri Lanka","Code":"Bhiksu University of Sri Lanka","Recorder":20}]}',
        GETUTCDATE(),'System',GETUTCDATE(),'System',1);
END;


IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Student'AND ScreenName = 'Student'AND Code = 'ProgramType')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, Status)
    VALUES
    (NEWID(),'Student','Student','ProgramType','ProgramType',
        '{"ProgramType":[{"Name":"Undergraduate (UG)","Code":"Undergraduate (UG)","Recorder":1},{"Name":"Postgraduate (PG)","Code":"Postgraduate (PG)","Recorder":2},{"Name":"Diploma","Code":"Diploma","Recorder":3}]}',
        GETUTCDATE(),'System',GETUTCDATE(),'System',1);
END;

IF NOT EXISTS (SELECT 1 FROM Common.JsonList WHERE ModuleName = 'Student'AND ScreenName = 'Student'AND Code = 'Role')
BEGIN
    INSERT INTO Common.JsonList (Id, ModuleName, ScreenName, Code, Name, JsonData, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, Status)
    VALUES
    (NEWID(),'Student','Student','Role','Role',
        '{"Role":[{"Name":"Student","Code":"Student","Recorder":1},{"Name":"Parent/Guardian","Code":"Parent/Guardian","Recorder":2}]}',
        GETUTCDATE(),'System',GETUTCDATE(),'System',1);
END;

--------------Payment Statechange lookup -------

IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Student Payment' AND FromState = 'Initiated')
BEGIN
    INSERT INTO Common.StateChange(Id,Type,FromState,ToStates,Status,PreviousState)
    VALUES
    (NEWID(),'Student Payment','Initiated','Approved,Rejected',1,NULL);
END;



----- Registration Process ---------(Except Fotex and take registration process from database the flaga are "IsPaymentRequired":false,"IsInitialPaymentRequired":false,"IsDocmentRequired":false,"IsExternalDocmentRequired":false,"IsWalletsRequired": true 


---------------------------->For Admin Grid Permission



------------>Privacy Policy
IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Privacy Policy')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html>
<html lang=\"en\">

<head>
    <meta charset=\"UTF-8\" />
    <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\" />
    <title>Privacy Policy</title>
</head>

<body style=\"margin:0; padding:0; font-family:Segoe UI, Tahoma, Geneva, Verdana, sans-serif; color:#333; background-color:#fff;\">
    <table style=\"width:100%; border-collapse:collapse; margin:0; padding:0;\">
        <tr>
            <td class="main-heading" style=\"padding:20px 20px; text-align:start; color:#1E48DE; font-size:28px; font-weight:700;\"> Privacy Policy </td>
        </tr>
        <tr>
            <td class="sub-heading" style=\"padding:10px 20px; text-align:start; color:#1E48DE; font-size:20px; font-weight:700;\"> 1. Introduction </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">1.1.</span> This Privacy Policy (“Policy”) constitutes a legally binding statement of the principles, standards, and procedures by which fortexx, Inc. (“Company”, “we”, “us”, or “our”) lawfully collects, records, organizes, structures, stores, adapts, alters, retrieves, consults, uses, transmits, discloses by transmission, disseminates, makes available, aligns, combines, restricts, erases, or otherwise processes personal data relating to an identified or identifiable natural person (“User”, “you”, or “your”). Such personal data may be obtained when you access, interact with, or otherwise use our website located at <a href=\"https://fortexx.net//\" style=\"color:#1E48DE; text-decoration:none;\">fortexx.net/</a>\u00A0(“Website”), as well as any associated services, applications, portals, or other digital or electronic platforms operated, managed, or controlled by us (collectively, the “Services”). This Policy is intended to ensure compliance with all applicable data protection and privacy laws and regulations, and to establish transparent protocols for safeguarding your rights.
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">1.2.</span> By accessing, browsing, or in any way using our Services, you represent, warrant, and confirm that you have carefully read and fully understood this Policy in its entirety, that you consent to and accept the collection, processing, and use of your personal data in accordance with the terms herein, and that you agree to be legally bound by its provisions. If you do not agree to the terms and conditions contained in this Policy, or if you object to the manner in which your personal data is collected or processed as described herein, you must immediately cease all access to and use of the Services. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 2. Scope and Applicability </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">2.1.</span> This Policy applies to all personal data, whether directly or indirectly identifiable, collected from Users of the Website, without limitation as to the User’s country of residence or location at the time of access. The applicability of this Policy extends to all such data irrespective of the medium or method of collection, and is governed by, and subject to compliance with, all applicable local, national, regional, and international data protection and privacy laws, regulations, and standards that may be in force from time to time. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">2.2.</span> This Policy governs the collection of personal data through the following means and mechanisms, each of which is deemed to be within the lawful scope of our processing activities: </td>
        </tr>
        <td style=\"padding:5px 20px 20px;\">
            <table>
                <tr>
                    <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">2.2.1</span> Direct and voluntary submissions by the User, including but not limited to the provision of data via account registration, profile creation, form completion, contractual execution, inquiries, support communications, or participation in surveys or promotional activities. </td>
                </tr>
                <tr>
                    <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">2.2.2</span> Automated tracking technologies implemented on the Website, including but not limited to cookies, tracking pixels, server logs, scripts, and analytical software that capture technical and behavioural information relating to the User’s interactions with the Website. </td>
                </tr>
                <tr>
                    <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">2.2.3</span> Data obtained lawfully from third-party integrations, partners, affiliates, service providers, and other external entities engaged by the Company, which may include the transfer of data in accordance with contractual obligations, applicable statutory requirements, or the User’s express consent. </td>
                </tr>
            </table>
        </td>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 3. Data Collected </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.</span>. We may collect and process the following categories of personal data in strict compliance with applicable laws and regulations, with each category being defined broadly to include all data reasonably necessary for the stated purposes: </td>
        </tr>
        <tr>
            <td style=\"padding:5px 20px 20px;\">
                <table>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.1.</span> Identity Data: This includes the User’s full legal name, former names or aliases where relevant, date and place of birth, nationality or nationalities, gender, and all relevant details from government-issued identification documents such as passport numbers, driver’s license numbers, national identity numbers, residence permit numbers, and any other official identification references, including associated issue and expiry dates. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.2.</span> Contact Data: This includes the User’s personal and professional email addresses, fixed-line and mobile telephone numbers, fax numbers, and full residential, correspondence, or business addresses, including country, state, city, postal code, and any related contact instructions or preferences. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.3.</span> Financial Data: This includes bank and payment account identifiers such as IBANs, SWIFT/BIC codes, card numbers, account holder names, payment authorisation details, transaction histories including timestamps, counterparties, amounts, currencies, and metadata linked to payments or financial instruments, along with relevant billing information. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.4.</span> Technical Data: This includes the User’s Internet Protocol (IP) address, unique device identifiers such as IMEI or MAC addresses, browser type, version, and settings, operating system details, language preferences, geolocation coordinates and history, time zone settings, and other diagnostic data captured through the User’s interaction with the Website and related Services. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.5.</span> Usage Data: This includes a comprehensive record of the User’s interaction with the Website and Services, including but not limited to URLs visited, entry and exit points, pages viewed, content accessed, search queries, time spent on each page or feature, navigation paths, clickstream activity, error reports, and other activity logs that may be associated with the User’s profile. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.1.6.</span> Marketing and Communications Data: This includes records of the User’s expressed communication preferences, subscriptions, opt-in or opt-out choices, consent records, feedback, survey responses, marketing campaign engagement history, and any correspondence or interactions between the User and the Company for promotional or informational purposes.
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">3.2.</span>. Sensitive personal data, which may include but is not limited to racial or ethnic origin, political opinions, religious or philosophical beliefs, trade union membership, genetic data, biometric data for identification purposes, data concerning health, or data concerning a natural person’s sex life or sexual orientation, will only be collected and processed where lawful grounds exist and with the User’s explicit, informed, and freely given consent, and will be subject to heightened security measures including encryption, restricted access, and additional safeguards to ensure confidentiality and integrity. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 4. Methods of Data Collection </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">4.1</span> Direct Collection: Personal data that is knowingly and intentionally furnished by the User through any medium made available by the Company, including but not limited to completion of Website registration forms, submission of contact or enquiry forms, electronic or physical correspondence including email and postal communications, participation in surveys, completion of contractual documentation, uploading of documents, provision of identification or verification details, or creation and maintenance of a user account. Such collection shall occur in a manner consistent with applicable data protection laws and shall be documented where required by law. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">4.1</span> Automated Technologies: Data passively or automatically gathered by technological means during the User’s interaction with the Website or related Services, which may include but is not limited to HTTP cookies, HTML5 local storage, tracking pixels, web beacons, server access and error logs, embedded scripts, and analytical or performance monitoring tools. Such technologies may capture technical parameters, behavioural patterns, device configurations, and other interaction metadata. Deployment of such technologies shall comply with relevant statutory requirements and, where mandated, be subject to the User’s explicit consent. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">4.1</span> Third-Party Sources: Personal data lawfully obtained from independent or affiliated third parties, which may include without limitation business partners, corporate affiliates, suppliers, contractors, data brokers, publicly accessible governmental or commercial records, industry databases, and other authorised sources. All such data acquisition shall be in compliance with contractual obligations, applicable legal mandates, and data minimisation principles, and shall be subject to verification and integration protocols to ensure accuracy and relevance. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 5. Purposes of Processing </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7; \"> <span style=\"padding-right: 10px;\">5.1</span> We process personal data for purposes that are lawful, necessary, proportionate, and justifiable in the context of our legitimate business operations, ensuring that such processing is carried out in a manner consistent with the principles of transparency, fairness, and accountability. Without limitation, these purposes include: </td>
        </tr>
        <tr>
            <td style=\"padding:5px 20px 20px;\">
                <table>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.1.</span> Delivering, maintaining, operating, and enhancing our Services, including the development of new features, troubleshooting, support services, and ensuring their ongoing functionality, reliability, and usability. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.2.</span> Processing, verifying, authorising, and settling transactions and payments, which includes the validation of payment credentials, prevention of payment-related fraud, reconciliation of accounts, issuance of invoices or receipts, and the recording of financial obligations. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.3.</span> Communicating with Users through all appropriate channels, including but not limited to service notifications, administrative alerts, legal or regulatory notices, and contractual correspondence necessary for the performance of obligations or enforcement of rights. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.4.</span> Tailoring, customising, and optimising the User’s experience on the Website and Services by analysing usage patterns, preferences, and engagement data to provide relevant content, improve navigation, and recommend features or offerings. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.5.</span> Complying with applicable legal, regulatory, and contractual obligations, including but not limited to data protection laws, anti-money laundering (AML) and counter-terrorist financing (CTF) regulations, tax reporting obligations, and sector-specific compliance requirements. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.6.</span> Planning, conducting, and assessing targeted marketing, promotional campaigns, and customer relationship management initiatives, subject always to the User’s right to withdraw consent or opt out of such activities under applicable law. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">5.1.7.</span> Detecting, preventing, investigating, and prosecuting fraudulent, unauthorised, prohibited, or otherwise unlawful activities, including implementing fraud detection mechanisms, monitoring for security breaches, and cooperating with competent authorities for enforcement purposes. </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 6. Legal Basis for Processing </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">6.1.</span> The legal grounds upon which we process personal data are established in accordance with applicable data protection legislation and may include, but are not limited to, the following: </td>
        </tr>
        <tr>
            <td style=\"padding:5px 20px 20px;;\">
                <table>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">6.1.1.</span>Consent provided by the User: The explicit, informed, and freely given agreement by the User to the processing of their personal data for one or more specific purposes, which may be withdrawn at any time without affecting the lawfulness of processing based on consent before its withdrawal. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">6.1.2.</span> Necessity for the performance of a contractual obligation: Processing that is required to enter into, perform, administer, or enforce a contract to which the User is a party, or to take steps at the User’s request prior to entering into such a contract, including the provision of Services or fulfilment of associated obligations. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">6.1.3.</span> Compliance with statutory or regulatory requirements: Processing that is necessary to satisfy obligations imposed on the Company by applicable laws, regulations, judicial orders, governmental directives, or regulatory authorities, which may include obligations relating to financial record-keeping, anti-money laundering, counter-terrorist financing, taxation, or consumer protection. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">6.1.4.</span> The legitimate interests pursued by the Company: Processing undertaken for purposes reasonably necessary to achieve the Company’s lawful and legitimate business interests, including but not limited to security enhancement, fraud prevention, business optimisation, product development, and marketing activities, provided that such interests are balanced against, and do not override, the fundamental rights, freedoms, and interests of the User. </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 7. Data Retention </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">7.1.</span> We will retain personal data strictly for the minimum period necessary to achieve the specific and legitimate purposes for which it was originally collected, or for such extended period as is mandated by applicable statutory, regulatory, contractual, or operational requirements. The determination of retention periods shall take into account the nature and sensitivity of the personal data, the potential risk of harm from unauthorised use or disclosure, the purposes of processing, the existence of any legal, tax, accounting, or auditing obligations, and any applicable limitation periods for legal claims. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">7.2.</span> Upon the expiry of the applicable retention period, the Company shall ensure that the personal data is either irreversibly deleted, rendered permanently anonymous through industry-recognised anonymisation techniques, or securely archived in a manner that restricts further processing except for legitimate legal, regulatory, or evidentiary purposes. All such deletion, anonymisation, or archival processes shall be carried out in accordance with established industry best practices, documented internal procedures, and applicable data protection standards. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 8. Data Sharing and Disclosure </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">8.1.</span> We do not, under any circumstances, engage in the sale, barter, or other forms of commercial exchange of personal data for monetary or other valuable consideration, and we expressly prohibit any activity that could reasonably be interpreted as such under applicable law. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">8.2.</span> We may, however, disclose personal data in limited circumstances where such disclosure is lawful, necessary, and proportionate to achieve legitimate purposes, including the following: </td>
        </tr>
        <tr>
            <td style=\"padding:5px 20px 20px;\">
                <table>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">8.2.1.</span> Service providers, contractors, and professional advisers who are engaged to perform specific services or functions on our behalf, provided that such parties are bound by written agreements imposing strict contractual obligations of confidentiality, data protection, and security consistent with applicable legal requirements, and are prohibited from using the data for any purpose other than the provision of services to the Company. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">8.2.2.</span> Regulatory bodies, judicial authorities, governmental agencies, and law enforcement entities where such disclosure is mandated by applicable law, court order, subpoena, regulatory directive, or other lawful compulsion, or is otherwise necessary to establish, exercise, or defend legal claims. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">8.2.3.</span> Third parties, including potential or actual acquirers, investors, successors, or assignees, in connection with mergers, acquisitions, corporate reorganisations, restructuring, financing, asset sales, or other strategic transactions, subject always to the execution of robust confidentiality and non-disclosure agreements, and provided that the recipient undertakes to process the personal data solely in accordance with the purposes for which it was originally collected. </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 9. Cookies and Tracking Technologies </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">9.1.</span> We utilize cookies and similar technologies, including but not limited to HTTP cookies, HTML5 local storage, tracking pixels, web beacons, and session identifiers, for the primary purposes of enhancing Website functionality, improving operational efficiency, personalising and optimising the User experience, and conducting detailed analysis of Website traffic patterns, usage trends, and engagement metrics. Such technologies may collect information about the User’s device, browser type, operating system, referring URLs, pages visited, time spent on each page, and other interaction data, and may be deployed either by the Company directly or through authorised third-party service providers acting on our behalf, in compliance with applicable legal requirements and, where mandated, subject to the User’s informed consent. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">9.2.</span> Users may, at their discretion, disable or restrict cookies and similar technologies through their browser or device settings, implement opt-out mechanisms provided by relevant third parties, or use other available tools to manage tracking preferences. However, the User acknowledges and accepts that certain Website features, functionalities, and services may be degraded, limited, or rendered inoperable as a direct consequence of disabling such technologies, and that the Company shall bear no responsibility or liability for any resulting impact on the performance or availability of the Services. </td>
        </tr>
        <tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 10. Cookies and Tracking Technologies </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">10.1.</span> We implement, maintain, and periodically review a comprehensive suite of technical, administrative, and physical safeguards that are designed in accordance with prevailing industry standards and applicable legal requirements to ensure the confidentiality, integrity, and availability of personal data, and to protect such data against accidental, unlawful, or unauthorised access, acquisition, disclosure, alteration, loss, misuse, or destruction. Such safeguards may include, without limitation, encryption of data in transit and at rest, multi-factor authentication, network firewalls, intrusion detection and prevention systems, regular vulnerability assessments, role-based access controls, employee training in data protection protocols, and secure data storage facilities with controlled access. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">10.2.</span> While we employ rigorous and continually updated security protocols to mitigate risks, Users expressly acknowledge and agree that no method of data transmission over the Internet, or method of electronic storage, can be guaranteed to be entirely secure, and that the Company cannot and does not warrant absolute security of any personal data transmitted or stored electronically. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 11. User Rights </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.</span>Subject always to applicable data protection and privacy laws, and to the extent permitted thereunder, Users are entitled to exercise the following rights, each of which shall be processed by the Company in accordance with established legal procedures and within statutory timelines: </td>
        </tr>
        <tr>
            <td style=\"padding:5px 20px 20px;\">
                <table>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.1.</span> The right to request, and obtain from the Company, confirmation as to whether or not personal data concerning them is being processed, and, where that is the case, to access such personal data and receive copies thereof in a structured, commonly used, and machine-readable format, together with information regarding the purposes of processing, categories of data processed, recipients or categories of recipients, retention periods, and their associated rights. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.2.</span>The right to request the rectification, amendment, or completion of any personal data held by the Company that is inaccurate, outdated, misleading, or incomplete, and to require that such corrections be made without undue delay. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.3.</span> The right to request the deletion, erasure, or removal of personal data in circumstances where such processing is no longer necessary for the purposes for which it was collected, where consent has been withdrawn, where there is no overriding legitimate ground for retention, or where the processing is otherwise unlawful, subject always to any overriding legal obligations to retain such data. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.4.</span> The right to request the restriction of processing of their personal data, or to object to such processing, including processing for direct marketing purposes, on grounds relating to their particular situation, in accordance with applicable legal standards. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.5.</span> The right to withdraw, at any time, previously given consent for the processing of their personal data, without affecting the lawfulness of processing carried out prior to such withdrawal. </td>
                    </tr>
                    <tr>
                        <td class="paragraph" style=\"padding:5px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">11.1.6.</span> The right to lodge a formal complaint with the relevant data protection authority or supervisory body in their jurisdiction of residence, place of work, or place of the alleged infringement, in the event that they consider their rights under applicable data protection laws to have been infringed. </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 12. Cross-Border Data Transfers </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">12.1.</span> In circumstances where personal data is transferred, transmitted, accessed, or otherwise made available beyond the territorial jurisdiction of the User, such transfer shall be executed strictly in compliance with all applicable data protection and privacy laws governing cross-border data flows. The Company shall implement and maintain appropriate legal, technical, and organisational safeguards, which may include, without limitation, the use of standard contractual clauses, binding corporate rules, adequacy decisions issued by competent authorities, or other lawful transfer mechanisms, to ensure that the level of protection afforded to such personal data in the recipient jurisdiction is equivalent to, and not materially less protective than, the level of protection mandated in the originating jurisdiction. Such safeguards shall also encompass ongoing monitoring, due diligence, and contractual enforcement measures to preserve the confidentiality, integrity, and security of the personal data throughout the transfer process and subsequent processing activities. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 13. Third-Party Links </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">13.1.</span> Our Website may, for the convenience of the User, contain hyperlinks, embedded links, or other navigational connections to websites, platforms, or digital services operated, controlled, or maintained by independent third parties. The inclusion of any such link does not constitute, and shall not be construed as, an endorsement, sponsorship, or affiliation by the Company with respect to the operators of those websites or their content. The Company expressly disclaims any and all responsibility or liability for the privacy practices, data protection standards, security measures, terms of use, content accuracy, lawfulness, or any other aspect of such third-party websites. Users are strongly advised to review and familiarise themselves with the applicable privacy policies, terms of service, and other governing documents of any third-party websites prior to accessing, using, or disclosing personal data to such sites. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 14. Changes to this Policy </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">14.1.</span> The Company expressly reserves the unrestricted right, exercisable at its sole and absolute discretion, to amend, revise, supplement, or otherwise update this Policy, in whole or in part, at any time and without the obligation to provide prior notice, except where such notice is required by applicable law. Any amendment or update that materially alters the scope, purpose, or nature of the processing of personal data shall be communicated to Users through appropriate and proportionate channels, which may include but are not limited to email notifications, in-website banners, pop-up alerts, or other direct communication methods deemed suitable by the Company. All such amendments or updates shall take immediate effect upon publication, unless otherwise specified, and the “Last Updated” date at the commencement of this Policy shall be modified to reflect the date on which the most recent changes became effective. </td>
        </tr>
        <tr>
            <td style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 15. Governing Law and Dispute Resolution </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">15.1.</span> This Policy, and any non-contractual obligations arising out of or in connection with it, shall be governed by, interpreted, and construed in accordance with the substantive laws of the United Arab Emirates, without giving effect to any choice of law or conflict of law principles that would result in the application of the laws of any other jurisdiction. </td>
        </tr>
        <tr>
            <td class="paragraph" style=\"padding:10px 20px 20px; font-size:16px; line-height:1.7;\"> <span style=\"padding-right: 10px;\">15.2.</span> Any dispute, controversy, or claim arising out of, relating to, or in connection with this Policy, including any question regarding its existence, validity, interpretation, performance, or termination, shall be referred to and finally resolved by binding arbitration administered under the DIFC-LCIA Arbitration Rules, as in force at the time of the dispute, which rules are deemed incorporated by reference into this clause. The seat, or legal place, of arbitration shall be the Dubai International Financial Centre (DIFC). The arbitration proceedings shall be conducted in the English language, before one or more arbitrators appointed in accordance with the said rules, and the arbitral award shall be final and binding on the parties, with no right of appeal to the extent permitted by applicable law. </td>
        </tr>
        <tr>
            <td class="sub-heading" style=\"padding:20px; font-size:20px; font-weight:600; color:#1E48DE;\"> 16. Contact Information </td>
        </tr>
        <tr>
            <td style=\"padding:0px 20px; font-size:16px; line-height:1.7;\"> For questions, contact us at <a href=\"mailto:support@fortexx.net\" style=\"color:#1E48DE; text-decoration:none;\">support@fortexx.net</a>. </td>
        </tr>
    </table>
</body>

</html> fortexx – Transparent Credit Card Processing A post from smash-admin on fortexx provided by: https://fortexx.net' where code='Privacy Policy'
END


