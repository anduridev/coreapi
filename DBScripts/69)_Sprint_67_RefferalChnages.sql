IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE name = 'ReferralLink'
      AND object_id = OBJECT_ID('Member.Customer')
)
BEGIN
    ALTER TABLE Member.Customer
    ADD ReferralLink NVARCHAR(256);
END