using Yellowblock.Utils;

namespace Core.API.Modules.Transaction.View_Model
{
    public class TenentConfigurationViewModel
    {
        public string bank_withdraw_fiat_requires_admin_approval { get; set; }
        public string bank_deposit_fiat_requires_admin_approval { get; set; }
        public string vault_withdraw_deposit_requires_admin_approval { get; set; }
        public string payee_crypto_requires_admin_approval { get; set; }
        public string vault_withdraw_crypto_requires_admin_approval { get; set; }
      //  public string vault_deposit_fiat_requires_admin_approval { get; set; }
      //  public string vault_withdraw_fiat_requires_admin_approval { get; set; }
      

    }
    
}
