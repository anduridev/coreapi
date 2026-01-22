namespace Core.API.Modules.Common.ViewModel
{
    public class ProviderBanks
    {
        public string? Code { get; set; }
        public string? Name { get; set; }

    }


    public class BankProvider
    {
        public string? Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
    }

    public class BankProviderResponse
    {
        public List<BankProvider>? Banks { get; set; }
    }

    public class BankResponse
    {
        public List<ProviderBanks>? Banks { get; set; }
    }
    public class UpdatePayeeStatus
    {
        public Guid Id { get; set; }
        public Guid TypeId { get; set; }
    }
}

