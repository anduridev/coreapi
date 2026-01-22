namespace Core.API.Modules.Transaction.View_Model
{
    public class EasyLinkResponse
    {
        public string? disbursement_id { get; set; }
        public string? reference_id { get; set; }
        public string? remittance_type { get; set; }
        public string? source_country { get; set; }
        public string? source_currency { get; set; }
        public string? destination_country { get; set; }
        public string? destination_currency { get; set; }
        public string? source_amount { get; set; }
        public string? destination_amount { get; set; }
        public string? fee { get; set; }
        public string? state { get; set; }
        public string? state_change_time { get; set; }
        public string? reason { get; set; }
    }
}
