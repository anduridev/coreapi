
IF NOT EXISTS (SELECT 1 FROM Security.RolePermission  WHERE  FeatureName = 'Compliance' AND ScreenName = 'Compliance')
BEGIN
    INSERT INTO Security.RolePermission 
    (Id, RoleId, AppName, FeatureName, ScreenName, IsEnabled, [Permissions], [Permissionkey], Status, RecOrder, CreatedDate, CreatedBy,Path,ClassName)
    VALUES (NEWID(), 
        null, 
        'Admin', 
        'Compliance', 
        'Compliance', 
        1, 
        '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""}],"tabs":[{"name":"KYC","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"KYT","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Payees","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]},{"name":"Cases","isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""}]}]}', 
        'Admin_Compliance', 
        1, 
        12, 
        GETUTCDATE(), 
        'System',
		'/Compliance',
		'icon compliance-icon'
    );
END;

DECLARE @templateId UNIQUEIDENTIFIER;
DECLARE @templatePermission NVARCHAR(MAX);
DECLARE @permissionKey NVARCHAR(255);
DECLARE @appName NVARCHAR(100);
DECLARE @featureName NVARCHAR(100);
DECLARE @screenName NVARCHAR(100);
DECLARE @path NVARCHAR(200);
DECLARE @className NVARCHAR(100);
DECLARE @status INT = 1;
DECLARE @recOrder INT = 12;
DECLARE @createdBy NVARCHAR(100) = 'System';

SELECT TOP 1
    @templatePermission = [Permissions],
    @permissionKey = [Permissionkey],
    @appName = AppName,
    @featureName = FeatureName,
    @screenName = ScreenName,
    @path = Path,
    @className = ClassName
FROM Security.RolePermission
WHERE RoleId IS NULL AND FeatureName = 'Compliance' AND ScreenName = 'Compliance';

INSERT INTO Security.RolePermission (
    Id, RoleId, AppName, FeatureName, ScreenName,
    IsEnabled, [Permissions], [Permissionkey], Status, RecOrder,
    CreatedDate, CreatedBy, Path, ClassName
)
SELECT 
    NEWID(), 
    R.RoleId,
    @appName,
    @featureName,
    @screenName,
    1,
    @templatePermission,
    @permissionKey,
    @status,
    @recOrder,
    GETUTCDATE(),
    @createdBy,
    @path,
    @className
FROM (
    SELECT DISTINCT RoleId
    FROM Security.RolePermission
    WHERE AppName = 'Admin' and  RoleId IS NOT NULL
) R
WHERE NOT EXISTS (
    SELECT 1 
    FROM Security.RolePermission RP 
    WHERE RP.RoleId = R.RoleId  AND RP.FeatureName = @featureName AND RP.ScreenName = @screenName
);









UPDATE Security.RolePermission
SET RecOrder = 13
WHERE FeatureName = 'Settings' AND ScreenName = 'Settings';

UPDATE Security.RolePermission
SET RecOrder = 14
WHERE FeatureName = 'Settings' AND ScreenName = 'Roles';

UPDATE Security.RolePermission
SET RecOrder = 15
WHERE FeatureName = 'Settings' AND ScreenName = 'Users';


UPDATE Security.RolePermission
SET RecOrder = 16
WHERE FeatureName = 'Settings' AND ScreenName = 'Cards Set Up';

UPDATE Security.RolePermission
SET RecOrder = 17
WHERE FeatureName = 'Settings' AND ScreenName = 'Tokens';

UPDATE Security.RolePermission
SET RecOrder = 18
WHERE FeatureName = 'Settings' AND ScreenName = 'Products';

UPDATE Security.RolePermission
SET RecOrder = 19
WHERE FeatureName = 'Settings' AND ScreenName = 'Commissions';

UPDATE Security.RolePermission
SET RecOrder = 20
WHERE FeatureName = 'Settings' AND ScreenName = 'AuditLogs';

UPDATE Security.RolePermission
SET RecOrder = 21
WHERE FeatureName = 'Settings' AND ScreenName = 'Notices';

UPDATE Security.RolePermission
SET RecOrder = 22
WHERE FeatureName = 'Reports' AND ScreenName = 'Reports';


IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Compliance' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Compliance','https://arthadevcore.artha.work/','api/v1/Compliance/','{\"columns\":[{\"field\":\"customerId\",\"title\":\"Customer ID\",\"filter\":true,\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":1,\"originalIndex\":1,\"isFiltered\":false},{\"field\":\"businessORPersonalName\",\"title\":\"Name\",\"filter\":true,\"width\":220,\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"userName\",\"title\":\"User Name\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false},{\"field\":\"country\",\"title\":\"Country\",\"filter\":true,\"width\":140,\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false},{\"field\":\"phoneNumber\",\"title\":\"Phone Number\",\"filter\":true,\"width\":180,\"show\":true,\"orderIndex\":5,\"originalIndex\":5,\"isFiltered\":false,\"customCell\":\"RFP\"},{\"field\":\"email\",\"title\":\"Email\",\"filter\":true,\"width\":220,\"show\":true,\"orderIndex\":6,\"originalIndex\":6,\"isFiltered\":false,\"customCell\":\"RFP\"},{\"field\":\"phoneVerified\",\"title\":\"Phone Verified\",\"filter\":true,\"width\":150,\"show\":true,\"orderIndex\":7,\"originalIndex\":7,\"isFiltered\":false},{\"field\":\"emailVerIfied\",\"title\":\"Email Verified\",\"filter\":true,\"width\":150,\"show\":true,\"orderIndex\":8,\"originalIndex\":8,\"isFiltered\":false},{\"field\":\"kycorkybVerified\",\"title\":\"KYC/KYB State\",\"filter\":true,\"width\":180,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":9,\"originalIndex\":9,\"isFiltered\":false},{\"field\":\"accountType\",\"title\":\"Account Type\",\"filter\":true,\"width\":150,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":10,\"originalIndex\":10,\"isFiltered\":false},{\"field\":\"commissionTier\",\"title\":\"Membership\",\"filter\":true,\"width\":150,\"show\":true,\"orderIndex\":11,\"originalIndex\":11,\"isFiltered\":false},{\"field\":\"registrationDate\",\"title\":\"Registered Date\",\"filter\":true,\"filterType\":\"date\",\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":12,\"originalIndex\":12,\"isFiltered\":false},{\"field\":\"state\",\"title\":\"State\",\"filter\":true,\"width\":120,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":13,\"originalIndex\":13,\"isFiltered\":false},{\"field\":\"approvedDate\",\"title\":\"Approved Date\",\"filter\":true,\"filterType\":\"date\",\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":14,\"originalIndex\":14,\"isFiltered\":false},{\"field\":\"reasonForRejection\",\"title\":\"Reason for rejection\",\"filter\":true,\"width\":200,\"show\":true,\"orderIndex\":15,\"originalIndex\":15,\"isFiltered\":false}],\"dataState\":{}}',NULL,'System',NULL,GETDATE(),NULL,1)
END
GO




-- Compliance-Customers
-- FromState: Active
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'Active' AND ToStates = 'AML Flagged,Under Investigation,Enhanced Due Diligence Required,Account Suspended,SAR Filed,Account Closed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','Active','AML Flagged,Under Investigation,Enhanced Due Diligence Required,Account Suspended,SAR Filed,Account Closed',1,NULL);
END
GO

-- FromState: AML Flagged
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'AML Flagged' AND ToStates = 'Active,Under Investigation,Enhanced Due Diligence Required,Account Suspended,SAR Filed,Account Closed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','AML Flagged','Active,Under Investigation,Enhanced Due Diligence Required,Account Suspended,SAR Filed,Account Closed',1,NULL);
END
GO

-- FromState: Under Investigation
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'Under Investigation' AND ToStates = 'Active,AML Flagged,Enhanced Due Diligence Required,Account Suspended,SAR Filed,Account Closed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','Under Investigation','Active,AML Flagged,Enhanced Due Diligence Required,Account Suspended,SAR Filed,Account Closed',1,NULL);
END
GO

-- FromState: Enhanced Due Diligence Required
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'Enhanced Due Diligence Required' AND ToStates = 'Active,AML Flagged,Under Investigation,Account Suspended,SAR Filed,Account Closed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','Enhanced Due Diligence Required','Active,AML Flagged,Under Investigation,Account Suspended,SAR Filed,Account Closed',1,NULL);
END
GO

-- FromState: Account Suspended
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'Account Suspended' AND ToStates = 'Active,AML Flagged,Under Investigation,Enhanced Due Diligence Required,SAR Filed,Account Closed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','Account Suspended','Active,AML Flagged,Under Investigation,Enhanced Due Diligence Required,SAR Filed,Account Closed',1,NULL);
END
GO

