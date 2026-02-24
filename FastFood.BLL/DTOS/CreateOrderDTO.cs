using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class CreateOrderDTO
    {
        public int CustomerId { get; set; }
        public int ShippingAddressId { get; set; }
        public string PaymentMethod { get; set; }
        public string? Note { get; set; }
        public int RestaurantId { get; set; }

      
        

    }
}
