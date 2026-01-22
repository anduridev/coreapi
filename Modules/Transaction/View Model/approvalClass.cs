namespace NeoBankContainers.Services.Core.API.Modules.Modules.Transaction.View_Model
{
    public class ApprovalClass
    {
        public bool IsCryptoWithdrawAdminApprovalRequired { get; set; }
        public bool IsFiatWithdrawAdminApprovalRequired { get; set; }
        public bool IsFiatDepositAdminApprovalRequired { get; set; }
        public bool ISPayoutFiatAdminApproval { get; set; }
        public bool IsPayoutCryptoAdminApproval { get; set; }

    }
    public class MinimumTransactionFee
    {
        public string? TransactionType { get; set; }
        public string? Value { get; set; }

    }



    public class TransactionApprovalProcessConfig
    {
        public bool Vault_Withdraw_Fiat_Requires_Admin_Approval { get; set; }
        public bool Vault_Withdraw_Deposit_Requires_Admin_Approval { get; set; }
        public bool Payee_Fiat_Requires_Admin_Approval { get; set; }
        public bool Payee_Crypto_Requires_Admin_Approval { get; set; }
        public bool Payment_Payout_Fiat_Requires_Admin_Approval { get; set; }
        public bool Payment_Payout_Crypto_Requires_Admin_Approval { get; set; }
        public bool Payment_Payin_Fiat_Requires_Admin_Approval { get; set; }
        public bool Payment_Payin_Crypto_Requires_Admin_Approval { get; set; }
        public bool Bank_Account_Creation_Requires_Admin_Approval { get; set; }
        public bool Bank_Withdraw_Fiat_Requires_Admin_Approval { get; set; }
        public bool Bank_Deposit_Fiat_Requires_Admin_Approval { get; set; }
    }

}
