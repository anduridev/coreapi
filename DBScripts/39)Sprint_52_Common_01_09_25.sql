IF EXISTS (SELECT 1 FROM Master.Products WHERE Type = 'BankFiat')
BEGIN
    UPDATE Master.Products
    SET Remarks = '[{"Type":"Deposit","Note":"We currently allow only first-party deposits (from accounts in your name)."},{"Type":"Withdraw","Note":"We currently allow only 1st Party payments (to your own accounts)."}]'
    WHERE Type = 'BankFiat';
END