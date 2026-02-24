using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Customer
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerService(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }
        public async Task CreateCustomerAsync(CustomerDTO dto)
        {
            var customer = new CustomerModel
            {

                UserId = dto.UserId
              
            };

            await _customerRepo.CreateAsync(customer);
        }
        public async Task<List<CustomerDTO>> GetAllAsync()
        {
            var customers = await _customerRepo.GetAllAsync();
            return customers.Select(c => new CustomerDTO
            {
                Id = c.Id,
                FullName = c.User.FullName,
                
               // CountOrder = c.CountOrder,
                Addresses = c.Addresses?.Select(a => new AddressDTO
                {
                    Id = a.Id,
                    ReceiverName = a.ReceiverName,
                    FullAddress = a.FullAddress
                }).ToList(),
                Orders = c.Orders?.Select(o => new OrderSummaryDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount
                }).ToList()
            }).ToList();
        }

        public async Task<CustomerDTO?> GetByIdAsync(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);
            if (customer == null) return null;

            return new CustomerDTO
            {
                Id = customer.Id,
                FullName = customer.User.FullName,
                Email = customer.User.Email,
              //  CountOrder = customer.CountOrder,
                Addresses = customer.Addresses?.Select(a => new AddressDTO
                {
                    Id = a.Id,
                    ReceiverName = a.ReceiverName,
                    FullAddress = a.FullAddress
                }).ToList(),
                Orders = customer.Orders?.Select(o => new OrderSummaryDTO
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount
                }).ToList()
            };
        }
        public async Task<CustomerDTO?> GetByUserIdAsync(string userId)
        {
            var customer = await _customerRepo.GetByUserIdAsync(userId);

            if (customer == null)
                return null;

            return new CustomerDTO
            {
                Id = customer.Id,
                FullName = customer.User?.FullName,

                // Nếu Addresses null hoặc rỗng -> trả về list rỗng
                Addresses = customer.Addresses?
                    .Select(a => new AddressDTO
                    {
                        Id = a.Id,
                        ReceiverName = a.ReceiverName,
                        FullAddress = a.FullAddress
                    })
                    .ToList() ?? new List<AddressDTO>()
            };
        }
    }
}
