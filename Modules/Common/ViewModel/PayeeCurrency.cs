namespace Core.API.Modules.Common.ViewModel
{
    public class PayeeCurrency
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public List<PaymentInformation>? PaymentInfo { get; set; }
        public List<CountryDto>? Countries { get; set; }
    }

    public class CountryDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
    }

    public class PaymentInformation
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Logo { get; set; }
        public string? Type { get; set; }
        public int Recorder { get; set; }
        public List<PaymentInfoField>? Fields { get; set; }
    }

    public class PaymentInfoField
    {
        public string? Field { get; set; }
        public string? Label { get; set; }
        public string? IsMandatory { get; set; }
        public string? Validation { get; set; }
        public string? FieldType { get; set; }
        public string? MaxLength { get; set; }
    }

}
