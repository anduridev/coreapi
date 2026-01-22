using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Common.ViewModel
{
    public class CustomerState 
    {
        [StringLength(50, MinimumLength = 1, ErrorMessage = "State must have min length of 1 and max Length of 50")]
        public string? State { get; set; }       
        public string? Modifiedby { get; set; }      
        public string? Remarks { get; set; }     
        public string? CustomerSubStatus { get; set; }
        public string? Metadata { get; set; } 
    }

}




