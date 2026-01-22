--- Adding Columns In Template Table ---
-- Add Action column if not exists
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns 
    WHERE Name = 'Action'
      AND Object_ID = Object_ID('Common.Template')
)
BEGIN
    ALTER TABLE Common.Template
    ADD Action VARCHAR(100) NULL;
END
 
 
-- Add State column if not exists
IF NOT EXISTS (
    SELECT 1
    FROM sys.columns 
    WHERE Name = 'State'
      AND Object_ID = Object_ID('Common.Template')
)
BEGIN
    ALTER TABLE Common.Template
    ADD State VARCHAR(100) NULL;
END


------------ Banks Scripts ---------------

---- Bank Account Creation for Paybase ---

IF EXISTS (
    SELECT 1 FROM Common.Template 
    WHERE State = 'Approved' AND [Action] = 'Account Creation'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent ='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p>
<p>Your IBAN and Crypto wallet are now active and ready to use.</p>
<p>Log in to your {{CompanyName}} account to begin sending, receiving, and managing your business payments.</p>
<p>If you have any questions or need support, your onboarding specialist Sarah is available at 
<strong>sarah.torres@paybase.ch</strong>.
</p>
<p>Thank you for choosing {{CompanyName}}. We look forward to supporting your business payments.</p>
<p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>'
    WHERE State='Approved'
    AND [Action] = 'Account Creation';
END

-- Update Status only if matching record exists---
IF EXISTS (
    SELECT 1 FROM Common.Template 
    WHERE [State] IN ('Submitted', 'Rejected', 'Pending')
    AND [Action] = 'Account Creation'
)
BEGIN
    UPDATE Common.Template
    SET Status = 0
    WHERE [State] IN ('Submitted', 'Rejected', 'Pending')
    AND [Action] = 'Account Creation';
END


-------Banks Paybase status change----------


UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Submitted', 'Pending', 'Rejected')
AND [Action] = 'BankWithdrawFiat';
 
UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Submitted', 'Pending', 'Rejected')
AND [Action] = 'BankDepositFiat';
-------Banks Paybase status change----------



---- Bank Account Creation for Paybase ---



---- Bank Account Creation Other Projects---
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Account Creation' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Account Request Has Been Submitted', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Request Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Thank you for submitting your bank account request. We have received your application and it is currently under initial review. </p> <p> You will be notified as soon as the next update is available. </p> <p> If you have any questions, please feel free to reach out to our support team at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Account Creation',--ScreenName
         NULL, --AdminTemplateContent
        'Account Creation', --Action
        'Submitted' --State
        );
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Account Creation' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Account Request Is Under Review', --Subject
        '<html><head> <meta charset="UTF-8" /> <title>Bank Account Under Review</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Your bank account request is currently <strong>under review</strong> by our team. </p> <p> This step is required to verify your information and complete the onboarding assessment. </p> <p> No action is required from your side at this moment. We will notify you once the review is completed. </p> <p> If you have any questions, please feel free to reach out to our support team at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Thank you for your patience.<br> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Account Creation',--ScreenName
         NULL, --AdminTemplateContent
        'Account Creation', --Action
        'Pending' --State
        );
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Account Creation' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Account Has Been Approved', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We are pleased to inform you that your bank account has been <strong>successfully approved</strong>. </p> <p><strong>Your Account Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number / IBAN: <strong>{{AccountNumberOrIBAN}}</strong><br> Sort Code / BIC / IFSC Code: <strong>{{SortCodeOrBICOrIFSC}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Account Creation',--ScreenName
         NULL, --AdminTemplateContent
        'Account Creation', --Action
        'Approved' --State
        );
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Account Creation' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Account Request Rejected', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Request Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We regret to inform you that your bank account request has been <strong>rejected</strong>. </p> <p> Based on our review, we are unable to proceed with the account creation at this time. </p> <p> <strong>Reason:</strong> {{RejectionReason}} </p> <p> You may reapply after addressing the reason mentioned above. </p> <p> For further clarification or assistance, please reach out to our support team at <strong>{{SupportEmail}}</strong>. </p> <p>Thank you for your understanding.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Account Creation',--ScreenName
         NULL, --AdminTemplateContent
        'Account Creation', --Action
        'Rejected' --State
        );
END;


--- Bank Account Creation ---


---- Bank Deposit Fiat ---
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankDepositFiat' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Deposit Has Been Successfully Submitted', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Deposit',--ScreenName
         NULL, --AdminTemplateContent
        'BankDepositFiat', --Action
        'Submitted' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankDepositFiat' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Deposit Is Pending', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Deposit',--ScreenName
         NULL, --AdminTemplateContent
        'BankDepositFiat', --Action
        'Pending' --State
        );
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankDepositFiat' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Deposit Has Been Approved', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Deposit',--ScreenName
         NULL, --AdminTemplateContent
        'BankDepositFiat', --Action
        'Approved' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankDepositFiat' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Deposit Has Been Rejected', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Deposit',--ScreenName
         NULL, --AdminTemplateContent
        'BankDepositFiat', --Action
        'Rejected' --State
        );
END;



--------------- Banks Withdraw Script --------------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankWithdrawFiat' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Withdraw Has Been Successfully Submitted', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Withdraw',--ScreenName
         NULL, --AdminTemplateContent
        'BankWithdrawFiat', --Action
        'Submitted' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankWithdrawFiat' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Withdraw Is Pending', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Withdraw',--ScreenName
         NULL, --AdminTemplateContent
        'BankWithdrawFiat', --Action
        'Pending' --State
        );
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankWithdrawFiat' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Withdraw Has Been Approved', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Withdraw',--ScreenName
         NULL, --AdminTemplateContent
        'BankWithdrawFiat', --Action
        'Approved' --State
        );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'BankWithdrawFiat' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Banks', --Code
         'Your Bank Withdraw Has Been Rejected', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>. </p> <p><strong>Transaction Details</strong></p> <p> Type: <strong>{{TransactionType}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br> Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p> <p> If you have any questions regarding this transaction status, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Banks', --Type
        'Banks', --AppName
        'Withdraw',--ScreenName
         NULL, --AdminTemplateContent
        'BankWithdrawFiat', --Action
        'Rejected' --State
        );
END;



------------ Banks Scripts ---------------

---- Template Scripts -----





-----Payees Fiat , Crypto------



------Fast-Xe Payeee-------

IF NOT EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'PayeeCompliance')
BEGIN
INSERT INTO Common.TenantConfigurations(Id,Name,ValueorJson,CreatedDate,CreatedBy,Status)
VALUES(NEWID(),'PayeeCompliance',
        '{ "PayeeCompliance": "Basic" }',
        GETDATE(),
        'System',1);
END;



------Fast-Xe Payeee-------


------Other Projects Payeee-------

IF NOT EXISTS (SELECT 1 FROM Common.TenantConfigurations WHERE Name = 'PayeeCompliance')
BEGIN
INSERT INTO Common.TenantConfigurations(Id,Name,ValueorJson,CreatedDate,CreatedBy,Status)
VALUES(NEWID(),'PayeeCompliance',
        '{ "PayeeCompliance": "Full" }',
        GETDATE(),
        'System',1);
END;


------Other Projects Payeee-------

----------PayBase EUR----------

