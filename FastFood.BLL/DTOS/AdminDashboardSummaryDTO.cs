using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class AdminDashboardSummaryDTO
    {
        public int TotalRestaurants { get; set; }
        public int TotalCustomers { get; set; }
        public int OrdersToday { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal Revenue7Days { get; set; }
        public decimal Revenue30Days { get; set; }

        
        public List<RestaurantRevenueDTO>? TopRestaurants { get; set; }
        public List<string> ChartLabels { get; set; }  
        public List<decimal> ChartRevenue30Days { get; set; }
    }
}
