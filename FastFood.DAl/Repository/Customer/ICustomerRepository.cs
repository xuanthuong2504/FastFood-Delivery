using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Customer
{
    public interface ICustomerRepository
    {
        Task CreateAsync(CustomerModel customer);
        Task<List<CustomerModel>> GetAllAsync();
        Task<CustomerModel?> GetByIdAsync(int id);
        Task<CustomerModel?> GetByUserIdAsync(string userId);
    }
}
