
----Rapidz only Live Changes Script

---Transaction permissions order

IF EXISTS (SELECT 1 FROM Security.RolePermission where FeatureName='Transactions' and ScreenName='Transactions' and Permissionkey='Admin_Transactions')
BEGIN
update Security.RolePermission set Permissions='{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"State Change","isEnabled":true,"icon":"statechange"},{"name":"Deposit Fiat Add","isEnabled":true,"icon":"add-icon"},{"name":"Deposit Fiat Edit","isEnabled":true,"icon":"add-icon"},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"Refresh","isEnabled":true,"icon":""},{"name":"Save Layout","isEnabled":true,"icon":""},{"name":"Reset Layout","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"Clear Filters","isEnabled":true,"icon":""},{"name":"Fund Reversal","isEnabled":true,"icon":"fundreversal"}],"tabs":[]}' where FeatureName='Transactions' and ScreenName='Transactions' and Permissionkey='Admin_Transactions'
END


---Payee Fiat Template Update Json Remove Unused Fileds based on EUR, IDR currency

IF EXISTS (SELECT 1 FROM Common.Template where code='payee Fiat' and type ='EUR' and State='Submitted')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Submitted</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br></p> <p>If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>' where code='payee Fiat' and type ='EUR' and State='Submitted'
END


IF EXISTS (SELECT 1 FROM Common.Template where code='payee Fiat' and type ='EUR' and State='Approved')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book. </p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>' where code='payee Fiat' and type ='EUR' and State='Approved'
END


IF EXISTS (SELECT 1 FROM Common.Template where code='payee Fiat' and type ='EUR' and State='Rejected')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p>Rejection Reason : <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> IBAN: <strong>{{IBAN}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> BIC: <strong>{{BIC}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> Branch Code: <strong>{{BranchCode}}</strong><br> Address: <strong>{{BankAddress}}</strong><br></p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;">Best regards,<br><strong>{{CompanyName}}</strong></p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>' where code='payee Fiat' and type ='EUR' and State='Rejected'
END


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Submitted' and Type='IDR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Submitted for Review',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We acknowledge the receipt of your address book request. The details have been securely recorded, and our team will proceed with the necessary verification checks. You will receive an update once the review is completed.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{WalletAddress}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> </p> <p> If you require any assistance, please feel free to reach out to us at <strong>{{SupportMail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'IDR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Submitted');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Approved' and Type='IDR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Approved',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Approved</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Body Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We are pleased to inform you that your address book request has been successfully reviewed and approved. You can now proceed with transactions to this registered address book.</p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{WalletAddress}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> </p> <p>If you have any questions or need assistance, please contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'IDR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Approved');
END;


IF NOT EXISTS (SELECT 1 FROM Common.Template WHERE Action = 'Payee Fiat' and State='Rejected' and Type='IDR')
BEGIN
    INSERT INTO Common.Template (Id,Code,Subject,TemplateContent,Status,Type,AppName,ScreenName,AdminTemplateContent,Action,State)
    VALUES (NEWID(),'Payee Fiat','Address Book Request Has Been Rejected',
        '<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Address Book Rejected</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="max-width:180px;"> </td> </tr> <!-- Content --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p>We regret to inform you that your address book request could not be approved after review. Please find the reason for rejection below, and you may resubmit the request after making the necessary corrections.</p> <p><strong>Rejection Reason:</strong> <strong>{{RejectionReason}}</strong></p> <p><strong>Beneficiary Details</strong></p> <p> Favorite Name: <strong>{{FavoriteName}}</strong><br> Account: <strong>{{Account}}</strong><br> Transfer: <strong>{{Transfer}}</strong><br> {{#if IsPersonal}} First Name: <strong>{{FirstName}}</strong><br> Last Name: <strong>{{LastName}}</strong><br> {{/if}} {{#if IsBusiness}} Business Name: <strong>{{BusinessName}}</strong><br> {{/if}} Phone Number: <strong>{{PhoneNumber}}</strong><br> Email: <strong>{{PayeeEmail}}</strong><br> Country: <strong>{{Country}}</strong><br> State: <strong>{{CountryState}}</strong><br> City: <strong>{{City}}</strong><br> Street: <strong>{{Street}}</strong><br> Postal Code: <strong>{{PostalCode}}</strong> </p> <p><strong>Bank Details</strong></p> <p> Currency: <strong>{{Currency}}</strong><br> Account Number: <strong>{{WalletAddress}}</strong><br> Bank Account Type: <strong>{{BankAccountType}}</strong><br> Bank Country: <strong>{{BankCountry}}</strong><br> Bank Name: <strong>{{BankName}}</strong><br> </p> <p>For further clarification or support, feel free to contact us at <strong>{{SupportMail}}</strong>.</p> <p style="margin-top:30px;"> Best regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>',
        1,
        'IDR',
        'Payee',
        'Payee Fiat',NULL,'Payee Fiat','Rejected');
END;


---Payee Fiat Update Json Remove Unused Fileds based on EUR, IDR currency

IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'IDR')
BEGIN
UPDATE Common.Countries
    SET PaymentInfo = '[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"accountNumber","label":"Account Number","isMandatory":"true","validation":"^(?:GB\\d{2}[A-Z]{4}\\d{14}|\\d{10,17})$","fieldType":"string","maxLength":"22"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"}]}]'
    WHERE MestaCurrencySupport = 'IDR';
