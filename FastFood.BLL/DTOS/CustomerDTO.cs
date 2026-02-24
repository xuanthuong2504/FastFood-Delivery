using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public  class CustomerDTO
    {
        public int Id { get; set; }             
        public string UserId { get; set; }
        public string? UserName { get; set; }
         
        public string? FullName { get; set; }
        public string? Email { get; set; }

      //  public int? OrderCount { get; set; }      

        
        public List<AddressDTO>? Addresses { get; set; }
        public List<OrderSummaryDTO>? Orders { get; set; }
    }
}
