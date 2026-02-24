using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Models
{
    public class AddressModel
    {
        [Key]
        public int Id { get; set; }
        public string ReceiverName { get; set; }
        public string Phonenumber {  get; set; }
        public string FullAddress { get; set; }
        public string Location { get; set; }
        public bool IsDefault { get; set; } = false;
        public double? Latitude { get; set; } // tọa độ GPS
        public double? Longitude { get; set; }
        // Khóa ngoại tới User
        public int CustomerId { get; set; }
        public CustomerModel Customer { get; set; }
    }
}