----No Bank Account Type for EUR Currency in PayBase and GBP-----------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p>{{#if IsBasic}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}{{#if IsFull}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} {{#if ShowHash}} Hash: <strong>{{HashValue}}</strong><br> {{/if}} {{#if ShowAmount}} Amount: <strong>{{AmountValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}<p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © <strong>{{CompanyName}} Team</strong>. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payee',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Submitted');
END;




IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p>{{#if IsBasic}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}{{#if IsFull}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} {{#if ShowHash}} Hash: <strong>{{HashValue}}</strong><br> {{/if}} {{#if ShowAmount}} Amount: <strong>{{AmountValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}<p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © <strong>{{CompanyName}} Team</strong>. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payee Crypto',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p><p>Rejection Reason : <strong>{{RejectionReason}}</strong></p>{{#if IsBasic}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}{{#if IsFull}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} {{#if ShowHash}} Hash: <strong>{{HashValue}}</strong><br> {{/if}} {{#if ShowAmount}} Amount: <strong>{{AmountValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}<p> For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © <strong>{{CompanyName}} Team</strong>. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payee',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Rejected');
END;






IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}}{{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country:<strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p> If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}}{{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p> If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p>Rejection Reason : <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p> For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>WWe regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p><p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p><p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p> If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}}{{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p><p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p> If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;



----------PayBase EUR----------


----Need Bank Account Type for EUR Currency Fast-Xe Projects-----------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee. </p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p>Rejection Reason : <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr></table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;




IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='ALL')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p> If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'ALL',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='ALL')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'ALL',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='ALL')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p><strong>Rejection Reason:</strong> <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>You will be notified once the verification process is completed.</p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'ALL',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='INR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> IFSC Code: <strong>{{IFSCCode}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'INR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='INR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> IFSC Code: <strong>{{IFSCCode}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'INR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='INR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> IFSC Code: <strong>{{IFSCCode}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'INR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='USD')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Route Number: <strong>{{RouteNumber}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'USD',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='USD')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo Section --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Main Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p>  <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Route Number: <strong>{{RouteNumber}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'USD',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='USD')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo Section --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Main Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Route Number: <strong>{{RouteNumber}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'USD',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your payee request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed. </p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p><p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your payee request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}}{{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p><p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p> If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Payee Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>WWe regret to inform you that your payee request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p><p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;




IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Unverified')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Payee Details Have Been Saved as a Unverified',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Payee Unverified Saved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>Your payee information has been saved as a unverified. You may review, update, and submit the payee details at your convenience.</p> {{#if IsBasic}} <p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong> </p> {{/if}} {{#if IsFull}} <p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong> </p> {{/if}} <p>If you need assistance completing your payee submission, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'Payee',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Unverified');
END;




----Need Bank Account Type for EUR Currency other Projects-----------------

-----Payees Fiat , Crypto------

-----Payees Fiat , Crypto Rapidz------





IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Unverified')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Address Book Details Have Been Saved as a Unverified',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Unverified Saved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>Your address book information has been saved as a unverified. You may review, update, and submit the address book details at your convenience.</p> {{#if IsBasic}} <p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong> </p> {{/if}} {{#if IsFull}} <p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong> </p> {{/if}} <p>If you need assistance completing your address book submission, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'Payee',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Unverified');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p>{{#if IsBasic}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}{{#if IsFull}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} {{#if ShowHash}} Hash: <strong>{{HashValue}}</strong><br> {{/if}} {{#if ShowAmount}} Amount: <strong>{{AmountValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}<p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © <strong>{{CompanyName}}</strong>. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payee',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Submitted');
END;




IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book.</p>{{#if IsBasic}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}{{#if IsFull}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} {{#if ShowHash}} Hash: <strong>{{HashValue}}</strong><br> {{/if}} {{#if ShowAmount}} Amount: <strong>{{AmountValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}<p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © <strong>{{CompanyName}}</strong>. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payee Crypto',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Crypto' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Crypto','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="700" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p><p>Rejection Reason : <strong>{{RejectionReason}}</strong></p>{{#if IsBasic}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}{{#if IsFull}}<p> <strong>Beneficiary Details</strong><br> Favorite Name: <strong>{{BeneficiaryName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} {{#if IsFirstParty}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> {{/if}} Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong><br> Currency: <strong>{{Currency}}</strong><br> Network: <strong>{{Network}}</strong><br> Wallet Address: <strong>{{WalletAddress}}</strong><br> Source: <strong>{{Source}}</strong><br> {{#if ShowProofType}} Proof Type: <strong>{{ProofTypeValue}}</strong><br> {{/if}} {{#if ShowHash}} Hash: <strong>{{HashValue}}</strong><br> {{/if}} {{#if ShowAmount}} Amount: <strong>{{AmountValue}}</strong><br> {{/if}} Date & Time: <strong>{{DateTime}}</strong></p>{{/if}}<p> For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © <strong>{{CompanyName}}</strong>. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payee',
        'Payee',
        'Payee Crypto',NULL,'Payee Crypto','Rejected');
END;







IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book. </p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='EUR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p>Rejection Reason : <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr></table></body></html>',
        1,
        'EUR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='ALL')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p> If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'ALL',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='ALL')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'ALL',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='ALL')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p><strong>Rejection Reason:</strong> <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>You will be notified once the verification process is completed.</p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'ALL',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='INR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> IFSC Code: <strong>{{IFSCCode}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'INR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='INR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> IFSC Code: <strong>{{IFSCCode}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'INR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='INR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> IFSC Code: <strong>{{IFSCCode}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'INR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='USD')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Route Number: <strong>{{RouteNumber}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'USD',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='USD')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo Section --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Main Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book.</p> <p><strong>Rejection Reason</strong></p> <p><strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Route Number: <strong>{{RouteNumber}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'USD',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='USD')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo Section --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Main Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{AccountNumber}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Route Number: <strong>{{RouteNumber}}</strong><br> Swift: <strong>{{Swift}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'USD',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p> If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered payee. </p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}}Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p> If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='GBP')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>WWe regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> Rejection Reason : <strong>{{RejectionReason}}</strong> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Email: <strong>{{PayeeEmail}}</strong><br> Phone Number: <strong>{{PhoneNumber}}</strong><br> Country: <strong>{{Country}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> {{#if ShowLocalBankDetails}} Account Number: <strong>{{AccountNumber}}</strong><br> Sort Code: <strong>{{SortCode}}</strong><br> {{/if}} {{#if ShowIbanDetails}} {{#if IBAN}}IBAN: <strong>{{IBAN}}</strong><br>{{/if}} {{#if BIC}}BIC: <strong>{{BIC}}</strong><br>{{/if}} {{/if}} Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> City: <strong>{{BankCity}}</strong><br> Postal Code: <strong>{{BankPostalCode}}</strong></p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}} Team. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'GBP',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;




-----Payees Fiat , Crypto Rapidz------



-------------------------------------------Exchange Scripts --------------------------------------


--> Buy Pending 

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Buy','Buy Transaction Is Pending','<!DOCTYPE html>
<html>

<head>
    <meta charset="UTF-8" />
    <title>Transaction {{Status}}</title>
</head>

<body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
        <tr>
            <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->
                    <tr>
                        <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>
                    </tr> <!-- Body -->
                    <tr>
                        <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                            <p>Dear <strong>{{CustomerName}}</strong>,</p>
                            <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>
                            <p><strong>Transaction Details</strong></p>
                            <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>
                            <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>
                            <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>
                        </td>
                    </tr> <!-- Footer -->
                    <tr>
                        <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>

</html>',
        1,
        'Buy',
        'Exchange',
        'Buy',NULL,'Buy crypto','Pending'
    );
END;

--> Buy Approved

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Buy','Buy Transaction Has Been Approved','<!DOCTYPE html>
<html>

<head>
    <meta charset="UTF-8" />
    <title>Transaction {{Status}}</title>
</head>

<body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
        <tr>
            <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->
                    <tr>
                        <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>
                    </tr> <!-- Body -->
                    <tr>
                        <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                            <p>Dear <strong>{{CustomerName}}</strong>,</p>
                            <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>
                            <p><strong>Transaction Details</strong></p>
                            <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>
                            <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>
                            <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>
                        </td>
                    </tr> <!-- Footer -->
                    <tr>
                        <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>

</html>',
        1,
        'Buy',
        'Exchange',
        'Buy',NULL,'Buy crypto','Approved'
    );
END;

--Buy Failed

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' and State='Failed')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Buy','Buy Transaction Is Failed','<!DOCTYPE html>
<html>

<head>
    <meta charset="UTF-8" />
    <title>Transaction {{Status}}</title>
</head>

<body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
        <tr>
            <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->
                    <tr>
                        <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>
                    </tr> <!-- Body -->
                    <tr>
                        <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                            <p>Dear <strong>{{CustomerName}}</strong>,</p>
                            <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>
                            <p><strong>Transaction Details</strong></p>
                            <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>
                            <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>
                            <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>
                        </td>
                    </tr> <!-- Footer -->
                    <tr>
                        <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>

</html>',
        1,
        'Buy',
        'Exchange',
        'Buy',NULL,'Buy crypto','Failed'
    );
END;

------------------------------------------------------------------------------------------------------------------------------------


--> Sell Pending

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Sell','Sell Transaction Is Pending',
        '<!DOCTYPE html>
<html>

<head>
    <meta charset="UTF-8" />
    <title>Transaction {{Status}}</title>
</head>

<body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
        <tr>
            <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->
                    <tr>
                        <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>
                    </tr> <!-- Body -->
                    <tr>
                        <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                            <p>Dear <strong>{{CustomerName}}</strong>,</p>
                            <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>
                            <p><strong>Transaction Details</strong></p>
                            <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>
                            <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>
                            <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>
                        </td>
                    </tr> <!-- Footer -->
                    <tr>
                        <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>

</html>',
        1,
        'Sell',
        'Exchange',
        'Sell',NULL,'Sell crypto','Pending'
    );
END;

--> Sell Approved

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Sell','Sell Transaction Has Been Approved',
        '<!DOCTYPE html>
<html>

<head>
    <meta charset="UTF-8" />
    <title>Transaction {{Status}}</title>
</head>

<body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
        <tr>
            <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->
                    <tr>
                        <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>
                    </tr> <!-- Body -->
                    <tr>
                        <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                            <p>Dear <strong>{{CustomerName}}</strong>,</p>
                            <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>
                            <p><strong>Transaction Details</strong></p>
                            <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>
                            <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>
                            <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>
                        </td>
                    </tr> <!-- Footer -->
                    <tr>
                        <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>

</html>',
        1,
        'Sell',
        'Exchange',
        'Sell',NULL,'Sell crypto','Approved'
    );
END;

--> Sell Failed

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' and State='Failed')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Sell','Sell Transaction Is Failed',
        '<!DOCTYPE html>
<html>

<head>
    <meta charset="UTF-8" />
    <title>Transaction {{Status}}</title>
</head>

<body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">
    <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">
        <tr>
            <td align="center">
                <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->
                    <tr>
                        <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>
                    </tr> <!-- Body -->
                    <tr>
                        <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">
                            <p>Dear <strong>{{CustomerName}}</strong>,</p>
                            <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>
                            <p><strong>Transaction Details</strong></p>
                            <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>
                            <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>
                            <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>
                        </td>
                    </tr> <!-- Footer -->
                    <tr>
                        <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>

</html>',
        1,
        'Sell',
        'Exchange',
        'Sell',NULL,'Sell crypto','Failed'
    );
END;

-------------------------------------------------------------------------------------------------------------------


--OnBoarding--



--Welcome Email
----------------
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Registration' and State='Registered')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Registration', --Code
         'Welcome to {{CompanyName}}–Let’s Get Started', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>Welcome Email</title><style> body { margin: 0; padding: 0; background-color: #f4f4f4; font-family: Arial, sans-serif; } table { width: 100%; border-spacing: 0; } .container { max-width: 600px; margin: auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 12px rgba(0,0,0,0.1); } .header { padding: 20px; text-align: center; background-color: #ffffff !important; /* removed background */ } .header img { max-width: 150px; height: auto; } .content { padding: 25px; font-size: 15px; color: #333; line-height: 1.6; } .footer { background-color: #f4f4f4; padding: 15px; text-align: center; font-size: 12px; color: #777; } @media only screen and (max-width: 600px) { .content { padding: 18px; } }</style></head><body><table role="presentation"> <tr> <td> <div class="container"> <!-- Header WITH UPDATED LOGO --> <div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </div> <!-- Content --> <div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> It is our pleasure to welcome you to <strong>{{CompanyName}}</strong>. We are delighted that you have chosen us as your trusted financial services partner. Our focus is to ensure your experience with us is seamless, transparent, and efficient from the very beginning. </p> <p> Over the next few days, you will receive further information about your account access, important guidelines, and relevant timelines. If you need assistance at any stage, please contact us at <a href="mailto:{{SupportMail}}">{{SupportMail}}</a>. </p> <p> We value the trust you have placed in <strong>{{CompanyName}}</strong> and look forward to building a strong and lasting relationship with you. </p> <p> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </div> <!-- Footer --> <div class="footer"> © {{CompanyName}} — All Rights Reserved. </div> </div> </td> </tr></table></body></html>',
        1, --Status
        'Registration', --Type
        'Onboard', --AppName
        'Registration',--ScreenName
         NULL, --AdminTemplateContent
        'Registration', --Action
        'Approval In Progress' --State
        );
END;

--------------------


---- Account subject changes in FAST-XE --  

update Common.Template set Subject='Account has been closed'where action='customer' and state='Closed'
update Common.Template set Subject='Account is currently under review'where action='customer' and state='Under Review'
update Common.Template set Subject='Account has been approved'where action='customer' and state='Approved'
update Common.Template set Subject='Account has been rejected'where action='customer' and state='Rejected'

---- Account subject changes in FAST-XE --  


---- Account Template change in Paybase --  

IF EXISTS (
    SELECT 1 
    FROM Common.Template
    WHERE ScreenName = 'Customer'
      AND Action = 'Customer'
      AND State='Approved'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr>  <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p><p>We’re happy to inform you that your application has been approved.                               Our team is now actively working to finalize your {{CompanyName}} account setup                               and will notify you as soon as it is ready to use.</p>                                <p>If you have any questions or need support, your onboarding specialist Sarah is available at                                   <strong>sarah.torres@paybase.ch</strong>.                              </p>                                <p>Thank you for choosing {{CompanyName}}. We look forward to supporting your business payments.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>'
    WHERE ScreenName = 'Customer'
      AND Action = 'Customer'
      AND State='Approved'
END

---- Account Template change in Paybase --  


--Account Approve Email Other Projects ----

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Customer' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Customer', --Code
         'Your account has been approved', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Onboarding Completed</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Header / Logo (NO BACKGROUND) --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We are pleased to inform you that your onboarding with <strong>{{CompanyName}}</strong> has been successfully completed and your account is now active. </p> <p> You may now access your account using the link below: </p> <p style="text-align:center; margin:25px 0;"> <a href="{{LoginURL}}" style="background:#1a73e8; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:6px; display:inline-block; font-size:16px;"> Login to Your Account </a> </p> <p> If you require any assistance, please feel free to contact our support team at <strong>{{SupportEmail}}</strong>. </p> <p> Thank you for choosing <strong>{{CompanyName}}</strong>. We look forward to supporting your financial service needs. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CurrentYear}} {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Customer', --Type
        'Customer', --AppName
        'Customer',--ScreenName
         NULL, --AdminTemplateContent
        'Customer', --Action
        'Approved' --State
        );
END;


--Account underreview For Paybase-----




UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Closed')
AND [Action] = 'Customer';
 


--Account underreview For Paybase-----
--------------


--Account Rejected For Paybase-----

IF EXISTS (
    SELECT 1 
    FROM Common.Template
    WHERE ScreenName = 'Customer'
      AND Action = 'Customer'
      AND State = 'Rejected'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent = '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>Thank you for submitting your application.</p>
<p>After completing our review, we’re unable to approve your <strong>{{CompanyName}}</strong> account at this time.</p>
<p>Thank you for your interest in {{CompanyName}}.</p>
<p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>'
    WHERE ScreenName = 'Customer'
      AND Action = 'Customer'
      AND State = 'Rejected'
END




UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Closed')
AND [Action] = 'Customer';
 


--Account Rejected For Paybase-----


--Account Rejected

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Customer' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Customer', --Code
         'Your account has been rejected.', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Onboarding Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Header / Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We regret to inform you that your onboarding with <strong>{{CompanyName}}</strong> has been <strong>rejected</strong> after a detailed review. </p> <p> <strong>Reason:</strong><br> {{RejectionReason}} </p> <p> If you require any assistance or clarification, please contact our support team at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Customer', --Type
        'Customer', --AppName
        'Customer',--ScreenName
         NULL, --AdminTemplateContent
        'Customer', --Action
        'Rejected' --State
        );
END;

-----------------

--Account Closed


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Customer' and State='Closed')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Customer', --Code
         'Your account has been closed.', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Onboarding Closed</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Header / Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your onboarding process with <strong>{{CompanyName}}</strong> has been closed. </p> <p> This action has been taken based on the final review of your application. If you believe this was done in error or would like to reinitiate the process, please contact our support team. </p> <p> You may reach us anytime at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> BWarm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CurrentYear}} {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Customer', --Type
        'Customer', --AppName
        'Customer',--ScreenName
         NULL, --AdminTemplateContent
        'Customer', --Action
        'Closed' --State
        );
END;

-----------------


--Account underreview For Paybase-----

IF EXISTS (
    SELECT 1 
    FROM Common.Template
    WHERE ScreenName = 'Customer' 
      AND [Action] = 'Customer' 
      AND [State] = 'Under Review'
)
BEGIN
    UPDATE Common.Template 
    SET TemplateContent = '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p><p>We wanted to let you know that your verification application is now in <strong>Pending</strong> status. Our compliance team is continuing the review to ensure everything meets our requirements.</p><p><strong>What happens next?</strong></p><ul style="padding-left:20px;"><li>Your application is currently under review</li><li>We will reach out if any additional information is required</li><li>Once approved, your IBAN and Crypto wallet will be activated</li></ul><p>If you have any questions in the meantime, your onboarding specialist Sarah is available at <strong>sarah.torres@paybase.ch</strong>.</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>'
    WHERE ScreenName = 'Customer' 
      AND [Action] = 'Customer' 
      AND [State] = 'Under Review';
END


UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Closed')
AND [Action] = 'Customer';
 


--Account underreview For Paybase-----



--Account underreview


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Customer' and State='Under Review')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'Customer', --Code
         'Your account is currently under review.', --Subject
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Onboarding Under Review</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Header / Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Thank you for completing your onboarding with <strong>{{CompanyName}}</strong>. Your Account is currently <strong>under review</strong> by our compliance team. </p> <p> We will notify you once the review is complete. If any further information or documents are required, our team will contact you directly. </p> <p> If you require any assistance, please feel free to contact our support team at <strong>{{SupportEmail}}</strong>. </p> <p> Thank you for choosing <strong>{{CompanyName}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, --Status
        'Customer', --Type
        'Customer', --AppName
        'Customer',--ScreenName
         NULL, --AdminTemplateContent
        'Customer', --Action
        'Under Review' --State
        );
END;

----------------------

--KYC Approved


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYC' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYC', --Code
         'Your KYC Verification Approved', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYC Approved</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your <strong>KYC verification has been successfully approved</strong>.</p> <p>Your identity has been verified, and this step has been completed successfully.</p> <p>If you need assistance, please contact us at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for completing your verification and for choosing <strong>{{CompanyName}}</strong>.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYC', --Type
        'KYC', --AppName
        'KYC',--ScreenName
         NULL, --AdminTemplateContent
        'KYC', --Action
        'Approved' --State
        );
