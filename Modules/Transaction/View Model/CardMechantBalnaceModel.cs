namespace Core.API.Modules.Transaction.View_Model
{
    public class CardMechantBalnaceModel
    {
        public string? Action { get; set; }
        public string? Feature { get; set; }
        public string? TransactionAmount { get; set; }
        public string? AvailableBalance { get; set; }
        public string? ProviderName { get; set; }
        public string? State { get; set; }

    }
}
