using FastFood.BLL.DTOS;
using FastFood.DAL.Repository.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IOrderRepository _orderRepo;

        public DashboardService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<DashboardSummaryDTO> GetSummaryAsync(DashboardFilterDTO filter, int restaurantId)
        {
            var orders = await _orderRepo.GetRestaurantOrdersAsync(restaurantId);

            // Lọc theo 7 ngày gần nhất
            if (filter.IsLast7Days)
            {
                orders = orders.Where(o => o.OrderDate >= DateTime.Now.AddDays(-7));
            }

            // Lọc theo tháng
            if (filter.Month.HasValue)
            {
                int year = filter.Year ?? DateTime.Now.Year;
                orders = orders.Where(o => o.OrderDate.Month == filter.Month.Value &&
                                           o.OrderDate.Year == year);
            }

            // Lọc theo khoảng ngày
            if (filter.StartDate.HasValue)
                orders = orders.Where(o => o.OrderDate >= filter.StartDate.Value);

            if (filter.EndDate.HasValue)
                orders = orders.Where(o => o.OrderDate <= filter.EndDate.Value);

            return new DashboardSummaryDTO
            {
                OrdersToday = orders.Count(o => o.OrderDate.Date == DateTime.Today),
                RevenueToday = orders.Where(o => o.OrderDate.Date == DateTime.Today).Sum(o => o.TotalAmount),
                Revenue7Days = orders.Where(o => o.OrderDate >= DateTime.Now.AddDays(-7)).Sum(o => o.TotalAmount),
                Revenue30Days = orders.Where(o => o.OrderDate >= DateTime.Now.AddDays(-30)).Sum(o => o.TotalAmount),
            };
        }
    }
}
