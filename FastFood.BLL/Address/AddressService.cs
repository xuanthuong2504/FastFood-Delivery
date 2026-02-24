using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Address;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Address
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepo;

        public AddressService(IAddressRepository addressRepo)
        {
            _addressRepo = addressRepo;
        }

        public async Task<AddressDTO?> GetAddressByIdAsync(int id)
        {
            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null) return null;

            return new AddressDTO
            {
                Id = address.Id,
                ReceiverName = address.ReceiverName,
                Phonenumber = address.Phonenumber,
                FullAddress = address.FullAddress,
                Location = address.Location,
                IsDefault = address.IsDefault
            };
        }

        public async Task<IEnumerable<AddressDTO>> GetAddressesByCustomerIdAsync(int customerId)
        {
            var addresses = await _addressRepo.GetByCustomerIdAsync(customerId);
            return addresses.Select(a => new AddressDTO
            {
                Id = a.Id,
                ReceiverName = a.ReceiverName,
                Phonenumber = a.Phonenumber,
                FullAddress = a.FullAddress,
                Location = a.Location,
                IsDefault = a.IsDefault
            });
        }

        public async Task CreateAddressAsync(CreateAddressDTO dto)
        {
            var address = new AddressModel
            {
                ReceiverName = dto.ReceiverName,
                Phonenumber = dto.Phonenumber,
                FullAddress = dto.FullAddress,
                Location = dto.Location,
                IsDefault = dto.IsDefault,
                CustomerId = dto.CustomerId,
                Latitude = 10.779430774263254,
                
                Longitude = 106.68425361514342
            };

            await _addressRepo.AddAsync(address);
        }

        public async Task UpdateAddressAsync(UpdateAddressDTO dto)
        {
            var address = await _addressRepo.GetByIdAsync(dto.Id);
            if (address == null) throw new Exception("Address not found");

            address.ReceiverName = dto.ReceiverName;
            address.Phonenumber = dto.Phonenumber;
            address.FullAddress = dto.FullAddress;
            address.Location = dto.Location;
            address.IsDefault = dto.IsDefault;

            await _addressRepo.UpdateAsync(address);
        }

        public async Task DeleteAddressAsync(int id)
        {
            await _addressRepo.DeleteAsync(id);
        }
    }

}
