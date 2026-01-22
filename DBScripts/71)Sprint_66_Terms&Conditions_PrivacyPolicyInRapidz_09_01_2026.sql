-------------->Aggrement

IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Aggrement')
BEGIN
update Common.Template set TemplateContent='https://www.rapidz.money/terms-and-conditions',Action='website' where code='Aggrement'
End
---->Privacy Policy
IF EXISTS (SELECT 1 FROM Common.Template WHERE Code = 'Privacy Policy')
BEGIN
update Common.Template set TemplateContent='https://www.rapidz.money/privacy-policy',Action='website' where code='Privacy Policy'
End