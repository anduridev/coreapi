namespace Core.API.Modules.Common.ViewModel
{
    public class PaymentTypes
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public List<PaymentFields>? Fields { get; set; }
    }

    public class PaymentFields
    {
        public string? Field { get; set; }
        public string? Label { get; set; }
        public string? IsMandatory { get; set; }
        public string? Validation { get; set; }
        public string? FieldType { get; set; }
        public List<PaymentInfo>? PaymentInfo { get; set; }
    }

    public class PaymentInfo
    {
        public string? Field { get; set; }
        public string? Description { get; set; }
    }
}
