using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class JsonViewModel
    {
        public Guid? Id { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must have min length of 1 and max Length of 100")]
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? IsoTwo { get; set; }
        public string? Image { get; set; }
        public int? Recorder { get; set; }
        public string? Remarks { get; set; }
        public List<StateDetail>? States { get; set; }
        public List<JsonDetails>? Details { get; set; }
        public bool? IsMandatory { get; set; }
    }

    public class JsonDetails
    {
        public Guid? Id { get; set; }
        public Guid? ParentId { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
    }
    public class PaymentLinkJson
    {
        public string? label { get; set; }
        public string? key { get; set; }
        public string? value { get; set; }
        public string? isMandatory { get; set; }
        public string? validation { get; set; }
        public string? fieldType { get; set; }
        public string? url { get; set; }
    }
    public class StateDetail
    {
        public string? Name { get; set; }
    }

    public class AddressDto
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int? Recorder { get; set; }
    }
}