END;

---
----- KYB For Paybase need to show Status ----

UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Approved', 'Pending', 'Rejected','Submitted','Init')
AND [Action] = 'KYB';

----- KYB For Paybase ----



--KYB Approved


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYB' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYB', --Code
         'Your KYB Verification Approved', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYB Approved</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your <strong>KYB verification has been successfully approved</strong>.</p> <p>Your identity has been verified, and this step has been completed successfully.</p> <p>If you need assistance, please contact us at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for completing your verification and for choosing <strong>{{CompanyName}}</strong>.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYB', --Type
        'KYB', --AppName
        'KYB',--ScreenName
         NULL, --AdminTemplateContent
        'KYB', --Action
        'Approved' --State
        );
END;


--------------------

--KYC Pending


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYC' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYC', --Code
         'Your KYC Verification Pending ', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYC Pending</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>Your <strong>KYC verification is currently pending</strong>. Our team is reviewing your submitted documents.</p> <p>If any additional information is required, we will notify you immediately.</p> <p>For assistance, please contact our support team at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for your patience and cooperation.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYC', --Type
        'KYC', --AppName
        'KYC',--ScreenName
         NULL, --AdminTemplateContent
        'KYC', --Action
        'Pending' --State
        );
END;

---
IF EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE State = 'Pending' AND Action = 'KYC'
)
BEGIN
    UPDATE Common.Template
    SET TemplateContent='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p><p>Thank you for submitting your verification documents.</p> <p>We confirm that your information has been received, and our compliance team is now reviewing your application.</p>                               <p><strong>What happens next?</strong></p> <ul style="padding-left:20px;"> <li>Your application is currently under review</li> <li>We will reach out if any additional information is required</li> <li>Once approved, your IBAN and Crypto wallet will be activated</li> </ul>                               <p>If you have any questions, your onboarding specialist Sarah is available at <strong>sarah.torres@paybase.ch</strong>. </p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>'
    WHERE State='Pending' AND Action='KYC'
END


--KYB Pending


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYB' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYB', --Code
         'Your KYB Verification Pending ', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYB Pending</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>Your <strong>KYB verification is currently pending</strong>. Our team is reviewing your submitted documents.</p> <p>If any additional information is required, we will notify you immediately.</p> <p>For assistance, please contact our support team at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for your patience and cooperation.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYB', --Type
        'KYB', --AppName
        'KYB',--ScreenName
         NULL, --AdminTemplateContent
        'KYB', --Action
        'Pending' --State
        );
END;

----------------

--KYC Rejected


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYC' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYC', --Code
         'Your KYC Verification Rejected', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYC Rejected</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your <strong>KYC verification could not be approved</strong>.</p> <p>Reason:<br><strong>{{RejectionReason}}</strong></p> <p>You may resubmit your documents by logging into your account and uploading the corrected or additional information.</p> <p>If you need help, contact us at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for your understanding, and we look forward to assisting you further.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYC', --Type
        'KYC', --AppName
        'KYC',--ScreenName
         NULL, --AdminTemplateContent
        'KYC', --Action
        'Rejected' --State
        );
