using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Order
{
    public interface IOrderService
    {
        // Sửa lại kiểu trả về của CreateOrderAsync
        decimal CalculateDiscountedPrice(decimal originalPrice, decimal? discount);
        Task<OrderConfirmationDTO> CreateOrderAsync(CreateOrderDTO dto, HttpContext httpContext);
        Task<List<OrderHistoryDTO>> GetOrderHistoryAsync(int customerId);
        Task<List<OrderSummaryDTO>> GetRestaurantOrdersAsync(int restaurantId,string? statusFilter = null);
    
        Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus);
        // Thêm phương thức xử lý callback
        Task<PaymentResponseModel> ProcessVnpayPayment(IQueryCollection vnpayResponse);
        Task<OrderModel?> GetOrderByIdAsync(int id);
        Task<IEnumerable<OrderModel>> GetOrdersByCustomerIdAsync(int customerId);
    }
}
