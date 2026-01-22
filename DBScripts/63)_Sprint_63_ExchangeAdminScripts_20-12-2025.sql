IF NOT EXISTS ( SELECT 1 FROM sys.columns WHERE name = N'NetProfitInBase'  AND object_id = OBJECT_ID(N'Finance.Transaction'))
BEGIN
    ALTER TABLE Finance.[Transaction]  ADD NetProfitInBase DECIMAL(36,18) NULL;
END;

---------------------------------------------------------------------------------------------------------------------------------------
IF NOT EXISTS ( SELECT 1 FROM sys.columns WHERE name = N'CompanyProfitInBase'  AND object_id = OBJECT_ID(N'Finance.Transaction'))
BEGIN
    ALTER TABLE Finance.[Transaction]  ADD CompanyProfitInBase DECIMAL(36,18) NULL;
END;  

-------------------------------------------------------------------------------------------------------------

IF EXISTS (SELECT 1 FROM Security.RolePermission rp  INNER JOIN Security.Role r ON rp.RoleId = r.Id WHERE rp.FeatureName = 'Exchange' AND r.Role = 'Admin')
BEGIN
update Security.RolePermission set Permissions='{"Actions":[{"Name":"Add","IsEnabled":true,"Icon":""},{"Name":"View","IsEnabled":true,"Icon":""},{"Name":"Excel Export","IsEnabled":true,"Icon":""},{"Name":"Save Layout","IsEnabled":true,"Icon":""},{"Name":"Reset Layout","IsEnabled":true,"Icon":""},{"Name":"Clear Filters","IsEnabled":true,"Icon":""},{"Name":"Refresh","IsEnabled":true,"Icon":""}],"Tabs":[]}'  where Featurename ='Exchange' and  roleid 
  in (select Id from Security.Role where Role ='Admin')
END