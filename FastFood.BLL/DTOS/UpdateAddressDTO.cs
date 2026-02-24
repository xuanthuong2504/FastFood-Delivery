using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class UpdateAddressDTO
    {
        public int Id { get; set; }
        public string ReceiverName { get; set; }
        public string Phonenumber { get; set; }
        public string FullAddress { get; set; }
        public string Location { get; set; }
        public bool IsDefault { get; set; }
    }
}
