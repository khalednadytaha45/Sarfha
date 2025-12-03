using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sarfha.Core.Entities.OrderAggregate
{
    public class Address
    {
        public Address() { }
        public Address(string fName, string lName, string country, string city, string street)
        {
            FName = fName;
            LName = lName;
            Country = country;
            City = city;
            Street = street;
        }

        public string FName { get; set; }
        public string LName { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Street { get; set; }


    }
}
