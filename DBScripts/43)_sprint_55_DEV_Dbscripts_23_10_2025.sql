
----Adding Onboarding menu tab and permission----

IF NOT EXISTS (SELECT 1 FROM Security.RolePermission WHERE AppName = 'Admin'AND FeatureName = 'Onboarding'AND ScreenName = 'Onboarding')
BEGIN
    INSERT INTO Security.RolePermission
        (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled,
         Permissions, PermissionKey, Status, RecOrder, CreatedDate,
         CreatedBy, ModifiedDate, ModifiedBy, ParentId,Path, ClassName,
         IsAnalytics, IsEnableHelpLink, HelpLinkURL)
    VALUES
        (NEWID(), 'AD78A993-8F5E-4FD2-AA6E-4D74F6C4789E', 'Admin', 'Onboarding', 'Onboarding', 1,'{"actions":[{"name":"View","isEnabled":true,"icon":""}],"tabs":[]}',
         'Admin_Onboarding', 1, 2, GETDATE(),
         'System', NULL, NULL, NULL, '/onboarding','icon onboarding', 0, 0, NULL);
END
Go