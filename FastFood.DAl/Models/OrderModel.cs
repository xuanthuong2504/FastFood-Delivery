using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

using System.Threading.Tasks;

namespace FastFood.DAL.Models
{
    [Index(nameof(OrderCode), IsUnique = true)]
    public class OrderModel
    {
		[Key]
        public int OrderId { get; set; }
        [Required]
       
        public string OrderCode { get; set; }
    

        public int CustomerId { get; set; }

        public string PaymentMethod { get; set; }
        [ForeignKey("ShippingAddress")]
        public int ShippingAddressId { get; set; }
        public AddressModel ShippingAddress { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Tổng tiền đơn hàng
        public decimal TotalAmount { get; set; }

        // Trạng thái đơn hàng (Order -> Processing -> Delivery -> Done)
        public string Status { get; set; } = "Pending";


        public string? Note { get; set; }


		public virtual ICollection<OrderDetailModel> OrderDetails { get; set; } = new List<OrderDetailModel>();
        [ForeignKey("Restaurant")]
        public int RestaurantId { get; set; }
        public RestaurantModel Restaurant { get; set; }
        

        [ForeignKey("CustomerId")]
        public CustomerModel Customer { get; set; }
        [ForeignKey("Drone")]
        public int? DroneId { get; set; }   
        public DroneModel Drone { get; set; }

    }
}
