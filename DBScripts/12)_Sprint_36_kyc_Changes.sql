-----------------------Sprint-36-------Kycchanges--------------------------

IF NOT EXISTS (SELECT 1 FROM common.statechange WHERE Type = 'kyc-kyb'AND FromState = 'Pending'AND ToStates = 'Approved,Rejected')
BEGIN
    INSERT INTO common.statechange (Id, Type,FromState,ToStates, Status,PreviousState)
    VALUES (NEWID(),'kyc-kyb','Pending','Approved,Rejected', 1,NULL);
END
GO

-----------IsDefaultCardProvider-----------------

IF NOT EXISTS (SELECT * FROM Common.TenantConfigurations WHERE Name = 'IsDefaultCardProvider')
BEGIN
    INSERT INTO Common.TenantConfigurations (Id, Name, ValueorJson, CreatedDate, Createdby, Status)
    VALUES (NEWID(),'IsDefaultCardProvider','{"IsDefaultCardProvider":true}',GETDATE(),'System',1)
END
GO