END;

-------

--KYB Rejected


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYB' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYB', --Code
         'Your KYB Verification Rejected', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYB Rejected</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your <strong>KYB verification could not be approved</strong>.</p> <p>Reason:<br><strong>{{RejectionReason}}</strong></p> <p>You may resubmit your documents by logging into your account and uploading the corrected or additional information.</p> <p>If you need help, contact us at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for your understanding, and we look forward to assisting you further.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYB', --Type
        'KYB', --AppName
        'KYB',--ScreenName
         NULL, --AdminTemplateContent
        'KYB', --Action
        'Rejected' --State
        );
END;

-----------


--KYC Submitted For Paybase----


IF EXISTS (SELECT 1 
           FROM Common.Template 
           WHERE Action = 'KYC' AND State = 'Submitted')
BEGIN
    UPDATE Common.Template 
    SET TemplateContent = '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Bank Account Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p><p>Thank you for submitting your verification documents.</p>
<p>We confirm that your information has been received, and our compliance team is now reviewing your application.</p>
<p><strong>What happens next?</strong></p>
<ul style="padding-left:20px;">
<li>Your application is currently under review</li>
<li>We will reach out if any additional information is required</li>
<li>Once approved, your IBAN and Crypto wallet will be activated</li>
</ul>
<p>If you have any questions, your onboarding specialist Sarah is available at
<strong>sarah.torres@paybase.ch</strong>.
</p><p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>'
    WHERE Action = 'KYC' AND State = 'Submitted';
END

UPDATE Common.Template
SET Status = 0
WHERE [State] IN ('Approved', 'Rejected', 'Pending','Init')
AND [Action] = 'KYC';



--KYC Submitted For Paybase----



--KYC Submitted Other Projects----


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYC' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYC', --Code
         'Your KYC Verification Submitted', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYC Submitted</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your <strong> KYC documents have been successfully submitted</strong>. Our compliance team has started reviewing your information.</p> <p>You will receive an update as soon as the review is completed.</p> <p>If you have any questions, please contact our support team at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for choosing <strong>{{CompanyName}}</strong>.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYC', --Type
        'KYC', --AppName
        'KYC',--ScreenName
         NULL, --AdminTemplateContent
        'KYC', --Action
        'Submitted' --State
        );
END;



--KYB Submitted


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYB' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYB', --Code
         'Your KYB Verification Submitted', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYB Submitted</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}"style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your <strong> KYB documents have been successfully submitted</strong>. Our compliance team has started reviewing your information.</p> <p>You will receive an update as soon as the review is completed.</p> <p>If you have any questions, please contact our support team at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for choosing <strong>{{CompanyName}}</strong>.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong></p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYB', --Type
        'KYB', --AppName
        'KYB',--ScreenName
         NULL, --AdminTemplateContent
        'KYB', --Action
        'Submitted' --State
        );
END;


----

--KYC Init


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYC' and State='Init')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYC', --Code
         'Your KYC Verification Initiated', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYC Initiated</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We have successfully initiated your <strong>KYC verification process</strong>.</p> <p>Our system has received your initial information, and the verification process has begun. You may be required to provide additional documents or information as part of this process.</p> <p>We will notify you once your documents have been reviewed and approved.</p> <p>If you have any questions or need assistance, please contact our support team at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for choosing <strong>{{CompanyName}}</strong>.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong> Team</p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYC', --Type
        'KYC', --AppName
        'KYC',--ScreenName
         NULL, --AdminTemplateContent
        'KYC', --Action
        'Init' --State
        );
END;



--KYB Init


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'KYB' and State='Init')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (
         NEWID(), --Id
         'KYB', --Code
         'Your KYB Verification Initiated', --Subject
        '<!DOCTYPE html><html lang="en"><head><meta charset="UTF-8" /><meta name="viewport" content="width=device-width, initial-scale=1.0" /><title>KYB Initiated</title><style> body { margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif; } table { width:100%; border-spacing:0; } .container { max-width:600px; margin:auto; background:#ffffff; border-radius:8px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden; } .header { padding:20px; text-align:center; background:#ffffff; } .header img { max-width:150px; } .content { padding:25px; font-size:15px; color:#333; line-height:1.6; } .footer { background:#f4f4f4; padding:15px; text-align:center; font-size:12px; color:#777; }</style></head><body><table role="presentation"><tr><td><div class="container"><div class="header"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "></div><div class="content"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We have successfully initiated your <strong>KYB verification process</strong>.</p> <p>Our system has received your initial information, and the verification process has begun. You may be required to provide additional documents or information as part of this process.</p> <p>We will notify you once your documents have been reviewed and approved.</p> <p>If you have any questions or need assistance, please contact our support team at <a href="mailto:{{SupportEmail}}">{{SupportEmail}}</a>.</p> <p>Thank you for choosing <strong>{{CompanyName}}</strong>.</p> <p>Warm regards,<br><strong>{{CompanyName}}</strong> Team</p></div><div class="footer"> © {{CompanyName}} — All Rights Reserved.</div></div></td></tr></table></body></html>',
        1, --Status
        'KYB', --Type
        'KYB', --AppName
        'KYB',--ScreenName
         NULL, --AdminTemplateContent
        'KYB', --Action
        'Init' --State
        );
END;


------------Wallets ---------


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositCrypto' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Deposit Transaction Has Been Pending','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositCrypto','Pending');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositCrypto' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Deposit Transaction Has Been Approved','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositCrypto','Approved');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositCrypto' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Deposit Transaction Has Been Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositCrypto','Rejected');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawCrypto' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Withdrawal Transaction Has Been Successfully Pending','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawCrypto','Pending');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawCrypto' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Withdrawal Transaction Has Been Approved','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawCrypto','Approved');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawCrypto' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Withdrawal Transaction Has Been Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawCrypto','Rejected');
END
GO


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositFiat' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Deposit Has Been Successfully Rejected','<!DOCTYPE html> <html>   <head>     <meta charset="UTF-8" />     <title>Transaction {{Status}}</title>   </head>   <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">     <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">       <tr>         <td align="center">           <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);">             <tr>               <td style="padding:20px; text-align:center; background:#ffffff;">                 <img src={{CompanyLogo}} style="max-width:180px;">               </td>             </tr>             <tr>               <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                 <p>Dear <strong>{{ClientName}}</strong>, </p>                 <p>We wish to inform you that your transaction <strong>{{TransactionId}}</strong> has been <strong>{{State}}</strong>. </p>                 <p>                   <strong>Transaction Details</strong>                 </p>                 <p>Type: <strong>{{Action}}</strong>                   <br>Amount: <strong>{{Amount}}</strong>                   <br>Currency: <strong>{{Coin}}</strong>                   <br>Wallet Address: <strong>{{Address}}</strong>                   <br>Date Initiated: <strong>{{Date}}</strong>                 </p>                 <p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>. </p>                 <p style="margin-top:30px;">Warm rewards, <br>                   <strong>{{CompanyName}}</strong>                 </p>               </td>             </tr>             <tr>               <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td>             </tr>           </table>         </td>       </tr>     </table>   </body> </html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositFiat','Rejected');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositFiat' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Deposit Has Been Successfully Submitted','<!DOCTYPE html> <html>   <head>     <meta charset="UTF-8" />     <title>Transaction {{Status}}</title>   </head>   <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">     <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">       <tr>         <td align="center">           <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);">             <tr>               <td style="padding:20px; text-align:center; background:#ffffff;">                 <img src={{CompanyLogo}} style="max-width:180px;">               </td>             </tr>             <tr>               <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                 <p>Dear <strong>{{ClientName}}</strong>, </p>                 <p>We wish to inform you that your transaction <strong>{{TransactionId}}</strong> has been <strong>{{State}}</strong>. </p>                 <p>                   <strong>Transaction Details</strong>                 </p>                 <p>Type: <strong>{{Action}}</strong>                   <br>Amount: <strong>{{Amount}}</strong>                   <br>Currency: <strong>{{Coin}}</strong>                   <br>Wallet Address: <strong>{{Address}}</strong>                   <br>Date Initiated: <strong>{{Date}}</strong>                 </p>                 <p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>. </p>                 <p style="margin-top:30px;">Warm rewards, <br>                   <strong>{{CompanyName}}</strong>                 </p>               </td>             </tr>             <tr>               <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td>             </tr>           </table>         </td>       </tr>     </table>   </body> </html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositFiat','Submitted');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositFiat' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Deposit Has Been Successfully Pending','<!DOCTYPE html> <html>   <head>     <meta charset="UTF-8" />     <title>Transaction {{Status}}</title>   </head>   <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">     <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">       <tr>         <td align="center">           <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);">             <tr>               <td style="padding:20px; text-align:center; background:#ffffff;">                 <img src={{CompanyLogo}} style="max-width:180px;">               </td>             </tr>             <tr>               <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                 <p>Dear <strong>{{ClientName}}</strong>, </p>                 <p>We wish to inform you that your transaction <strong>{{TransactionId}}</strong> has been <strong>{{State}}</strong>. </p>                 <p>                   <strong>Transaction Details</strong>                 </p>                 <p>Type: <strong>{{Action}}</strong>                   <br>Amount: <strong>{{Amount}}</strong>                   <br>Currency: <strong>{{Coin}}</strong>                   <br>Wallet Address: <strong>{{Address}}</strong>                   <br>Date Initiated: <strong>{{Date}}</strong>                 </p>                 <p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>. </p>                 <p style="margin-top:30px;">Warm rewards, <br>                   <strong>{{CompanyName}}</strong>                 </p>               </td>             </tr>             <tr>               <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td>             </tr>           </table>         </td>       </tr>     </table>   </body> </html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositFiat','Pending');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositFiat' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Deposit Has Been Successfully Approved','<!DOCTYPE html> <html>   <head>     <meta charset="UTF-8" />     <title>Transaction {{Status}}</title>   </head>   <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">     <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">       <tr>         <td align="center">           <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);">             <tr>               <td style="padding:20px; text-align:center; background:#ffffff;">                 <img src={{CompanyLogo}} style="max-width:180px;">               </td>             </tr>             <tr>               <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                 <p>Dear <strong>{{ClientName}}</strong>, </p>                 <p>We wish to inform you that your transaction <strong>{{TransactionId}}</strong> has been <strong>{{State}}</strong>. </p>                 <p>                   <strong>Transaction Details</strong>                 </p>                 <p>Type: <strong>{{Action}}</strong>                   <br>Amount: <strong>{{Amount}}</strong>                   <br>Currency: <strong>{{Coin}}</strong>                   <br>Wallet Address: <strong>{{Address}}</strong>                   <br>Date Initiated: <strong>{{Date}}</strong>                 </p>                 <p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>. </p>                 <p style="margin-top:30px;">Warm rewards, <br>                   <strong>{{CompanyName}}</strong>                 </p>               </td>             </tr>             <tr>               <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td>             </tr>           </table>         </td>       </tr>     </table>   </body> </html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositFiat','Approved');
END
GO



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawFiat' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Withdraw Has Been Successfully Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawFiat','Rejected');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawFiat' and State='Submitted')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Withdraw Has Been Successfully Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawFiat','Submitted');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawFiat' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Withdraw Has Been Successfully Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawFiat','Pending');
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawFiat' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Your Wallet Withdraw Has Been Successfully Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Network: <strong>{{Network}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Transaction Hash: <strong>{{TransactionHash}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawFiat','Approved');
END
GO

