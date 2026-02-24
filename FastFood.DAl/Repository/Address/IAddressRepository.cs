using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Address
{
    public interface IAddressRepository
    {
        Task<AddressModel?> GetByIdAsync(int id);
        Task<IEnumerable<AddressModel>> GetByCustomerIdAsync(int customerId);
        Task AddAsync(AddressModel address);
        Task UpdateAsync(AddressModel address);
        Task DeleteAsync(int id);
    }
}
