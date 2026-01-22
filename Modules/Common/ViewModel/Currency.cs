namespace Core.API.Modules.Common.ViewModel
{
    public class Currency
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Note { get; set; }
        public string? TransactionAdditionalFields { get; set; }
    }
}
