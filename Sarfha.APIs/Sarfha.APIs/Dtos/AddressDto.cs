using System.ComponentModel.DataAnnotations;

namespace Sarfha.APIs.Dtos
{
    public class AddressDto
    {
      
        [Required] 
        public string FName { get; set; }
        [Required]
        public string LName { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string Country { get; set; }
        [Required]
        public string Street { get; set; }

    }
}
