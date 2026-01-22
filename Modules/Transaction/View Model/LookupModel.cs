namespace NeoBankContainers.Services.Core.API.Modules.Transaction.View_Model
{


    public class KpisLookup<T>
    {
        public T? Name { get; set; } 
        public decimal? Value { get; set; }
        public bool IsCount { get; set; }
        public string? BaseCurrency { get; set; }
    }
}
