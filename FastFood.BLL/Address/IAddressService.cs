using FastFood.BLL.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Address
{
    public interface IAddressService
    {
        Task<AddressDTO?> GetAddressByIdAsync(int id);
        Task<IEnumerable<AddressDTO>> GetAddressesByCustomerIdAsync(int customerId);
        Task CreateAddressAsync(CreateAddressDTO dto);
        Task UpdateAddressAsync(UpdateAddressDTO dto);
        Task DeleteAddressAsync(int id);
    }
}
