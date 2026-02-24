using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Restaurant
{
    public interface IRestaurantRepository
    {
        Task<List<RestaurantModel>> GetAllAsync();
        Task<RestaurantModel?> GetByIdAsync(int id);
        Task<IEnumerable<RestaurantModel>> GetAllWithUsersAsync();
        Task AddAsync(RestaurantModel restaurant);
        Task UpdateAsync(RestaurantModel restaurant);
        Task DeleteAsync(RestaurantModel restaurant);
    }
}
