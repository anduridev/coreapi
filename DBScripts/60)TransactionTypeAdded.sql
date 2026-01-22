
IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in( N'TXActionType') AND Object_ID = Object_ID(N'Finance.[Transaction]'))
BEGIN
alter table Finance.[Transaction]  add TXActionType nvarchar(500) NULl
END
GO



uPDATE Finance.[Transaction] SET TXActionType = 'Depsoit Crypto' where TxType = 'Deposit' and TxSubType = 'Crypto' AND ProductType = 'DepositCrypto'

Update Finance.[Transaction] set TXActionType = 'Withdraw Crypto' where TxType = 'Withdraw' and TxSubType = 'Crypto' and Action = 'Withdraw'

Update Finance.[Transaction] set TXActionType = 'Card Creation Payment' where TxType = 'Withdraw' and TxSubType = 'Crypto' and Action = 'Apply Card'

Update Finance.[Transaction] set TXActionType = 'Card Top Up Payment' where TxType = 'Withdraw' and TxSubType = 'Crypto' and Action = 'Top up Card'

Update Finance.[Transaction] set TXActionType = 'Card Top Up' where TxType = 'Deposit' and TxSubType = 'Fiat' and Action = 'Top up Card'

Update Finance.[Transaction] set TXActionType = MerchantName  where TxType = 'Withdraw' and TxSubType = 'Fiat' and Action = 'Consume'

Update Finance.[Transaction] set TXActionType = MerchantName + ' Fee'  where TxType = 'Withdraw' and TxSubType = 'Fiat' and Action = 'Fee'

Update Finance.[Transaction] set TXActionType = MerchantName + ' Refund'  where TxType = 'Deposit' and TxSubType = 'Fiat' and Action = 'Refund'

Update Finance.[Transaction] set TXActionType = 'Sell'  where TxType = 'Sell' 

Update Finance.[Transaction] set TXActionType = 'Buy'  where TxType = 'Buy' 

Update Finance.[Transaction] set TXActionType = 'First Recharge'  where Action = 'First Recharge' 





Update Common.JsonList set JsonData = '{"TransactionTypes":[{"Name":"All","Code":"all","Recorder":1},{"Name":"Buy","Code":"Buy","Recorder":2},{"Name":"Sell","Code":"Sell","Recorder":2},{"Name":"Deposit Crypto","Code":"depositcrypto","Recorder":2},{"Name":"Deposit Fiat","Code":"depositfiat","Recorder":3},{"Name":"Withdraw Crypto","Code":"withdrawcrypto","Recorder":4},{"Name":"Withdraw Fiat","Code":"withdrawfiat","Recorder":5},{"Name":"Card Creation Payment","Code":"cards","Recorder":6},{"Name":"First Recharge","Code":"First Recharge","Recorder":6},{"Name":"Card Top Up Payment","Code":"Card Top Up Payment","Recorder":7},{"Name":"Card Top Up","Code":"Card Top Up","Recorder":7},{"Name":"Consume","Code":"consume","Recorder":8},{"Name":"Pay In Crypto","Code":"Pay In Crypto","Recorder":9},{"Name":"Payout Fiat","Code":"Payout Fiat","Recorder":10},{"Name":"Payout Crypto","Code":"Payout Crypto","Recorder":11}]}' where Name = 'TransactionTypesLookUp'