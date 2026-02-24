using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class CreateAddressDTO
    {
      
        public string ReceiverName { get; set; }

        public string Phonenumber { get; set; }

       
        public string FullAddress { get; set; }

        public string Location { get; set; } 

        public bool IsDefault { get; set; } = false;

        public int CustomerId { get; set; }
    }
}