----- Payout----

--------Fiat----------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayoutFiat' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payout Fiat','Your Payout Fiat Transaction Has Been Pending',
        '<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px;text-align:center;background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br>Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payout',
        'Payments',
        'Fiat',NULL,'PayoutFiat','Pending'
    );
END;



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayoutFiat' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payout Fiat','Your Payout Fiat Transaction Has Been Approved',
        '<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px;text-align:center;background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br>Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payout',
        'Payments',
        'Fiat',NULL,'PayoutFiat','Approved'
    );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayoutFiat' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payout Fiat','Your Payout Fiat Transaction Has Been Rejected',
        '<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Transaction {{Status}}</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px;text-align:center;background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{Status}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br>Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{SupportMail}}</strong>.</p><p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payout',
        'Payments',
        'Fiat',NULL,'PayoutFiat','Rejected'
    );
END;



-------------Crypto-------------



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayoutCrypto' and State='Pending')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payout Crypto','Your Payout Crypto Transaction Has Been Pending',
         '<!DOCTYPE html><html><head><meta charset="UTF-8"/><title>Transaction {{Status}}</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px;text-align:center;background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;"><p>Dear <strong>{{CustomerName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{State}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br>Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>.</p><p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
         1,
        'Payout',
        'Payments',
        'Crypto',NULL,'PayoutCrypto','Pending'
    );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayoutCrypto' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payout Crypto','Your Payout Crypto Transaction Has Been Approved',
        '<!DOCTYPE html><html><head><meta charset="UTF-8"/><title>Transaction {{Status}}</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px;text-align:center;background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;"><p>Dear <strong>{{CustomerName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{State}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br>Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>.</p><p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payout',
        'Payments',
        'Crypto',NULL,'PayoutCrypto','Approved'
    );
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayoutCrypto' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payout Crypto','Your Payout Crypto Transaction Has Been Rejected',
        '<!DOCTYPE html><html><head><meta charset="UTF-8"/><title>Transaction {{Status}}</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px;text-align:center;background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;"><p>Dear <strong>{{CustomerName}}</strong>,</p><p>We wish to inform you that your transaction <strong>{{TransactionReference}}</strong> has been <strong>{{State}}</strong>.</p><p><strong>Transaction Details</strong></p><p>Type: <strong>{{TransactionType}}</strong><br>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Wallet Address: <strong>{{WalletAddress}}</strong><br>Beneficiary Name: <strong>{{BeneficiaryName}}</strong><br>Account Number/IBAN: <strong>{{AccountNumberIBAN}}</strong><br>Date Initiated: <strong>{{Date}}</strong></p><p>If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>.</p><p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
        1,
        'Payout',
        'Payments',
        'Crypto',NULL,'PayoutCrypto','Rejected'
    );
END;


