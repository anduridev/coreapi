---------Transaction Reset permission added------------

if exists (select * from Security.RolePermission where FeatureName='Transactions' and RoleId in (select id from Security.Role where appname ='Admin'))
begin
	update Security.RolePermission set Permissions= '{"actions":[{"name":"View","isEnabled":true,"icon":""},{"name":"Excel Export","isEnabled":true,"icon":""},{"name":"Create Case","isEnabled":true,"icon":"createcases"},{"name":"DepositFiat Add","isEnabled":true,"icon":"add-icon"},{"name":"DepositFiat Edit","isEnabled":true,"icon":"add-icon"},{"name":"Allocate Deposit","isEnabled":true,"icon":"allocate-icon"},{"name":"Dismiss Deposit","isEnabled":true,"icon":"dismiss-icon"},{"name":"Reset","isEnabled":true,"icon":"reset-icon"},{"name":"State Change","isEnabled":true,"icon":"statechange"}],"tabs":[]}' where FeatureName='Transactions' and RoleId in (select id from Security.Role where appname ='Admin')
end