using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Restaurant
{
    public class RestaurantRepository : IRestaurantRepository
    {
        private readonly DataContext _context;

        public RestaurantRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<RestaurantModel>> GetAllAsync()
        {
            return await _context.Restaurants.ToListAsync();
        }

        public async Task<RestaurantModel?> GetByIdAsync(int id)
        {
            return await _context.Restaurants.Include(r=>r.User).FirstOrDefaultAsync(r => r.RestaurantId == id);
        }
        public async Task<IEnumerable<RestaurantModel>> GetAllWithUsersAsync()
        {
            return await _context.Restaurants
                .Include(r => r.User)
                .ToListAsync();
        }
        public async Task AddAsync(RestaurantModel restaurant)
        {
            await _context.Restaurants.AddAsync(restaurant);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(RestaurantModel restaurant)
        {
            _context.Restaurants.Update(restaurant);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(RestaurantModel restaurant)
        {
            _context.Restaurants.Remove(restaurant);
            await _context.SaveChangesAsync();
        }
    }
}
