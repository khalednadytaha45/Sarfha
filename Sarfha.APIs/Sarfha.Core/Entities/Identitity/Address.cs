using System.ComponentModel.DataAnnotations.Schema;

namespace Sarfha.Core.Entities.Identitity
{
    public class Address
    {

        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Street { get; set; }
        //[ForeignKey("User")]
        public string AppUserId { get; set; }
        public AppUser User { get; set; } // navigational Property [one]
    }
}