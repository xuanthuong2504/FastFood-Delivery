using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class RestaurantRevenueChartDTO
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; }
        public List<string> Labels { get; set; }
        public List<decimal> Values { get; set; }
        public List<RestaurantDataset> Datasets { get; set; }
    }
}
