namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{
    public class CardPin
    {
        public string? code { get; set; }
        public string? msg { get; set; }
        public CardPinData data { get; set; }
    }
    public class CardPinData
    {
        public string? cardId { get; set; }
        public string? cardPin { get; set; }
    }
}
