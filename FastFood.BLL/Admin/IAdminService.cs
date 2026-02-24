using FastFood.BLL.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Admin
{
    public interface IAdminService
    {
        Task<AdminDashboardSummaryDTO> GetSummaryAsync();
        Task<IEnumerable<RestaurantListDTO>> GetAllWithUsersAsync();
        Task<RestaurantRevenueChartDTO?> GetRestaurantRevenueAsync(int restaurantId);
        Task<List<RestaurantRevenueChartDTO>> GetAllRestaurantsRevenueAsync();
        Task<IEnumerable<CustomerDTO>> GetAllCustomerAsync();
        Task<RestaurantListDTO?> CreateRestaurantAsync(CreateRestaurantDTO dto);
        Task<bool> UpdateRestaurantAsync(RestaurantListDTO dto);
        Task<bool> DeleteRestaurantAsync(int id);
        Task<RestaurantListDTO?> GetByIdAsync(int id);

    }
}
