using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Order
{
    public interface IOrderRepository
    {
        Task AddAsync(OrderModel order);
        Task UpdateAsync(OrderModel order);
        Task<IEnumerable<OrderModel>> GetAllOrdersAsync();
        Task<OrderModel?> GetByIdAsync(int id);
        Task<OrderModel?> GetByOrderCodeAsync(string orderCode);
        Task<IEnumerable<OrderModel>> GetOrdersByCustomerIdAsync(int customerId);
        Task<IEnumerable<OrderModel>> GetRestaurantOrdersAsync(int restaurantId,string? statusFilter = null);
        Task<int> CountAsync(Expression<Func<OrderModel, bool>> predicate);
        Task<decimal> SumAsync(Expression<Func<OrderModel, bool>> predicate);
        Task<int> GetOrderCountAsync(int customerId);
    }
}
