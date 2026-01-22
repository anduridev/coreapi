namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class Statuses<T>
    {
        public T? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
    }


    public class StatusLookup<T>
    {
        public T? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public bool? CustomerSubStatus { get; set; }
    }
    public class CustomerSubStatus
    {
        public string? CustomerStatus { get; set; }
    }
}