-- FromState: SAR Filed
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'SAR Filed' AND ToStates = 'Active,AML Flagged,Under Investigation,Enhanced Due Diligence Required,Account Suspended,Account Closed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','SAR Filed','Active,AML Flagged,Under Investigation,Enhanced Due Diligence Required,Account Suspended,Account Closed',1,NULL);
END
GO

-- FromState: Account Closed
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Customers' AND FromState = 'Account Closed' AND ToStates = 'Active,AML Flagged,Under Investigation,Enhanced Due Diligence Required,Account Suspended,SAR Filed')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Customers','Account Closed','Active,AML Flagged,Under Investigation,Enhanced Due Diligence Required,Account Suspended,SAR Filed',1,NULL);
END
GO







-- Compliance-Transactions
-- FromState: Under Review
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Transactions' AND FromState = 'Under Review' AND ToStates = 'Initialized,Information Requested,Escalated,Resolved')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Transactions','Under Review','Initialized,Information Requested,Escalated,Resolved',1,NULL);
END
GO

-- FromState: Under Initialized
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Transactions' AND FromState = 'Initialized' AND ToStates = 'Under Review,Information Requested,Escalated,Resolved')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Transactions','Initialized','Under Review,Information Requested,Escalated,Resolved',1,NULL);
END
GO

-- FromState: Information Requested
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Transactions' AND FromState = 'Information Requested' AND ToStates = 'Under Review, Initialized,Escalated,Resolved')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Transactions','Information Requested','Under Review,Initialized,Escalated,Resolved',1,NULL);
END
GO

-- FromState: Escalated
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Transactions' AND FromState = 'Escalated' AND ToStates = 'Under Review, Initialized,Information Requested,Resolved')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Transactions','Escalated','Under Review,Initialized,Information Requested,Resolved',1,NULL);
END
GO

-- FromState: Resolved
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Transactions' AND FromState = 'Resolved' AND ToStates = 'Under Review, Initialized,Information Requested,Escalated')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Transactions','Resolved','Under Review,Initialized,Information Requested,Escalated',1,NULL);
END
GO





-- Compliance-Payees
-- FromState: Approved
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Payees' AND FromState = 'Approved' AND ToStates = 'Pending Analysis,Under Monitoring,Flagged,Requires Manual Review,Associated With SAR')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Payees','Approved','Pending Analysis,Under Monitoring,Flagged,Requires Manual Review,Associated With SAR',1,NULL);
END
GO

-- FromState: Pending Analysis
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Payees' AND FromState = 'Pending Analysis' AND ToStates = 'Approved,Under Monitoring,Flagged,Requires Manual Review,Associated With SAR')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Payees','Pending Analysis','Approved,Under Monitoring,Flagged,Requires Manual Review,Associated With SAR',1,NULL);
END
GO

-- FromState: Under Monitoring
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Payees' AND FromState = 'Under Monitoring' AND ToStates = 'Approved,Pending Analysis,Flagged,Requires Manual Review,Associated With SAR')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Payees','Under Monitoring','Approved,Pending Analysis,Flagged,Requires Manual Review,Associated With SAR',1,NULL);
END
GO

-- FromState: Flagged
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Payees' AND FromState = 'Flagged' AND ToStates = 'Approved,Pending Analysis,Under Monitoring,Requires Manual Review,Associated With SAR')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Payees','Flagged','Approved,Pending Analysis,Under Monitoring,Requires Manual Review,Associated With SAR',1,NULL);
END
GO

-- FromState: Requires Manual Review
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Payees' AND FromState = 'Requires Manual Review' AND ToStates = 'Approved,Pending Analysis,Under Monitoring,Flagged,Associated With SAR')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Payees','Requires Manual Review','Approved,Pending Analysis,Under Monitoring,Flagged,Associated With SAR',1,NULL);
END
GO

-- FromState: Associated With SAR
IF NOT EXISTS (SELECT 1 FROM Common.StateChange WHERE Type = 'Compliance-Payees' AND FromState = 'Associated With SAR' AND ToStates = 'Approved,Pending Analysis,Under Monitoring,Flagged,Requires Manual Review')
BEGIN
    INSERT INTO Common.StateChange (Id, Type, FromState, ToStates, Status, PreviousState)
    VALUES 
	(NEWID(),'Compliance-Payees','Associated With SAR','Approved,Pending Analysis,Under Monitoring,Flagged,Requires Manual Review',1,NULL);
END
GO