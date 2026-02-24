using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Customer;
using FastFood.DAL.Repository.Order;
using FastFood.DAL.Repository.Restaurant;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Admin
{
    public class AdminService : IAdminService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IRestaurantRepository _restaurantRepo;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly ICustomerRepository _customerRepo;
        public AdminService(IOrderRepository orderRepo, IRestaurantRepository restaurantRepo, UserManager<AppUserModel> userManager,ICustomerRepository customerRepo)
        {
            _orderRepo = orderRepo;
            _restaurantRepo = restaurantRepo;
            _userManager = userManager;
            _customerRepo = customerRepo;
        }
        public async Task<RestaurantListDTO?> GetByIdAsync(int id)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(id);
            if (restaurant == null)
                return null;

            return new RestaurantListDTO
            {
                Id = restaurant.RestaurantId,
                Name = restaurant.Name,
                Address = restaurant.Address,
                PhoneNumber=restaurant.Phone,
                UserName = restaurant.User != null ? restaurant.User.UserName : "N/A",
                Email = restaurant.User != null ? restaurant.User.Email : "N/A"
            };
        }
        public async Task<AdminDashboardSummaryDTO> GetSummaryAsync()
        {
            var restaurants = await _restaurantRepo.GetAllAsync();
            var orders = await _orderRepo.GetAllOrdersAsync();
            var users = await _userManager.GetUsersInRoleAsync("User");
            
            DateTime today = DateTime.Today;
            DateTime last7 = today.AddDays(-7);
            DateTime last30 = today.AddDays(-30);

            var dto = new AdminDashboardSummaryDTO
            {
                TotalRestaurants = restaurants.Count(),
                OrdersToday = orders.Count(o => o.OrderDate.Date == today),
                TotalCustomers = users.Count(),
                RevenueToday = orders.Where(o => o.OrderDate.Date == today).Sum(o => o.TotalAmount),
                Revenue7Days = orders.Where(o => o.OrderDate >= last7).Sum(o => o.TotalAmount),
                Revenue30Days = orders.Where(o => o.OrderDate >= last30).Sum(o => o.TotalAmount),

                TopRestaurants = restaurants.Select(r => new RestaurantRevenueDTO
                {
                    RestaurantId = r.RestaurantId,
                    RestaurantName = r.Name,
                    Revenue7Days = orders
                        .Where(o => o.RestaurantId == r.RestaurantId && o.OrderDate >= last7)
                        .Sum(o => o.TotalAmount),
                    Revenue30Days = orders
                        .Where(o => o.RestaurantId == r.RestaurantId && o.OrderDate >= last30)
                        .Sum(o => o.TotalAmount),
                })
                .OrderByDescending(x => x.Revenue7Days)
                .Take(5)
                .ToList()
            }; ; ; ;

            return dto;
        }
        public async Task<IEnumerable<RestaurantListDTO>> GetAllWithUsersAsync()
        {
            var restaurants = await _restaurantRepo.GetAllWithUsersAsync();

            return restaurants.Select(r => new RestaurantListDTO
            {
                Id = r.RestaurantId,
                Name = r.Name,
                Address = r.Address,
                UserName = r.User != null ? r.User.UserName : "N/A",
                Email = r.User != null ? r.User.Email : "N/A"
            });
        }
        public async Task<IEnumerable<CustomerDTO>> GetAllCustomerAsync()
        {
            var customers = await _customerRepo.GetAllAsync();
        
           

            return customers.Select(r => new CustomerDTO
            {
                Id = r.Id,
                UserId = r.UserId,
               UserName = r.User.UserName, 
                Email = r.User.Email,
                FullName = r.User.FullName,
             //   OrderCount = r.OrderCount,
            });
        }
        public async Task<RestaurantRevenueChartDTO?> GetRestaurantRevenueAsync(int restaurantId)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(restaurantId);
            if (restaurant == null)
                return null;

            var orders = await _orderRepo.GetAllOrdersAsync();

            DateTime today = DateTime.Today;
            DateTime last30 = today.AddDays(-29); // tổng 30 ngày

            // Khởi tạo dictionary 30 ngày với doanh thu = 0
            var dateRange = Enumerable.Range(0, 30)
                .Select(i => last30.AddDays(i))
                .ToDictionary(d => d.Date, d => 0m);

            // Lọc đơn của nhà hàng
            var rOrders = orders
                .Where(o => o.RestaurantId == restaurantId && o.OrderDate.Date >= last30)
                .ToList();

            // Cộng doanh thu vào từng ngày
            foreach (var order in rOrders)
            {
                var date = order.OrderDate.Date;
                if (dateRange.ContainsKey(date))
                {
                    dateRange[date] += order.TotalAmount;
                }
            }

            var labels = dateRange.Keys
                .Select(d => d.ToString("dd/MM"))
                .ToList();

            var values = dateRange.Values
                .Select(v => v)
                .ToList();

            return new RestaurantRevenueChartDTO
            {
                RestaurantId = restaurantId,
                RestaurantName = restaurant.Name,
                Labels = labels,
                Values = values
            };
        }
        public async Task<List<RestaurantRevenueChartDTO>> GetAllRestaurantsRevenueAsync()
        {
            var restaurants = await _restaurantRepo.GetAllAsync();
            var orders = await _orderRepo.GetAllOrdersAsync();

            DateTime today = DateTime.Today;
            DateTime last30 = today.AddDays(-29); // 30 ngày tính cả hôm nay

            var result = new List<RestaurantRevenueChartDTO>();

            foreach (var restaurant in restaurants)
            {
                // Khởi tạo dictionary 30 ngày với doanh thu = 0
                var dateRange = Enumerable.Range(0, 30)
                    .Select(i => last30.AddDays(i))
                    .ToDictionary(d => d.Date, d => 0m);

                // Lọc đơn của nhà hàng này
                var restaurantOrders = orders
                    .Where(o => o.RestaurantId == restaurant.RestaurantId && o.OrderDate.Date >= last30)
                    .ToList();

                // Cộng doanh thu vào từng ngày
                foreach (var order in restaurantOrders)
                {
                    var date = order.OrderDate.Date;
                    if (dateRange.ContainsKey(date))
                    {
                        dateRange[date] += order.TotalAmount;
                    }
                }

                var labels = dateRange.Keys
                    .OrderBy(d => d)
                    .Select(d => d.ToString("dd/MM"))
                    .ToList();

                var values = dateRange
                    .OrderBy(kvp => kvp.Key)
                    .Select(kvp => kvp.Value)
                    .ToList();

                result.Add(new RestaurantRevenueChartDTO
                {
                    RestaurantId = restaurant.RestaurantId,
                    RestaurantName = restaurant.Name,
                    Labels = labels,
                    Values = values
                });
            }

            return result;
        }
        public async Task<RestaurantListDTO?> CreateRestaurantAsync(CreateRestaurantDTO dto)
        {
            // 1. Tạo User mới
            var newUser = new AppUserModel
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FullName = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                CreatedDate=DateTime.Now
            };

            var result = await _userManager.CreateAsync(newUser, dto.Password);
            if (!result.Succeeded)
            {
                throw new Exception("Không thể tạo User cho nhà hàng");
            }

            await _userManager.AddToRoleAsync(newUser, "Restaurant");

            // 2. Tạo Restaurant mới
            var restaurant = new RestaurantModel
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone=dto.PhoneNumber,
                Address = dto.Address,
                UserId = newUser.Id
            };

            await _restaurantRepo.AddAsync(restaurant);

            // 3. Trả về DTO hiển thị
            return new RestaurantListDTO
            {
                Id = restaurant.RestaurantId,
                Name = restaurant.Name,
                Address = restaurant.Address,
               PhoneNumber=restaurant.Phone,
                UserName = newUser.UserName,
                Email = newUser.Email
            };
        }

        public async Task<bool> UpdateRestaurantAsync(RestaurantListDTO dto)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(dto.Id);
            if (restaurant == null) return false;

            restaurant.Name = dto.Name;
            restaurant.Address = dto.Address;
            restaurant.User.UserName = dto.UserName;
            restaurant.Phone = dto.PhoneNumber;
            
            await _restaurantRepo.UpdateAsync(restaurant);
            return true;
        }

        public async Task<bool> DeleteRestaurantAsync(int id)
        {
            var restaurant = await _restaurantRepo.GetByIdAsync(id);
            if (restaurant == null) return false;

            await _restaurantRepo.DeleteAsync(restaurant);
            return true;
        }
    };
}

    

