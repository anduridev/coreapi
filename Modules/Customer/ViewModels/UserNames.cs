using System.ComponentModel.DataAnnotations;

namespace NeoBankContainers.Services.Core.API.Modules.Customer.ViewModels
{
    public class UserNames<T> 
    {
        public T? Id { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Email must have min length of 1 and max Length of 100")]
        public string? Email { get; set; }
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Name must have min length of 1 and max Length of 100")]

        public string? Name { get; set; }
        public int? Recorder { get; set; }
        public bool? IsPersonal { get; set; }
        public string? Reference { get; set; }


    }



}