END


IF EXISTS (SELECT 1 FROM Common.Countries WHERE MestaCurrencySupport = 'EUR')
BEGIN
UPDATE Common.Countries
    SET PaymentInfo = '[{"name":"Bank Account","code":"Bank Account","logo":null,"recorder":5,"fields":[{"field":"iban","label":"IBAN","isMandatory":"true","validation":"^[A-Z]{2}\\d{2}[A-Z0-9]{10,46}$","fieldType":"string","maxLength":"50"},{"field":"bankAccountType","label":"Bank Account Type","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"swiftBIC","label":"BIC","isMandatory":"true","validation":"^[A-Za-z]{4}[A-Za-z]{2}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$","fieldType":"string","maxLength":"11"},{"field":"bankCountry","label":"Bank Country","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankName","label":"Bank Name","isMandatory":"true","validation":"","fieldType":"lookup"},{"field":"bankAddress","label":"Address","isMandatory":"true","validation": "^(?:[A-Z]{2}\\\\s)?[A-Za-z0-9][A-Za-z0-9\\\\s,./\\\\-#()\u0027]{1,99}(?:\\\\s*,?\\\\s*Sort Code:\\\\s*\\\\d{6})?$","fieldType":"string","maxLength":"100"}]}]'
    WHERE MestaCurrencySupport = 'EUR';
END

-----Receipent Details Update remove Email,Phone Number,Relation

IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name='PayeeRecipient' AND ScreenName = 'PayeeFiat')
BEGIN
update Common.JsonList set JsonData = '{"recipient":[{"field":"firstName","label":"First Name","isMandatory":true,"fieldType":"string","validationType":"firstName","maxLength":"50","colSpan":"half","isEnable":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left relative mb-0","wrapperClassName":""},{"field":"lastName","label":"Last Name","isMandatory":true,"fieldType":"string","validationType":"lastName","maxLength":"50","colSpan":"half","isEnable":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left mb-0","wrapperClassName":""},{"field":"businessName","label":"Business Name","isMandatory":true,"fieldType":"string","validationType":"businessName","maxLength":"50","colSpan":"half","isEnable":true,"colDivide":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"business"}],"className":"text-left mb-4","wrapperClassName":""},{"field":"email","label":"Email","isMandatory":false,"fieldType":"string","validationType":"email","maxLength":"50","colSpan":"half","isEnable":false,"conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"text-left mb-0","wrapperClassName":""},{"field":"phone","label":"Phone number","isMandatory":false,"fieldType":"phone","colSpan":"half","isEnable":false,"conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"flex country-form-item relative select-hover","wrapperClassName":""},{"field":"relation","label":"Relation","isMandatory":true,"fieldType":"lookup","lookupSource":"relation","colSpan":"half","isEnable":false,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"addressTypeDetails","equals":"3rd Party"}],"className":"mb-0 custom-select-float","wrapperClassName":""}],"address":[{"field":"country","label":"Country","isMandatory":true,"fieldType":"lookup","lookupKey":"countries","isEnable":true,"fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleCountrySelect","colSpan":"half","className":"mb-0 custom-select-float","wrapperClassName":""},{"field":"state","label":"State","isMandatory":true,"fieldType":"lookup","lookupKey":"states","isEnable":true,"fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleStateSelect","colSpan":"half","className":"mb-0 custom-select-float !w-full","wrapperClassName":""},{"field":"city","label":"City","isMandatory":true,"fieldType":"string","validationType":"city","isEnable":true,"maxLength":"50","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"line1","label":"Street","isMandatory":"false","fieldType":"string","validationType":"street","isEnable":true,"maxLength":"400","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"postalCode","label":"Postal Code","isMandatory":true,"fieldType":"string","isEnable":true,"validationType":"postalCode","maxLength":"9","colSpan":"half","className":"text-left mb-0","wrapperClassName":""}],"account":[{"field":"accountTypeDetails","label":"Account","isMandatory":true,"fieldType":"radio","isEnable":true,"options":[{"label":"Personal","value":"personal","isEnable":true},{"label":"Business","value":"business","isEnable":true}],"className":"text-left !p-0","wrapperClassName":"mr-10"},{"field":"addressType","label":"Transfer","isMandatory":true,"fieldType":"radio","isEnable":true,"optionsSource":"walletAddressTypes","options":[{"label":"self","value":"FirstParty-WalletSource","isEnable":true},{"label":"3rd Party","value":"WalletSources","isEnable":true}],"className":"text-left !p-0","wrapperClassName":""}]}' where Name='PayeeRecipient' and ScreenName = 'PayeeFiat'
END


IF EXISTS (SELECT 1 FROM Common.JsonList WHERE Name='PayeeRecipient' AND ScreenName = 'PayeeCrypto')
BEGIN
update Common.JsonList set JsonData = '{"recipient":[{"field":"firstName","label":"First Name","isMandatory":true,"fieldType":"string","validationType":"firstName","maxLength":"50","colSpan":"half","isEnable":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left relative mb-0","wrapperClassName":""},{"field":"lastName","label":"Last Name","isMandatory":true,"fieldType":"string","validationType":"lastName","maxLength":"50","colSpan":"half","isEnable":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left mb-0","wrapperClassName":""},{"field":"businessName","label":"Business Name","isMandatory":true,"fieldType":"string","validationType":"businessName","maxLength":"50","colSpan":"half","isEnable":true,"colDivide":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"business"}],"className":"text-left mb-4","wrapperClassName":""},{"field":"email","label":"Email","isMandatory":false,"fieldType":"string","validationType":"email","maxLength":"50","colSpan":"half","isEnable":false,"conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"text-left mb-0","wrapperClassName":""},{"field":"phone","label":"Phone number","isMandatory":false,"fieldType":"phone","colSpan":"half","isEnable":false,"conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"flex country-form-item relative select-hover","wrapperClassName":""},{"field":"relation","label":"Relation","isMandatory":true,"fieldType":"lookup","lookupSource":"relation","colSpan":"half","isEnable":false,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"addressTypeDetails","equals":"3rd Party"}],"className":"mb-0 custom-select-float","wrapperClassName":""}],"address":[{"field":"country","label":"Country","isMandatory":true,"fieldType":"lookup","lookupKey":"countries","isEnable":true,"fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleCountrySelect","colSpan":"half","className":"mb-0 custom-select-float","wrapperClassName":""},{"field":"state","label":"State","isMandatory":true,"fieldType":"lookup","lookupKey":"states","isEnable":true,"fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleStateSelect","colSpan":"half","className":"mb-0 custom-select-float !w-full","wrapperClassName":""},{"field":"city","label":"City","isMandatory":true,"fieldType":"string","validationType":"city","isEnable":true,"maxLength":"50","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"line1","label":"Street","isMandatory":"false","fieldType":"string","validationType":"street","isEnable":true,"maxLength":"400","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"postalCode","label":"Postal Code","isMandatory":true,"fieldType":"string","isEnable":true,"validationType":"postalCode","maxLength":"9","colSpan":"half","className":"text-left mb-0","wrapperClassName":""}],"account":[{"field":"accountTypeDetails","label":"Account","isMandatory":true,"fieldType":"radio","isEnable":true,"options":[{"label":"Personal","value":"personal","isEnable":true},{"label":"Business","value":"business","isEnable":true}],"className":"text-left !p-0","wrapperClassName":"mr-10"},{"field":"addressType","label":"Transfer","isMandatory":true,"fieldType":"radio","isEnable":true,"optionsSource":"walletAddressTypes","options":[{"label":"self","value":"FirstParty-WalletSource","isEnable":true},{"label":"3rd Party","value":"WalletSources","isEnable":true}],"className":"text-left !p-0","wrapperClassName":""}]}' where Name='PayeeRecipient' and ScreenName = 'PayeeCrypto'
END

 