--------------------------------------------------------- cards ------------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Creation' AND State = 'Submitted')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Card Request Has Been Submitted','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Card Request Submitted</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}</strong>,</p><p>We confirm that your card request has been successfully<strong>&nbsp;submitted&nbsp;</strong>for review and processing. Our team will notify you once it has been approved and activated.</p><p>If this request was not made by you, please contact us immediately at<strong>&nbsp;{{URL}}&nbsp;</strong>so we can secure your account.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Cards',NULL,'Card Creation','Submitted');
END;
GO



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Creation' AND State = 'Approved')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Card Has Been Approved and Activated','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Card Approval Notification</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}&nbsp;</strong>,</p><p>We are pleased to inform you that your<strong>&nbsp;{{CardName}}&nbsp;</strong>has been<strong>&nbsp;approved&nbsp;</strong>and is now active. You can begin using it for online and in-store transactions in accordance with your account settings.</p><p>If you experience any issues or require assistance, please reach out to us at&nbsp;<strong>{{URL}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Cards', NULL,'Card Creation','Approved');
END;
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Creation' AND State = 'Rejected')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Card Request Has Been Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Card Approval Notification</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}&nbsp;</strong>,</p><p>We regret to inform you that your card application has not been Rejeted at this time.<br>Reason: {{Remarks}}</p><p>If you need assistance in completing this transaction or topping up your account, please contact us at&nbsp;<strong>{{URL}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Cards', NULL,'Card Creation','Rejected');
END;
GO


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Freeze' AND State = 'Freezed')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Card Freeze Confirmation','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Card Frozen Notification</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}</strong>,</p><p>This is to confirm that the card linked to your<strong>&nbsp;{{CompanyName}}&nbsp;</strong>account for team member<strong>&nbsp;{{CustomerName}}&nbsp;</strong>ending in<strong>&nbsp;{{CardNumber}}&nbsp;</strong>has been&nbsp;<strong>frozen</strong>&nbsp;as of<strong>&nbsp;{{Date}}&nbsp;UTC</strong>.</p><p>The card will no longer be usable for transactions until it is unfrozen. If this action was not requested by you, please contact us immediately at<strong>&nbsp;{{URL}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Cards',NULL,'Card Freeze','Freezed');
END;
GO


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card UnFreeze' AND State = 'Approved')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Card Unfreeze Confirmation','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Card Unfrozen Notification</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}</strong>,</p><p>This is to confirm that the card linked to your<strong>&nbsp;{{CompanyName}}&nbsp;</strong>account for team member<strong>&nbsp;{{CustomerName}}&nbsp;</strong>ending in<strong>&nbsp;{{CardNumber}}&nbsp;</strong>has been&nbsp;<strong>unfrozen</strong>&nbsp;as of<strong>&nbsp;{{Date}}&nbsp;UTC</strong>.</p><p>The card is now active and can be used for transactions in accordance with your account limits and permissions. If you did not request this action, please contact us immediately at<strong>&nbsp;{{URL}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Cards',NULL,'Card UnFreeze','Approved');
END;
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Top Up' AND State = 'Approved')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Transaction Successfully Processed','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Processed</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}</strong>,</p><p>We are pleased to inform you that your transaction<strong>&nbsp;{{TransactionId}}</strong>&nbsp;has been successfully processed.</p><p><strong>Transaction Details</strong></p><p>Type:&nbsp;<strong>{{Action}}</strong><br>Amount:&nbsp;<strong>{{Amount}}</strong><br>Currency:&nbsp;<strong>{{Wallet}}</strong><br>Date:&nbsp;<strong>{{Date}}&nbsp;UTC</strong><br>Transaction ID:&nbsp;<strong>{{TransactionId}}</strong></p><p>No further action is required on your part. If you have any questions regarding this transaction, please contact us at&nbsp;<strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Card Transaction',NULL,'Card Top Up','Approved');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Top Up' AND State = 'Rejected')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Transaction Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Failed</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear&nbsp;<strong>{{CustomerName}}</strong>,</p><p>We&nbsp;regret&nbsp;to&nbsp;inform&nbsp;you&nbsp;that&nbsp;your&nbsp;transaction&nbsp;could&nbsp;not&nbsp;be&nbsp;processed&nbsp;due&nbsp;to&nbsp;<strong>{{Remarks}}</strong>.</p><p><strong>Transaction&nbsp;Details</strong></p><p>Type:&nbsp;<strong>{{Action}}</strong><br>Amount:&nbsp;<strong>{{Amount}}</strong><br>Currency:&nbsp;<strong>{{Wallet}}</strong><br>Date:&nbsp;<strong>{{Date}}&nbsp;UTC</strong><br>Transaction&nbsp;ID:&nbsp;<strong>{{TransactionId}}</strong></p><p>If&nbsp;you&nbsp;need&nbsp;assistance&nbsp;in&nbsp;completing&nbsp;this&nbsp;transaction&nbsp;or&nbsp;topping&nbsp;up&nbsp;your&nbsp;account,&nbsp;please&nbsp;contact&nbsp;us&nbsp;at&nbsp;<strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">©&nbsp;{{CompanyName}}.&nbsp;All&nbsp;rights&nbsp;reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Card Transaction',NULL,'Card Top Up','Rejected');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Card Top Up' AND State = 'Pending')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Transaction Pending','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Pending</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear&nbsp;<strong>{{CustomerName}}</strong>,</p><p>Your transaction is currenctly pending and awaiting further processing.</p><p><strong>Transaction&nbsp;Details</strong></p><p>Type:&nbsp;<strong>{{Action}}</strong><br>Amount:&nbsp;<strong>{{Amount}}</strong><br>Currency:&nbsp;<strong>{{Wallet}}</strong><br>Date:&nbsp;<strong>{{Date}}&nbsp;UTC</strong><br>Transaction&nbsp;ID:&nbsp;<strong>{{TransactionId}}</strong></p><p>We&nbsp;will&nbsp;notify&nbsp;you&nbsp;once&nbsp;the&nbsp;transaction&nbsp;has&nbsp;been&nbsp;successfully&nbsp;processed.&nbsp;If&nbsp;you&nbsp;need&nbsp;any&nbsp;assistance&nbsp;in&nbsp;the&nbsp;meantime,&nbsp;please&nbsp;reach&nbsp;out&nbsp;to&nbsp;us&nbsp;at&nbsp;<strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px">Warm&nbsp;regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">©&nbsp;{{CompanyName}}.&nbsp;All&nbsp;rights&nbsp;reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Card Transaction',NULL,'Card Top Up','Pending');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Consume' AND State = 'Approved')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Transaction Successfully Processed','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Processed</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear<strong>&nbsp;{{CustomerName}}</strong>,</p><p>We are pleased to inform you that your transaction<strong>&nbsp;{{TransactionId}}</strong>&nbsp;has been successfully processed.</p><p><strong>Transaction Details</strong></p><p>Type:&nbsp;<strong>{{Action}}</strong><br>Amount:&nbsp;<strong>{{Amount}}</strong><br>Currency:&nbsp;<strong>{{Wallet}}</strong><br>Date:&nbsp;<strong>{{Date}}&nbsp;UTC</strong><br>Transaction ID:&nbsp;<strong>{{TransactionId}}</strong></p><p>No further action is required on your part. If you have any questions regarding this transaction, please contact us at&nbsp;<strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Card Transaction',NULL,'Consume','Approved');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Consume' AND State = 'Rejected')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Transaction Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Failed</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear&nbsp;<strong>{{CustomerName}}</strong>,</p><p>We&nbsp;regret&nbsp;to&nbsp;inform&nbsp;you&nbsp;that&nbsp;your&nbsp;transaction&nbsp;could&nbsp;not&nbsp;be&nbsp;processed&nbsp;due&nbsp;to&nbsp;<strong>{{Remarks}}</strong>.</p><p><strong>Transaction&nbsp;Details</strong></p><p>Type:&nbsp;<strong>{{Action}}</strong><br>Amount:&nbsp;<strong>{{Amount}}</strong><br>Currency:&nbsp;<strong>{{Wallet}}</strong><br>Date:&nbsp;<strong>{{Date}}&nbsp;UTC</strong><br>Transaction&nbsp;ID:&nbsp;<strong>{{TransactionId}}</strong></p><p>If&nbsp;you&nbsp;need&nbsp;assistance&nbsp;in&nbsp;completing&nbsp;this&nbsp;transaction&nbsp;or&nbsp;topping&nbsp;up&nbsp;your&nbsp;account,&nbsp;please&nbsp;contact&nbsp;us&nbsp;at&nbsp;<strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">©&nbsp;{{CompanyName}}.&nbsp;All&nbsp;rights&nbsp;reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Card Transaction',NULL,'Consume','Rejected');
END;

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Consume' AND State = 'Pending')
BEGIN
INSERT INTO Common.Template (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName,AdminTemplateContent, Action, State)
VALUES (NEWID(),'Cards','Transaction Pending','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Pending</title></head><body style="margin:0;padding:0;background:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="padding:30px 0;background:#f4f4f4"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:30px 20px 10px;text-align:center"><img src="{{CompanyLogo}}" alt="Logo" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.7"><p>Dear&nbsp;<strong>{{CustomerName}}</strong>,</p><p>Your transaction is currenctly pending and awaiting further processing.</p><p><strong>Transaction&nbsp;Details</strong></p><p>Type:&nbsp;<strong>{{Action}}</strong><br>Amount:&nbsp;<strong>{{Amount}}</strong><br>Currency:&nbsp;<strong>{{Wallet}}</strong><br>Date:&nbsp;<strong>{{Date}}&nbsp;UTC</strong><br>Transaction&nbsp;ID:&nbsp;<strong>{{TransactionId}}</strong></p><p>We&nbsp;will&nbsp;notify&nbsp;you&nbsp;once&nbsp;the&nbsp;transaction&nbsp;has&nbsp;been&nbsp;successfully&nbsp;processed.&nbsp;If&nbsp;you&nbsp;need&nbsp;any&nbsp;assistance&nbsp;in&nbsp;the&nbsp;meantime,&nbsp;please&nbsp;reach&nbsp;out&nbsp;to&nbsp;us&nbsp;at&nbsp;<strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px">Warm&nbsp;regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px;border-radius:0 0 10px 10px">©&nbsp;{{CompanyName}}.&nbsp;All&nbsp;rights&nbsp;reserved.</td></tr></table></td></tr></table></body></html>',1,'Cards','Cards','Card Transaction',NULL,'Consume','Pending');
END;
-----------------------------------------------------------TeamInvites ------------------------------------------------------------------------------


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'TeamInvites' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'TeamInvites','Your Account Has Been Invited','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Account Ready</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px 40px; color:#333; font-size:15px; line-height:1.7; text-align:left;"><p style="margin:0 0 15px 0;">Dear <strong>{{CustomerName}}</strong>,</p><p style="margin:0 0 20px 0;">Your <strong>{{CompanyName}}</strong> account is now ready for use. Please find your access details below:</p><p style="margin:0 0 8px 0;"><strong>Please log in using the Mobile App.</strong></p><p style="margin:0 0 8px 0;">Username/Email: <strong>{{Email}}</strong></p><p style="margin:0 0 20px 0;">Password: <strong>{{Password}}</strong></p><p style="margin:0 0 20px 0;">For your security, we have provided a temporary password. Please change it by using the <strong>‘Forgot Password’</strong> option on the login page.</p><p style="margin:0 0 30px 0;">If you encounter any difficulties or require assistance, feel free to contact us at <strong>{{SupportEmail}}</strong>.</p><p style="margin:0;">Best regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Teams', 'Teams', 'Teams',NULL,'TeamInvites','Approved');
END
GO









---------------------------------- New Templaes only for PayBase ----------------------------
------------- Disable the existing Paybase Wallets Templates with status 2

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'wallets' AND ScreenName = 'Deposit' AND Action = 'DepositCrypto' AND State = 'Pending')
BEGIN
    UPDATE Common.Template SET Status = 2 WHERE Code = 'wallets'  AND ScreenName = 'Deposit'  AND Action = 'DepositCrypto' AND State = 'Pending';
END

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'wallets' AND ScreenName = 'Deposit' AND Action = 'DepositCrypto' AND State = 'Approved')
BEGIN
    UPDATE Common.Template SET Status = 2 WHERE Code = 'wallets'  AND ScreenName = 'Deposit'  AND Action = 'DepositCrypto' AND State = 'Approved';
END

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'wallets' AND ScreenName = 'Deposit' AND Action = 'DepositCrypto' AND State = 'Rejected')
BEGIN
    UPDATE Common.Template SET Status = 2 WHERE Code = 'wallets'  AND ScreenName = 'Deposit'  AND Action = 'DepositCrypto' AND State = 'Rejected';
END

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'wallets' AND ScreenName = 'Withdraw' and Action = 'WithdrawCrypto' AND State = 'Pending')
BEGIN
    UPDATE Common.Template SET Status = 2 WHERE Code = 'wallets'  AND ScreenName = 'Withdraw' and Action = 'WithdrawCrypto' AND State = 'Pending';
END

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'wallets' AND ScreenName = 'Withdraw' and Action = 'WithdrawCrypto' AND State = 'Approved')
BEGIN
    UPDATE Common.Template SET Status = 2 WHERE Code = 'wallets'  AND ScreenName = 'Withdraw' and Action = 'WithdrawCrypto' AND State = 'Approved';
END

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'wallets' AND ScreenName = 'Withdraw' and Action = 'WithdrawCrypto' AND State = 'Rejected')
BEGIN
    UPDATE Common.Template SET Status = 2 WHERE Code = 'wallets'  AND ScreenName = 'Withdraw' and Action = 'WithdrawCrypto' AND State = 'Rejected';
END


----------------------------- Add Paybase Wallets Templates ----------------------------
----------- Deposit Crypto ------------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositCrypto' and State='Pending' and Status = 1)
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Deposit In Progress','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Crypto Deposit Notification</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"><p>Dear {{CustomerName}},</p><p>A new crypto deposit is being processed in your Paybase Account.</p><p>Here are the details of your transaction:</p><ul style="padding-left:20px;margin-top:10px;line-height:1.7"><li>Type: {{Feature}}</li><li>Amount: {{Amount}} {{TxWallet}}</li><li>Network: {{Network}}</li><li>Status: {{State}}</li><li>Transaction ID: {{TransactionId}}</li><li>Date Initiated: {{Date}} (UTC)</li></ul><p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',	1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositCrypto','Pending')
END
GO


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositCrypto' and State='Approved' and Status = 1)
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Deposit Completed','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Crypto Transaction Update</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"><p>Dear {{CustomerName}},</p><p>Your crypto {{Feature}} transaction {{TransactionId}} for {{Amount}} {{TxWallet}}, is now {{State}} and the funds are now available in your Paybase Account.</p><p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositCrypto','Approved')
END
GO


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'DepositCrypto' and State='Rejected' and Status = 1)
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Deposit was Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Crypto Transaction Update</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"><p>Dear {{CustomerName}},</p><p>Unfortunately, due to our policies we were unable to complete your crypto {{Feature}} transaction {{TransactionId}} for {{Amount}} {{TxWallet}}, initiated on {{Date}} (UTC).</p><p>If you do not recognize this activity or believe this was an error, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1, 'Wallets', 'Wallets', 'Deposit',NULL,'DepositCrypto','Rejected')
END
GO

