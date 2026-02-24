using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Customer
{
    public interface ICustomerService
    {
         Task CreateCustomerAsync(CustomerDTO dto);
        Task<List<CustomerDTO>> GetAllAsync();
        Task<CustomerDTO> GetByIdAsync(int id);
        Task<CustomerDTO> GetByUserIdAsync(string userId);
    }
}
