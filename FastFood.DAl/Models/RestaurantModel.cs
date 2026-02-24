using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Models
{
    public class RestaurantModel
    {
        [Key]
        public int RestaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<ProductModel> Products { get; set; } = new List<ProductModel>();
        public ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();
        [ForeignKey("User")]
        public string UserId { get; set; }
        public AppUserModel User { get; set; }
    }
}