-----------Withdraw Crypto ----------


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawCrypto' and State='Pending' and Status = 1)
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','New Crypto Withdrawal Initiated','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Crypto Deposit Notification</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"><p>Dear {{CustomerName}},</p><p>A new crypto withdrawal has been initiated from your Paybase Account.</p><p>Here are the details of your transaction:</p><ul style="padding-left:20px;margin-top:10px;line-height:1.7"><li>Type: {{Feature}}</li><li>Amount: {{Amount}} {{TxWallet}}</li><li>Network: {{Network}}</li><li>Status: {{State}}</li><li>Transaction ID: {{TransactionId}}</li><li>Date Initiated: {{Date}} (UTC)</li></ul><p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawCrypto','Pending')
END


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawCrypto' and State='Approved' and Status = 1)
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Withdrawal Approved','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Crypto Transaction Update</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"><p>Dear {{CustomerName}},</p><p>Your crypto {{Feature}} transaction {{TransactionId}} for {{Amount}} {{TxWallet}}, initiated on {{Date}} (UTC), is now {{State}}. You can trace it on the blockchain using the following hash: {{TransactionHash}}.</p><p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{Company Name}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawCrypto','Approved')
END
GO

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'WithdrawCrypto' and State='Rejected' and Status = 1)
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Wallets','Crypto Withdrawal was Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Crypto Transaction Update</title></head><body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"><p>Dear {{CustomerName}},</p><p>Unfortunately, due to our policies we were unable to complete your crypto {{TransactionType}} transaction {{TransactionId}} for {{Amount}} {{TxWallet}}, initiated on {{Date}} (UTC).</p><p>If you do not recognize this activity or believe this was an error, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr><td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{Company Name}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1, 'Wallets', 'Wallets', 'Withdraw',NULL,'WithdrawCrypto','Rejected')

END
GO

------------------------------------------------------------Rapidz and Fast-xe Templates -------------------------------------------------------------

-- Buy Pending
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' AND State = 'Pending')
BEGIN
    INSERT INTO Common.Template  (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Buy', 'Buy Transaction Is Pending', '<!DOCTYPE html>  <html>    <head>      <meta charset="UTF-8" />      <title>Transaction {{Status}}</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                  <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>                      </tr> <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                              <p>Dear <strong>{{ClientName}}</strong>,</p>                              <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>                              <p><strong>Transaction Details</strong></p>                              <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>                              <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>                              <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>                          </td>                      </tr> <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>                      </tr>                  </table>              </td>          </tr>      </table>  </body>    </html>', 
	2, 'Buy', 'Exchange', 'Buy', NULL, 'Buy crypto', 'Pending')
END

-- Buy Approved
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' AND State = 'Approved')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Buy', 'Buy Transaction Approved', '<!DOCTYPE html>  <html>  <head>      <meta charset="UTF-8" />      <title>Transaction Status Update</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                    <table width="600" cellpadding="0" cellspacing="0"                         style="background:#ffffff; border-radius:10px; overflow:hidden;                                box-shadow:0 2px 8px rgba(0,0,0,0.1);">                        <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;">                              <img src="{{CompanyLogo}}" alt="Company Logo" style="max-width:180px;">                          </td>                      </tr>                        <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px;                                      line-height:1.6; text-align:left;">                                <p>Dear <strong>{{ClientName}}</strong>,</p>                                  <p>                                  Your <strong>{{Type}}</strong> transaction                                   <strong>{{TransactionReference}}</strong> for                                   <strong>{{Amount}} {{Currency}}</strong>, initiated on                                   <strong>{{Date}} UTC</strong>, is now                                   <strong>{{Status}}</strong>.                              </p>                                                            <p>                                  If you have any questions regarding this transaction status,                                   please contact us at <strong>{{URL}}</strong>.                              </p>                                <p style="margin-top:30px;">                                  Warm regards,<br>                                  <strong>{{CompanyName}}</strong>                              </p>                            </td>                      </tr>                        <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                     color:#777; font-size:12px;">                              © {{CompanyName}}. All rights reserved.                          </td>                      </tr>                    </table>                </td>          </tr>      </table>  </body>  </html>',
	1, 'Buy', 'Exchange', 'Buy', NULL, 'Buy crypto', 'Approved')
END

-- Buy Failed
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' AND State = 'Failed')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Buy', 'Buy Transaction Failed', '<!DOCTYPE html>  <html>  <head>      <meta charset="UTF-8" />      <title>Transaction Status Update</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                    <table width="600" cellpadding="0" cellspacing="0"                         style="background:#ffffff; border-radius:10px; overflow:hidden;                                box-shadow:0 2px 8px rgba(0,0,0,0.1);">                        <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;">                              <img src="{{CompanyLogo}}" alt="Company Logo" style="max-width:180px;">                          </td>                      </tr>                        <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px;                                      line-height:1.6; text-align:left;">                                <p>Dear <strong>{{ClientName}}</strong>,</p>                                  <p>                                  Your <strong>{{Type}}</strong> transaction                                   <strong>{{TransactionReference}}</strong> for                                   <strong>{{Amount}} {{Currency}}</strong>, initiated on                                   <strong>{{Date}} UTC</strong>, is now                                   <strong>{{Status}}</strong>.                              </p>                                                            <p>                                  If you have any questions regarding this transaction status,                                   please contact us at <strong>{{URL}}</strong>.                              </p>                                <p style="margin-top:30px;">                                  Warm regards,<br>                                  <strong>{{CompanyName}}</strong>                              </p>                            </td>                      </tr>                        <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                     color:#777; font-size:12px;">                              © {{CompanyName}}. All rights reserved.                          </td>                      </tr>                    </table>                </td>          </tr>      </table>  </body>  </html>', 
	1, 'Buy', 'Exchange', 'Buy', NULL, 'Buy crypto', 'Failed')
END



-- Sell Pending
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' AND State = 'Pending')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Sell', 'Sell Transaction Is Pending', '<!DOCTYPE html>  <html>    <head>      <meta charset="UTF-8" />      <title>Transaction {{Status}}</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                  <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>                      </tr> <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                              <p>Dear <strong>{{CustomerName}}</strong>,</p>                              <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>                              <p><strong>Transaction Details</strong></p>                              <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>                              <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>                              <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>                          </td>                      </tr> <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>                      </tr>                  </table>              </td>          </tr>      </table>  </body>    </html>', 2, 'Sell', 'Exchange', 'Sell', NULL, 'Sell crypto', 'Pending')
END

-- Sell Failed
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' AND State = 'Failed')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Sell', 'Sell Transaction Failed', '<!DOCTYPE html>  <html>  <head>      <meta charset="UTF-8" />      <title>Transaction Status Update</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                    <table width="600" cellpadding="0" cellspacing="0"                         style="background:#ffffff; border-radius:10px; overflow:hidden;                                box-shadow:0 2px 8px rgba(0,0,0,0.1);">                        <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;">                              <img src="{{CompanyLogo}}" alt="Company Logo" style="max-width:180px;">                          </td>                      </tr>                        <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px;                                      line-height:1.6; text-align:left;">                                <p>Dear <strong>{{ClientName}}</strong>,</p>                                  <p>                                  Your <strong>{{Type}}</strong> transaction                                   <strong>{{TransactionReference}}</strong> for                                   <strong>{{Amount}} {{Currency}}</strong>, initiated on                                   <strong>{{Date}} UTC</strong>, is now                                   <strong>{{Status}}</strong>.                              </p>                                                            <p>                                  If you have any questions regarding this transaction status,                                   please contact us at <strong>{{URL}}</strong>.                              </p>                                <p style="margin-top:30px;">                                  Warm regards,<br>                                  <strong>{{CompanyName}}</strong>                              </p>                            </td>                      </tr>                        <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                     color:#777; font-size:12px;">                              © {{CompanyName}}. All rights reserved.                          </td>                      </tr>                    </table>                </td>          </tr>      </table>  </body>  </html>', 1, 'Sell', 'Exchange', 'Sell', NULL, 'Sell crypto', 'Failed')
END

-- Sell Approved
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' AND State = 'Approved')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Sell', 'Sell Transaction Approved', '<!DOCTYPE html>  <html>  <head>      <meta charset="UTF-8" />      <title>Transaction Status Update</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                    <table width="600" cellpadding="0" cellspacing="0"                         style="background:#ffffff; border-radius:10px; overflow:hidden;                                box-shadow:0 2px 8px rgba(0,0,0,0.1);">                        <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;">                              <img src="{{CompanyLogo}}" alt="Company Logo" style="max-width:180px;">                          </td>                      </tr>                        <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px;                                      line-height:1.6; text-align:left;">                                <p>Dear <strong>{{ClientName}}</strong>,</p>                                  <p>                                  Your <strong>{{Type}}</strong> transaction                                   <strong>{{TransactionReference}}</strong> for                                   <strong>{{Amount}} {{Currency}}</strong>, initiated on                                   <strong>{{Date}} UTC</strong>, is now                                   <strong>{{Status}}</strong>.                              </p>                                                            <p>                                  If you have any questions regarding this transaction status,                                   please contact us at <strong>{{URL}}</strong>.                              </p>                                <p style="margin-top:30px;">                                  Warm regards,<br>                                  <strong>{{CompanyName}}</strong>                              </p>                            </td>                      </tr>                        <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                     color:#777; font-size:12px;">                              © {{CompanyName}}. All rights reserved.                          </td>                      </tr>                    </table>                </td>          </tr>      </table>  </body>  </html>', 1, 'Sell', 'Exchange', 'Sell', NULL, 'Sell crypto', 'Approved')
END

