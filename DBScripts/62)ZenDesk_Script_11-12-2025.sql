

------ZenDesk permissions in Admin-----------

IF NOT EXISTS (SELECT 1 FROM Security.RolePermission AppName = 'admin' and FeatureName = 'Support Tickets' and status = 1)
Begin
insert into Security.RolePermission(Id,RoleId,AppName,FeatureName,ScreenName,IsEnabled,Permissions,Permissionkey,Status,RecOrder,CreatedDate,CreatedBy,Path,ClassName)
values(NEWID(),(select Id from Security.Role where Role = 'Admin'),'Admin','Support Tickets','Support Tickets',1,
'{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Add","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""}],"tabs":[{"name":"All Tickets",
"isEnabled":true,"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Create","isEnabled":true,"icon":""},{"name":"Reply","isEnabled":true,"icon":""}]}]}','Support_Tickets',1,12,GETDATE(),
'System','/supporttkts','icon supportTkt-menu')
END

------------------------- Grid meta Data--------------

IF Not EXISTS (SELECT * FROM Common.GridMetaData WHERE ScreenName ='Support Tickets' )
BEGIN
INSERT INTO Common.GridMetaData (Id,UserId,ScreenName,Url,APIMethod,GridMetaData,IsModified,CreatedBy,ModifiedBy,CreatedDate,ModifiedDate,Status)
VALUES
(NEWID(),'00000000-0000-0000-0000-000000000000','Support Tickets','https://tstcore.rapidz.money/','api/v1/admin/tickets',
'{\"columns\":[{\"field\":\"subject\",\"title\":\"Subject\",\"filter\":true,\"width\":250,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":2,\"originalIndex\":2,\"isFiltered\":false},{\"field\":\"status\",\"title\":\"Status\",\"filter\":false,\"width\":160,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":4,\"originalIndex\":4,\"isFiltered\":false},{\"field\":\"createdAt\",\"title\":\"Created Date\",\"filter\":true,\"width\":200,\"customCell\":\"RFP\",\"show\":true,\"orderIndex\":3,\"originalIndex\":3,\"isFiltered\":false}],\"dataState\":{}}'
,NULL,'System',NULL,GETDATE(),NULL,1)
END
GO