--- Onboarding Template Changes

IF EXISTS (SELECT 1 FROM Common.Template where Code='KYC' and State='Pending')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html><html lang="en"><head> <meta charset="UTF-8" /> <meta name="viewport" content="width=device-width, initial-scale=1.0" /> <title>KYC Pending</title></head><body style="margin:0; padding:0; background:#f4f4f4; font-family:Arial, sans-serif;"> <!-- Outer Wrapper --> <table width="100%" cellpadding="0" cellspacing="0" role="presentation" style="background:#f4f4f4;"> <tr> <td align="center" style="padding:20px;"> <!-- Container --> <table width="600" cellpadding="0" cellspacing="0" role="presentation" style="background:#ffffff;"> <!-- Header --> <tr> <td align="center" style="padding:20px;"> <img src="{{CompanyLogo}}" alt="Company Logo" width="120" style="display:block; border:0; outline:none; text-decoration:none;" /> </td> </tr> <!-- Content --> <tr> <td style="padding:25px; font-size:15px; color:#333333; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> Your <strong>KYC verification is currently pending</strong>. Our team is reviewing your submitted documents. </p> <p> If any additional information is required, we will notify you immediately. </p> <p> For assistance, please contact our support team at <a href="mailto:{{SupportEmail}}" style="color:#0066cc; text-decoration:none;"> {{SupportEmail}} </a>. </p> <p>Thank you for your patience and cooperation.</p> <p> Best regards,<br /> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Spacer --> <tr> <td height="10">&nbsp;</td> </tr> <!-- Footer --> <tr> <td align="center" style="background:#f4f4f4; padding:20px; font-size:12px; color:#777777;"> © {{CompanyName}} — All Rights Reserved. </td> </tr> </table> <!-- End Container --> </td> </tr> </table> <!-- End Wrapper --></body></html>' where Code='KYC' and State='Pending'
END
 

IF EXISTS (SELECT 1 FROM Common.Template where code='Customer' and State='Approved')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Onboarding Completed</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Header / Logo (NO BACKGROUND) --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We are pleased to inform you that your onboarding with <strong>{{CompanyName}}</strong> has been successfully completed and your account is now active. </p> <p> You may now access your account using the link below: </p> <p style="text-align:center; margin:25px 0;"> <a href="{{LoginURL}}" style="background:#1a73e8; color:#ffffff; padding:12px 24px; text-decoration:none; border-radius:6px; display:inline-block; font-size:16px;"> Login to Your Account </a> </p> <p> If you require any assistance, please feel free to contact our support team at <strong>{{SupportEmail}}</strong>. </p> <p> Thank you for choosing <strong>{{CompanyName}}</strong>. We look forward to supporting your financial service needs. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>' where code='Customer' and State='Approved'
END