---------------------------------------------------------------------  Only Paybase Dbscripts  ----------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' AND State = 'Pending')
BEGIN
    INSERT INTO Common.Template  (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Buy', 'Buy Transaction Is Pending', '<!DOCTYPE html>  <html>    <head>      <meta charset="UTF-8" />      <title>Transaction {{Status}}</title>  </head>    <body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;">      <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;">          <tr>              <td align="center">                  <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden;                                 box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo -->                      <tr>                          <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td>                      </tr> <!-- Body -->                      <tr>                          <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;">                              <p>Dear <strong>{{CustomerName}}</strong>,</p>                              <p> We wish to inform you that your transaction <strong>{{TxId}}</strong>  has been <strong>{{State}}</strong>. </p>                              <p><strong>Transaction Details</strong></p>                              <p> Type: <strong>{{Type}}</strong><br> Amount: <strong>{{Amount}}</strong><br> Currency: <strong>{{Wallet}}</strong><br> Date Initiated: <strong>{{Date}}</strong> </p>                              <p> If you have any questions regarding this transaction status, please contact us at <strong>{{URL}}</strong>. </p>                              <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p>                          </td>                      </tr> <!-- Footer -->                      <tr>                          <td style="background:#f0f0f0; padding:15px; text-align:center;                                      color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td>                      </tr>                  </table>              </td>          </tr>      </table>  </body>    </html>', 
	2, 'Buy', 'Exchange', 'Buy', NULL, 'Buy crypto', 'Pending')
END


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' AND State = 'Approved')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Buy', 'Buy Transaction Completed', '<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Status Update</title></head> <body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr> <td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr> <td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;   text-align:left"><p>Dear {{ClientName}},</p><p>Your {{Type}} transaction {{TransactionReference}} for {{Amount}} {{Currency}}, initiated on {{Date}} (UTC), is now {{Status}}.</p> <p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr> <td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',
	1, 'Buy', 'Exchange', 'Buy', NULL, 'Buy crypto', 'Approved')
END

IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Buy' AND State = 'Failed')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Buy', 'Buy Transaction Failed', '<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Status Update</title></head><body style="margin:0;padding:0;   background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;   text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left"> <p>Dear {{ClientName}},</p><p>Your {{Type}} transaction {{TransactionReference}} for {{Amount}} {{Currency}}, initiated on {{Date}} (UTC), was {{Status}}.</p> <p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr> <td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',1, 'Buy', 'Exchange', 'Buy', NULL, 'Buy crypto', 'Failed')
END


-- Sell Pending (Completed but status 2 = Pending)
IF NOT EXISTS (SELECT * FROM Common.Template WHERE Code = 'Sell' AND State = 'Pending')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Sell', 'Sell Transaction Is Pending', '<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Status Update</title></head> <body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr> <td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr> <td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6; text-align:left"><p>Dear {{ClientName}},</p><p>Your {{Type}} transaction {{TransactionReference}} for {{Amount}} {{Currency}}, initiated on {{Date}}, is now {{Status}}.</p> <p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{Company Name}} Team</strong></p></td></tr><tr> <td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 2, 'Sell', 'Exchange', 'Sell', NULL, 'Sell crypto', 'Pending')
END

-- Sell Approved
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' AND State = 'Approved')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Sell', 'Sell Transaction Completed', '<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Status Update</title></head>
<body style="margin:0;padding:0;background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr>
<td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr>
<td style="padding:20px;text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;
text-align:left"><p>Dear {{ClientName}},</p><p>Your {{Type}} transaction {{TransactionReference}} for {{Amount}} {{Currency}}, initiated on {{Date}} (UTC), is now {{Status}}.</p>
<p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr>
<td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',

 1, 'Sell', 'Exchange', 'Sell', NULL, 'Sell crypto', 'Approved')
END

-- Sell Failed
IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Sell' AND State = 'Failed')
BEGIN
    INSERT INTO Common.Template
    (Id, Code, Subject, TemplateContent, Status, Type, AppName, ScreenName, AdminTemplateContent, Action, State)
    VALUES
    (NEWID(), 'Sell', 'Sell Transaction Failed', '<!DOCTYPE html><html><head><meta charset="UTF-8"><title>Transaction Status Update</title></head><body style="margin:0;padding:0;
background-color:#f4f4f4;font-family:Arial,sans-serif"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4;padding:40px 0"><tr><td align="center">
<table width="600" cellpadding="0" cellspacing="0" style="background:#fff;border-radius:10px;overflow:hidden;box-shadow:0 2px 8px rgba(0,0,0,.1)"><tr><td style="padding:20px;
text-align:center;background:#fff"><img src="{{CompanyLogo}}" style="max-width:180px"></td></tr><tr><td style="padding:30px;color:#333;font-size:15px;line-height:1.6;text-align:left">
<p>Dear {{ClientName}},</p><p>Your {{Type}} transaction {{TransactionReference}} for {{Amount}} {{Currency}}, initiated on {{Date}} (UTC), was {{Status}}.</p>
<p>If you do not recognize this activity, please contact us immediately.</p><p style="margin-top:30px">Warm regards,<br><strong>{{CompanyName}} Team</strong></p></td></tr><tr>
<td style="background:#f0f0f0;padding:15px;text-align:center;color:#777;font-size:12px">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>',

 1, 'Sell', 'Exchange', 'Sell', NULL, 'Sell crypto', 'Failed')
END



---------Cases Other Projects----------



IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Create' 
      AND State = 'Submitted'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Created', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Created Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We would like to inform you that your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been successfully created as part of our compliance review process.</p> <p>Our team will now assess the submitted details and update you once the review is completed.</p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportEmail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Submitted', 
        NULL 
    )
END


IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Approved' 
      AND State = 'Approved'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Approved', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Approved Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We are pleased to inform you that your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been successfully reviewed and approved by our compliance team. </p> <p> Your account has been updated accordingly, and no further action is required from your side. </p> <p> If you need any assistance, please reach out to <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Approved', 
        NULL 
    )
END


IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Rejected' 
      AND State = 'Rejected'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Rejected', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Rejected Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been reviewed; however, we were unable to approve the submitted information. </p> <p> For clarification or further guidance, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Rejected', 
        NULL 
    )
END


IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Reopened' 
      AND State = 'Reopened'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Reopened', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Reopened Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been reopened for additional review. </p> <p> <strong>Reason:</strong> {{Reason}} </p> <p> Our team is reassessing the case to ensure all required details are accurately verified. We will notify you once the review is completed. </p> <p> If you have any questions or require assistance, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Reopened', 
        NULL 
    )
END



---------Cases Other Projects----------


---------Cases Paybase Projects----------



IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Create' 
      AND State = 'Submitted'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Created', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Created Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We would like to inform you that your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been successfully created as part of our compliance review process.</p> <p>Our team will now assess the submitted details and update you once the review is completed.</p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportEmail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Submitted', 
        NULL 
    )
END


IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Approved' 
      AND State = 'Approved'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Approved', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Approved Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We are pleased to inform you that your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been successfully reviewed and approved by our compliance team. </p> <p> Your account has been updated accordingly, and no further action is required from your side. </p> <p> If you need any assistance, please reach out to <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Approved', 
        NULL 
    )
END


IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Rejected' 
      AND State = 'Rejected'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Rejected', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Rejected Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been reviewed; however, we were unable to approve the submitted information. </p> <p> For clarification or further guidance, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Rejected', 
        NULL 
    )
END


IF NOT EXISTS (
    SELECT 1 
    FROM Common.Template 
    WHERE Action = 'Case Reopened' 
      AND State = 'Reopened'
)
BEGIN
    INSERT INTO Common.Template
    (
        Id,
        Code,
        Subject,
        TemplateContent,
        Status,
        Type,
        AppName,
        ScreenName,
        AdminTemplateContent,
        Action,
        State,
        AccountType
    )
    VALUES
    (
        NEWID(),
        'Cases', 
        'Case Has Been Reopened', 
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Case Reopened Notification</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Your case <strong>{{CaseTitle}}</strong> (ID: <strong>{{CaseID}}</strong>) has been reopened for additional review. </p> <p> <strong>Reason:</strong> {{Reason}} </p> <p> Our team is reassessing the case to ensure all required details are accurately verified. We will notify you once the review is completed. </p> <p> If you have any questions or require assistance, please contact us at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}} Team</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1, 
        'Cases', 
        'Cases', 
        'Cases', 
        NULL, 
        'Cases', 
        'Reopened', 
        NULL 
    )
END



---------Cases Paybase Projects----------

-----------------------------------------------Payinfiat Templates-------------------------------------------------------------



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayInFiat' and State='Approved')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'PayInFiat','Fiat Deposit Transaction Has Been Approved','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Fiat Payment Completed</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>Your Fiat payment has been <strong>completed successfully</strong>.</p><p><strong>Payment Details:</strong></p><p>Amount: <strong>{{Amount}}</strong><br>Currency: <strong>{{Currency}}</strong><br>Payment Link: <a href={{PaymentLink}} style="color:#0066cc; text-decoration:none;">{{PaymentLink}}</a><br>Transaction ID: <strong>{{TransactionId}}</strong></p><p>If you have any questions, please contact our support team at <strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'PayIn', 'Payments', 'Fiat',NULL,'PayInFiat','Approved');
END
GO



IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'PayInFiat' and State='Rejected')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'PayInFiat','Fiat Deposit Transaction Has Been Rejected','<!DOCTYPE html><html><head><meta charset="UTF-8" /><title>Crypto Payment Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"><table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"><tr><td align="center"><table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"><tr><td style="padding:20px; text-align:center; background:#ffffff;"><img src={{CompanyLogo}} style="max-width:180px;"></td></tr><tr><td style="padding:30px; color:#333; font-size:15px; line-height:1.6; text-align:left;"><p>Dear <strong>{{ClientName}}</strong>,</p><p>We regret to inform you that your crypto payment link has been <strong>rejected</strong> and cannot be processed.</p><p style="margin-top:20px;"><strong>Reason:</strong><br>{{RejectionReason}}</p><p style="margin-top:20px;">If you have any questions, please contact our support team at <strong>{{SupportEmail}}</strong>.</p><p style="margin-top:30px;">Warm regards,<br><strong>{{CompanyName}}</strong></p></td></tr><tr><td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;">© {{CompanyName}}. All rights reserved.</td></tr></table></td></tr></table></body></html>', 1, 'PayIn', 'Payments', 'Fiat',NULL,'PayInFiat','Rejected');
END
GO