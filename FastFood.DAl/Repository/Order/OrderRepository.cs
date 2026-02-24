using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Order
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DataContext _context;

        public OrderRepository(DataContext context)
        {
            _context = context;
        }

        public async Task AddAsync(OrderModel order)
        {
            // EF Core sẽ tự động thêm cả các OrderDetails liên quan
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            // Sau khi SaveChanges, đối tượng 'order' sẽ được cập nhật 'OrderId' (int) mới nhất
        }

        public async Task UpdateAsync(OrderModel order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<OrderModel>> GetAllOrdersAsync()
        {
            return await _context.Orders.ToListAsync();
        }
        public async Task<OrderModel?> GetByIdAsync(int id)
        {
            // Khi lấy 1 đơn hàng, luôn kèm theo chi tiết của nó
            return await _context.Orders
                                 .Include(o => o.OrderDetails)
                                 .ThenInclude(od => od.Product)
                                 .Include(o => o.ShippingAddress)// Kèm cả thông tin sản phẩm
                                 .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task<OrderModel?> GetByOrderCodeAsync(string orderCode)
        {
            return await _context.Orders
                                 .Include(o => o.OrderDetails)
                                 .ThenInclude(od => od.Product)
                                 .FirstOrDefaultAsync(o => o.OrderCode == orderCode);
        }

        public async Task<IEnumerable<OrderModel>> GetOrdersByCustomerIdAsync(int customerId)
        {
            // Lấy lịch sử đơn hàng, sắp xếp mới nhất lên đầu
            return await _context.Orders
                                 .Where(o => o.CustomerId == customerId)
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }
        public async Task<IEnumerable<OrderModel>> GetRestaurantOrdersAsync(int restaurantId, string? statusFilter = null)
        {
            var query = _context.Orders
                                .Include(o => o.Customer)
                                .ThenInclude(c => c.User)
                                .Include(o => o.OrderDetails)
                                .Where(o => o.RestaurantId == restaurantId);  
            if (!string.IsNullOrEmpty(statusFilter))
                query = query.Where(o => o.Status == statusFilter);

            return await query.OrderByDescending(o => o.OrderDate).ToListAsync();
        }
        public async Task<int> CountAsync(Expression<Func<OrderModel, bool>> predicate)
        {
            return await _context.Orders.Where(predicate).CountAsync();
        }

        public async Task<decimal> SumAsync(Expression<Func<OrderModel, bool>> predicate)
        {
            return await _context.Orders
                .Where(predicate)
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;
        }
        public async Task<int> GetOrderCountAsync(int customerId)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .CountAsync();
        }
    }
}