IF EXISTS (SELECT 1 FROM Common.Template where Code='customer' and State='Closed')
BEGIN
update Common.Template set TemplateContent='<!DOCTYPE html><html><head> <meta charset="UTF-8" /> <title>Onboarding Closed</title></head><body style="margin:0; padding:0; background-color:#f4f4f4; font-family:Arial, sans-serif;"> <table width="100%" cellpadding="0" cellspacing="0" style="background-color:#f4f4f4; padding:40px 0;"> <tr> <td align="center"> <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff; border-radius:10px; overflow:hidden; box-shadow:0 2px 8px rgba(0,0,0,0.1);"> <!-- Header / Logo --> <tr> <td style="padding:20px; text-align:center; background:#ffffff;"> <img src="{{CompanyLogo}}" style="margin-left: auto; margin-right: auto; display: block; outline: none; border: none; text-decoration: none; width: 120px "> </td> </tr> <!-- Body --> <tr> <td style="padding:30px; color:#333; font-size:15px; line-height:1.6;"> <p>Dear <strong>{{ClientName}}</strong>,</p> <p> We wish to inform you that your onboarding process with <strong>{{CompanyName}}</strong> has been closed. </p> <p> This action has been taken based on the final review of your application. If you believe this was done in error or would like to reinitiate the process, please contact our support team. </p> <p> You may reach us anytime at <strong>{{SupportEmail}}</strong>. </p> <p style="margin-top:30px;"> Warm regards,<br> <strong>{{CompanyName}}</strong> </p> </td> </tr> <!-- Footer --> <tr> <td style="background:#f0f0f0; padding:15px; text-align:center; color:#777; font-size:12px;"> © {{CompanyName}}. All rights reserved. </td> </tr> </table> </td> </tr> </table></body></html>' where Code='customer' and State='Closed'
END


---EasyLink Bank Names

delete from Master.BankProviders where Provider = 'easylink'  and Country='indonesia'


IF EXISTS (SELECT 1 FROM master.bankproviders where Country='indonesia'  and Provider='Mesta, Easylink')
BEGIN
update  master.bankproviders set Status=2 where Country='indonesia'  and Provider='Mesta, Easylink'
END



