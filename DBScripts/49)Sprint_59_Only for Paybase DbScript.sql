----------PayeeRecipient PaybaseTST:----------------

IF NOT EXISTS (
    SELECT 1 
    FROM Common.JsonList 
    WHERE ModuleName = 'PayeeRecipient' 
      AND ScreenName = 'PayeeRecipient'
      AND Code = 'PayeeRecipient'
      AND Name = 'PayeeRecipient'
)
BEGIN
    INSERT INTO Common.JsonList
    (
        Id,
        ModuleName,
        ScreenName,
        Code,
        Name,
        JsonData,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        Status
    )
    VALUES
    (
        NEWID(),
        'PayeeRecipient',
        'PayeeRecipient',
        'PayeeRecipient',
        'PayeeRecipient',
        '{"recipient":[{"field":"firstName","label":"First Name","isMandatory":"true","fieldType":"string","validationType":"firstName","maxLength":"50","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left relative mb-0","wrapperClassName":""},{"field":"lastName","label":"Last Name","isMandatory":"true","fieldType":"string","validationType":"lastName","maxLength":"50","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left mb-0","wrapperClassName":""},{"field":"businessName","label":"Business Name","isMandatory":"true","fieldType":"string","validationType":"businessName","maxLength":"50","colSpan":"half","colDivide":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"business"}],"className":"text-left mb-4","wrapperClassName":""},{"field":"email","label":"Email","isMandatory":"false","fieldType":"string","validationType":"email","maxLength":"50","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"text-left mb-0","wrapperClassName":""},{"field":"phone","label":"Phone number","isMandatory":"false","fieldType":"phone","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"flex country-form-item relative select-hover","wrapperClassName":""},{"field":"relation","label":"Relation","isMandatory":"true","fieldType":"lookup","lookupSource":"relation","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"addressTypeDetails","equals":false}],"className":"mb-0 custom-select-float","wrapperClassName":""}],"address":[{"field":"country","label":"Country","isMandatory":"true","fieldType":"lookup","lookupKey":"countries","fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleCountrySelect","colSpan":"half","className":"mb-0 custom-select-float","wrapperClassName":""},{"field":"state","label":"State","isMandatory":"false","fieldType":"lookup","lookupKey":"states","fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleStateSelect","colSpan":"half","className":"mb-0 custom-select-float !w-full","wrapperClassName":""},{"field":"city","label":"City","isMandatory":"true","fieldType":"string","validationType":"city","maxLength":"50","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"line1","label":"Street","isMandatory":"false","fieldType":"string","validationType":"street","maxLength":"400","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"postalCode","label":"Postal Code","isMandatory":"true","fieldType":"string","validationType":"postalCode","maxLength":"9","colSpan":"half","className":"text-left mb-0","wrapperClassName":""}]}',
        GETDATE(),
        'System',
        NULL,
        'System',
        1
    )
END;

----------PayeeRecipient PaybaseTST:----------------

--------PayeeRecipient Other Projects:---------

IF NOT EXISTS (
    SELECT 1 
    FROM Common.JsonList 
    WHERE ModuleName = 'PayeeRecipient' 
      AND ScreenName = 'PayeeRecipient'
      AND Code = 'PayeeRecipient'
      AND Name = 'PayeeRecipient'
)
BEGIN
    INSERT INTO Common.JsonList
    (
        Id,
        ModuleName,
        ScreenName,
        Code,
        Name,
        JsonData,
        CreatedDate,
        CreatedBy,
        ModifiedDate,
        ModifiedBy,
        Status
    )
    VALUES
    (
        NEWID(),
        'PayeeRecipient',
        'PayeeRecipient',
        'PayeeRecipient',
        'PayeeRecipient',
        '{"recipient":[{"field":"firstName","label":"First Name","isMandatory":"true","fieldType":"string","validationType":"firstName","maxLength":"50","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left relative mb-0","wrapperClassName":""},{"field":"lastName","label":"Last Name","isMandatory":"true","fieldType":"string","validationType":"lastName","maxLength":"50","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"personal"}],"className":"text-left mb-0","wrapperClassName":""},{"field":"businessName","label":"Business Name","isMandatory":"true","fieldType":"string","validationType":"businessName","maxLength":"50","colSpan":"half","colDivide":true,"conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"accountTypeDetails","equals":"business"}],"className":"text-left mb-4","wrapperClassName":""},{"field":"email","label":"Email","isMandatory":"true","fieldType":"string","validationType":"email","maxLength":"50","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"text-left mb-0","wrapperClassName":""},{"field":"phone","label":"Phone number","isMandatory":"true","fieldType":"phone","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false}],"className":"flex country-form-item relative select-hover","wrapperClassName":""},{"field":"relation","label":"Relation","isMandatory":"true","fieldType":"lookup","lookupSource":"relation","colSpan":"half","conditions":[{"source":"context","key":"isFirstParty","equals":false},{"source":"form","key":"addressTypeDetails","equals":"3rd Party"}],"className":"mb-0 custom-select-float","wrapperClassName":""}],"address":[{"field":"country","label":"Country","isMandatory":"true","fieldType":"lookup","lookupKey":"countries","fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleCountrySelect","colSpan":"half","className":"mb-0 custom-select-float","wrapperClassName":""},{"field":"state","label":"State","isMandatory":"true","fieldType":"lookup","lookupKey":"states","fieldNames":{"label":"name","value":"name"},"onSelectHandler":"handleStateSelect","colSpan":"half","className":"mb-0 custom-select-float !w-full","wrapperClassName":""},{"field":"city","label":"City","isMandatory":"true","fieldType":"string","validationType":"city","maxLength":"50","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"line1","label":"Street","isMandatory":"false","fieldType":"string","validationType":"street","maxLength":"400","colSpan":"half","className":"text-left relative mb-0","wrapperClassName":""},{"field":"postalCode","label":"Postal Code","isMandatory":"true","fieldType":"string","validationType":"postalCode","maxLength":"9","colSpan":"half","className":"text-left mb-0","wrapperClassName":""}]}',
        GETDATE(),
        'System',
        NULL,
        'System',
        1
    )
END;

--------PayeeRecipient Other Projects:---------