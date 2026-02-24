using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class RestaurantRevenueDTO
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = "";
        public decimal Revenue7Days { get; set; }
        public decimal Revenue30Days { get; set; }
    }
}