DECLARE @json NVARCHAR(MAX) = N'{
  "code": 0,
  "message": "",
  "data": [
    { "bank_id": "1", "bank_name": "BANK RAKYAT INDONESIA" },
    { "bank_id": "2", "bank_name": "BANK MANDIRI" },
    { "bank_id": "3", "bank_name": "BANK NEGARA INDONESIA" },
    { "bank_id": "4", "bank_name": "BANK DANAMON INDONESIA" },
    { "bank_id": "5", "bank_name": "BANK PERMATA" },
    { "bank_id": "6", "bank_name": "BANK BCA" },
    { "bank_id": "7", "bank_name": "BANK MAYBANK INDONESIA" },
    { "bank_id": "8", "bank_name": "BANK PANIN" },
    { "bank_id": "9", "bank_name": "BANK CIMB NIAGA" },
    { "bank_id": "10", "bank_name": "BANK UOB INDONESIA" },
    { "bank_id": "11", "bank_name": "BANK OCBC NISP" },
    { "bank_id": "12", "bank_name": "BANK CITIBANK" },
    { "bank_id": "13", "bank_name": "BANK CCB INDONESIA" },
    { "bank_id": "14", "bank_name": "BANK ARTHA GRAHA INTERNASIONAL" },
    { "bank_id": "16", "bank_name": "BANK DBS INDONESIA" },
    { "bank_id": "18", "bank_name": "BANK CAPITAL INDONESIA" },
    { "bank_id": "19", "bank_name": "BANK ANZ INDONESIA" },
    { "bank_id": "20", "bank_name": "BANK OF CHINA HONGKONG" },
    { "bank_id": "21", "bank_name": "BANK HSBC INDONESIA" },
    { "bank_id": "22", "bank_name": "BANK RABOBANK" },
    { "bank_id": "23", "bank_name": "BANK JTRUST INDONESIA" },
    { "bank_id": "24", "bank_name": "BANK MAYAPADA" },
    { "bank_id": "25", "bank_name": "BANK OF INDIA INDONESIA" },
    { "bank_id": "26", "bank_name": "BANK MUAMALAT" },
    { "bank_id": "27", "bank_name": "BANK MESTIKA DHARMA" },
    { "bank_id": "28", "bank_name": "BANK SINARMAS" },
    { "bank_id": "29", "bank_name": "BANK MASPION" },
    { "bank_id": "30", "bank_name": "BANK GANESHA" },
    { "bank_id": "31", "bank_name": "BANK ICBC INDONESIA" },
    { "bank_id": "32", "bank_name": "BANK QNB INDONESIA" },
    { "bank_id": "33", "bank_name": "BANK TABUNGAN NEGARA" },
    { "bank_id": "34", "bank_name": "BANK WOORI SAUDARA" },
    { "bank_id": "35", "bank_name": "BANK BTPN" },
    { "bank_id": "36", "bank_name": "BANK VICTORIA SYARIAH" },
    { "bank_id": "37", "bank_name": "BANK BRI SYARIAH" },
    { "bank_id": "38", "bank_name": "BANK BJB SYARIAH" },
    { "bank_id": "39", "bank_name": "BANK MEGA" },
    { "bank_id": "40", "bank_name": "BANK BNI SYARIAH" },
    { "bank_id": "42", "bank_name": "BANK SYARIAH MANDIRI" },
    { "bank_id": "43", "bank_name": "BANK JASA JAKARTA" },
    { "bank_id": "44", "bank_name": "BANK HANA" },
    { "bank_id": "45", "bank_name": "BANK MNC INTERNASIONAL" },
    { "bank_id": "46", "bank_name": "BANK NEO COMMERCE" },
    { "bank_id": "47", "bank_name": "BANK BRI AGRO" },
    { "bank_id": "48", "bank_name": "BANK SBI INDONESIA" },
    { "bank_id": "49", "bank_name": "BANK DIGITAL BCA" },
    { "bank_id": "50", "bank_name": "NOBU BANK" },
    { "bank_id": "51", "bank_name": "BANK MEGA SYARIAH" },
    { "bank_id": "52", "bank_name": "BANK INA PERDANA" },
    { "bank_id": "53", "bank_name": "BANK PANIN DUBAI SYARIAH" },
    { "bank_id": "54", "bank_name": "BANK PRIMA MASTER BANK" },
    { "bank_id": "56", "bank_name": "BANK SAHABAT SAMPOERNA" },
    { "bank_id": "57", "bank_name": "BANK OKE INDONESIA" },
    { "bank_id": "58", "bank_name": "SEABANK" },
    { "bank_id": "59", "bank_name": "BANK BCA SYARIAH" },
    { "bank_id": "60", "bank_name": "BANK JAGO" },
    { "bank_id": "61", "bank_name": "BANK BTPN SYARIAH" },
    { "bank_id": "62", "bank_name": "BANK MULTIARTA SENTOSA" },
    { "bank_id": "63", "bank_name": "BANK MAYORA" },
    { "bank_id": "64", "bank_name": "BANK INDEX SELINDO" },
    { "bank_id": "65", "bank_name": "BANK MANTAP" },
    { "bank_id": "66", "bank_name": "BANK VICTORIA INTERNATIONAL" },
    { "bank_id": "67", "bank_name": "ALLO BANK INDONESIA" },
    { "bank_id": "68", "bank_name": "BANK IBK" },
    { "bank_id": "69", "bank_name": "BANK CTBC INDONESIA" },
    { "bank_id": "70", "bank_name": "BANK COMMONWEALTH" },
    { "bank_id": "71", "bank_name": "BANK BJB" },
    { "bank_id": "72", "bank_name": "BANK DKI" },
    { "bank_id": "73", "bank_name": "BANK DIY" },
    { "bank_id": "74", "bank_name": "BANK JATENG" },
    { "bank_id": "75", "bank_name": "BANK JATIM" },
    { "bank_id": "76", "bank_name": "BANK JAMBI" },
    { "bank_id": "78", "bank_name": "BANK SUMATERA UTARA" },
    { "bank_id": "79", "bank_name": "BANK SUMBAR" },
    { "bank_id": "80", "bank_name": "BANK RIAU KEPRI" },
    { "bank_id": "81", "bank_name": "BANK SUMSELBABEL" },
    { "bank_id": "82", "bank_name": "BANK LAMPUNG" },
    { "bank_id": "83", "bank_name": "BANK KALIMANTAN SELATAN" },
    { "bank_id": "84", "bank_name": "BANK KALIMANTAN BARAT" },
    { "bank_id": "85", "bank_name": "BANK KALTIM KALTARA" },
    { "bank_id": "86", "bank_name": "BANK KALIMANTAN TENGAH" },
    { "bank_id": "87", "bank_name": "BANK SULSELBAR" },
    { "bank_id": "88", "bank_name": "BANK SULUT GORONTALO" },
    { "bank_id": "90", "bank_name": "BANK BALI" },
    { "bank_id": "91", "bank_name": "BANK NUSA TENGGARA TIMUR" },
    { "bank_id": "92", "bank_name": "BANK MALUKU DAN MALUKU UTARA" },
    { "bank_id": "93", "bank_name": "BANK PAPUA" },
    { "bank_id": "94", "bank_name": "BANK BENGKULU" },
    { "bank_id": "95", "bank_name": "BANK SULAWESI TENGAH" },
    { "bank_id": "96", "bank_name": "BANK SULAWESI TENGGARA" },
    { "bank_id": "97", "bank_name": "BANK BANTEN" },
    { "bank_id": "98", "bank_name": "BANK CIMB NIAGA TBK UUS" },
    { "bank_id": "100", "bank_name": "BANK KALIMANTAN BARAT UUS" },
    { "bank_id": "101", "bank_name": "BANK SUMSEL BABEL UUS" },
    { "bank_id": "102", "bank_name": "BANK JAGO TBK UUS" },
    { "bank_id": "103", "bank_name": "BANK KALIMANTAN SELATAN UUS" },
    { "bank_id": "104", "bank_name": "BANK DIY UUS" },
    { "bank_id": "105", "bank_name": "BANK NAGARI UUS" },
    { "bank_id": "106", "bank_name": "BANK MAYBANK INDONESIA UUS" },
    { "bank_id": "107", "bank_name": "BANK DANAMON INDONESIA UUS" },
    { "bank_id": "108", "bank_name": "BANK SINARMAS UUS" },
    { "bank_id": "109", "bank_name": "BANK TABUNGAN NEGARA UUS" },
    { "bank_id": "110", "bank_name": "BANK PERMATA UUS" },
    { "bank_id": "111", "bank_name": "BANK RIAU KEPRI SYARIAH" },
    { "bank_id": "112", "bank_name": "BANK JAWA TENGAH UUS" },
    { "bank_id": "113", "bank_name": "BANK DKI UUS" },
    { "bank_id": "114", "bank_name": "BANK JAWA TIMUR UUS" },
    { "bank_id": "115", "bank_name": "KSEI" },
    { "bank_id": "116", "bank_name": "BANK SYARIAH INDONESIA" },
    { "bank_id": "120", "bank_name": "BANK SULSELBAR UUS" },
    { "bank_id": "121", "bank_name": "BANK KB BUKOPIN SYARIAH" },
    { "bank_id": "123", "bank_name": "BANK OCBC NISP UUS" },
    { "bank_id": "124", "bank_name": "BANK ACEH SYARIAH" },
    { "bank_id": "125", "bank_name": "PT. ESPAY DEBIT INDONESIA KOE" },
    { "bank_id": "127", "bank_name": "BANK AMAR INDONESIA" },
    { "bank_id": "130", "bank_name": "BANK MIZUHO INDONESIA" },
    { "bank_id": "131", "bank_name": "KC JPMORGAN CHASE BANK" },
    { "bank_id": "132", "bank_name": "BANK OF AMERICA" },
    { "bank_id": "135", "bank_name": "BANK ALADIN SYARIAH TBK" },
    { "bank_id": "139", "bank_name": "BANK SUMATERA UTARA UUS" },
    { "bank_id": "142", "bank_name": "BANK RESONA PERDANIA" },
    { "bank_id": "148", "bank_name": "BANK KALTIM DAN KALTARA UUS" },
    { "bank_id": "153", "bank_name": "BANK JAMBI UUS" },
    { "bank_id": "157", "bank_name": "BANK NTB SYARIAH" },
    { "bank_id": "159", "bank_name": "BANK INDONESIA" },
    { "bank_id": "160", "bank_name": "BANK KB BUKOPIN" },
    { "bank_id": "161", "bank_name": "STANDARD CHARTERED BANK" },
    { "bank_id": "162", "bank_name": "MUFG Bank" },
    { "bank_id": "163", "bank_name": "BANK SHINHAN INDONESIA" },
    { "bank_id": "168", "bank_name": "BANK CNB" },
    { "bank_id": "169", "bank_name": "SUPERBANK" },
    { "bank_id": "170", "bank_name": "KROM BANK INDONESIA" },
    { "bank_id": "171", "bank_name": "BANK NANO SYARIAH" },
    { "bank_id": "172", "bank_name": "BANK BNP PARIBAS INDONESIA" },
    { "bank_id": "173", "bank_name": "KOP INTIDANA" },
    { "bank_id": "174", "bank_name": "BANK BARCLAYS" },
    { "bank_id": "175", "bank_name": "BPR SUPRA" },
    { "bank_id": "176", "bank_name": "MANDIRI BPR" },
    { "bank_id": "178", "bank_name": "SGOD PAY" },
    { "bank_id": "179", "bank_name": "IMKAS" },
    { "bank_id": "180", "bank_name": "FINNET" },
    { "bank_id": "181", "bank_name": "ALTOCASH" },
    { "bank_id": "182", "bank_name": "XL TUNAI" },
    { "bank_id": "183", "bank_name": "BANK EKA" },
    { "bank_id": "184", "bank_name": "ALTOPAY" },
    { "bank_id": "185", "bank_name": "BANK ANDA" },
    { "bank_id": "186", "bank_name": "ISO" },
    { "bank_id": "188", "bank_name": "TELKOM" },
    { "bank_id": "189", "bank_name": "DOKU" },
    { "bank_id": "191", "bank_name": "ATMI" },
    { "bank_id": "192", "bank_name": "ATMI-EN" },
    { "bank_id": "193", "bank_name": "BANK SLEMAN" },
    { "bank_id": "194", "bank_name": "ATMBPLUS" },
    { "bank_id": "195", "bank_name": "DIGITAL SOLUSI PTM" },
    { "bank_id": "196", "bank_name": "BANK PANIN SYARIAH" },
    { "bank_id": "197", "bank_name": "BANK STANDARD CHARTERED" },
    { "bank_id": "198", "bank_name": "BANK BUMI ARTA" },
    { "bank_id": "199", "bank_name": "BANK BUKOPIN" },
    { "bank_id": "200", "bank_name": "BANK SYARIAH BUKOPIN" },
    { "bank_id": "201", "bank_name": "BANK MANDIRI TASPEN" },
    { "bank_id": "202", "bank_name": "BANK NUSA TENGGARA BARAT" },
    { "bank_id": "203", "bank_name": "BANK NAGARI" },
    { "bank_id": "204", "bank_name": "BANK RAYA INDONESIA" },
    { "bank_id": "206", "bank_name": "DUTAMONEY" },
    { "bank_id": "207", "bank_name": "E2PAY" },
    { "bank_id": "208", "bank_name": "FELLO" },
    { "bank_id": "209", "bank_name": "GOTAGIHAN" },
    { "bank_id": "210", "bank_name": "GOJEK" },
    { "bank_id": "211", "bank_name": "KASPRO" },
    { "bank_id": "212", "bank_name": "MOTIONPAY" },
    { "bank_id": "213", "bank_name": "PAYDIA" },
    { "bank_id": "214", "bank_name": "TOKOPEDIA" },
    { "bank_id": "215", "bank_name": "BPR KS" }
  ]
}';

INSERT INTO Master.BankProviders
(
    Provider, Country, EasyLinkBankCode, BankName, Status, CreatedDate, CreatedBy
)
SELECT
    'Easylink'        AS Provider,
    'Indonesia'       AS Country,
    j.bank_id         AS EasyLinkBankCode,
    j.bank_name       AS BankName,
    1                 AS Status,
    SYSDATETIME()     AS CreatedDate,
    'System'          AS CreatedBy
FROM OPENJSON(@json, '$.data')
WITH
(
    bank_id   NVARCHAR(50)  '$.bank_id',
    bank_name NVARCHAR(200) '$.bank_name'
) j