using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Customer
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DataContext _context;

        public CustomerRepository(DataContext context)
        {
            _context = context;
        }
        public async Task CreateAsync(CustomerModel customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }
        public async Task<List<CustomerModel>> GetAllAsync()
        {
            return await _context.Customers
                .Include(c => c.User)
                .Include(c => c.Addresses)
                .Include(c => c.Orders)
                .ToListAsync();
        }

        public async Task<CustomerModel?> GetByIdAsync(int id)
        {
            return await _context.Customers
                .Include(c => c.User)
                .Include(c => c.Addresses)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<CustomerModel?> GetByUserIdAsync(string userId)
        {
            return await _context.Customers
                .Include(c => c.User)
                .Include(c => c.Addresses)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

    }
}
