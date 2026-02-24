using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class DashboardSummaryDTO
    {
        public int OrdersToday { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal Revenue7Days { get; set; }
        public decimal Revenue30Days { get; set; }

    }
}
