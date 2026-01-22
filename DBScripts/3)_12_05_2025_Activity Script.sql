IF NOT EXISTS (
    SELECT * 
    FROM INFORMATION_SCHEMA.TABLES 
    WHERE TABLE_SCHEMA = 'Common' 
      AND TABLE_NAME = 'Activity'
)
BEGIN
    CREATE TABLE [Common].[Activity]
    (
        Id UNIQUEIDENTIFIER NOT NULL,
        CustomerId UNIQUEIDENTIFIER NULL,
        TypeId UNIQUEIDENTIFIER NULL,
        Action NVARCHAR(100) NOT NULL,        -- E.g., "Login", "PasswordReset"
        ActionState NVARCHAR(100) NULL,       -- E.g., "Started", "Failed", "Succeeded"
        Info NVARCHAR(MAX) NULL,              -- Any detailed description or serialized metadata
        RetryCount INT NULL,                  -- Times retried (if applicable)
        Status NVARCHAR(50) NULL,             -- E.g., "Success", "Failure", "Blocked"
        CreatedAt DATETIME2(7) NOT NULL DEFAULT SYSDATETIME(),
 
        CONSTRAINT [PK_Activity_Id] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END