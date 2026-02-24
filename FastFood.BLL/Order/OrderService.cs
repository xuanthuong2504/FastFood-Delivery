using FastFood.BLL.Cart;
using FastFood.BLL.Constants;
using FastFood.BLL.Drone;
using FastFood.BLL.DTOS;
using FastFood.BLL.VNPAY;
using FastFood.DAL.Migrations;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Customer;
using FastFood.DAL.Repository.Drone;
using FastFood.DAL.Repository.Order;
using FastFood.DAL.Repository.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Order
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;
        private readonly ICartService _cartService;
        private readonly IVnPayService _vnPayService;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly IOrderNotifier _orderNotifier;
        private readonly IDroneService _droneService;
        private readonly IDroneRepository _droneRepo;
        private readonly ICustomerRepository _customerRepo;
        public OrderService(
             IOrderRepository orderRepo,
             IProductRepository productRepo,
             ICartService cartService,
        IVnPayService vnPayService,
        UserManager<AppUserModel> userManager
            , IOrderNotifier orderNotifier,
        IDroneService droneService, ICustomerRepository customerRepo
        )
             
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _cartService = cartService;
            _vnPayService = vnPayService;
            _userManager = userManager;
            _orderNotifier = orderNotifier;
            _droneService = droneService;
            _customerRepo = customerRepo;
        }
        public decimal CalculateDiscountedPrice(decimal originalPrice, decimal? discount)
        {
            if (discount == null || discount <= 0)
                return originalPrice;

            // Giảm giá theo phần trăm
            return originalPrice * (1 - (discount.Value / 100));
        }
        public async Task<OrderModel?> GetOrderByIdAsync(int id)
        {
            return await _orderRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<OrderModel>> GetOrdersByCustomerIdAsync(int customerId)
        {
            return await _orderRepo.GetOrdersByCustomerIdAsync(customerId);
        }

        // Sửa lại CreateOrderAsync
        public async Task<OrderConfirmationDTO> CreateOrderAsync(CreateOrderDTO dto, HttpContext httpContext)
        {
            var customer = await _customerRepo.GetByIdAsync(dto.CustomerId);
            if (customer == null)
            {
               
                throw new Exception("Lỗi: Không tìm thấy thông tin khách hàng.");
            }
            var user = await _userManager.FindByIdAsync(customer.UserId);
            if (user == null)
            {
                throw new Exception("Lỗi: Không tìm thấy tài khoản người dùng.");
            }
            if (dto.RestaurantId <= 0)
                throw new Exception("RestaurantId không hợp lệ: " + dto.RestaurantId);

            var cartItems = _cartService.GetCartItems();
            if (cartItems == null || !cartItems.Any())
            {
                throw new Exception("Giỏ hàng của bạn đang trống.");
            }

            var order = new OrderModel 
            {
                OrderCode = string.Empty,
                CustomerId = dto.CustomerId,
                RestaurantId = dto.RestaurantId,
                ShippingAddressId = dto.ShippingAddressId,
                Note = dto.Note,
                PaymentMethod = dto.PaymentMethod,
                OrderDate = DateTime.Now,
                Status = "Pending",
                TotalAmount = 0,
                OrderDetails = new List<OrderDetailModel>()
            };

            decimal calculatedTotal = 0;

            foreach (var item in cartItems)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null)
                {
                    throw new Exception($"Sản phẩm với ID {item.ProductId} không còn tồn tại.");
                }
              //  decimal finalPrice = CalculateDiscountedPrice(product.Price, product.Discount);

                var orderDetail = new OrderDetailModel 
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                };
                order.OrderDetails.Add(orderDetail);
               calculatedTotal += (product.Price * item.Quantity);
               //giam gia calculatedTotal += (finalPrice * item.Quantity);
            }

            order.TotalAmount = calculatedTotal;

            
            await _orderRepo.AddAsync(order);

            if (order.OrderId <= 0)
            {
                throw new Exception("Không thể lấy ID đơn hàng sau khi lưu.");
            }
            order.OrderCode = $"HD-{order.OrderId.ToString("D5")}";

            await _orderRepo.UpdateAsync(order);

            _cartService.ClearCart();
           
            await _orderNotifier.NotifyNewOrderAsync(new OrderSummaryDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                CustomerName = user.FullName,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ItemCount = order.OrderDetails.Count
            });
           

            var confirmation = new OrderConfirmationDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                TotalAmount = order.TotalAmount,
                PaymentRedirectUrl = null
            };

            // NẾU LÀ VNPAY: Tạo URL và gán vào DTO
            if (dto.PaymentMethod == PaymentMethodTypes.VNPAY)
            {
                var paymentInfo = new PaymentInformationModel
                {
                    Amount = (double)order.TotalAmount,
                    OrderDescription = $"Thanh toan don hang {order.OrderCode}",
                    Name = user.FullName, // Bạn cần lấy FullName từ user
                    OrderType = "other",
                    OrderCode = order.OrderCode
                };

                // Cập nhật vnp_TxnRef để dùng OrderCode
                // (Bạn cần sửa lại VnPayService để chấp nhận OrderCode thay vì tick)
                // Hoặc sửa VnPayService (dòng 232) thành:
                // pay.AddRequestData("vnp_TxnRef", order.OrderCode); // Quan trọng

                confirmation.PaymentRedirectUrl = _vnPayService.CreatePaymentUrl(paymentInfo, httpContext);
            }

            return confirmation;
        }
        // Thêm phương thức xử lý callback
        public async Task<PaymentResponseModel> ProcessVnpayPayment(IQueryCollection vnpayResponse)
        {
            var response = _vnPayService.PaymentExecute(vnpayResponse);

            if (response.Success && response.VnPayResponseCode == "00")
            {
              
                var order = await _orderRepo.GetByOrderCodeAsync(response.OrderId);
                if (order != null)
                {
                    
                    order.Status = "Processing";
                    await _orderRepo.UpdateAsync(order);
                    
                }
                else
                {
                    
                    response.Success = false;
                }
            }
            
            return response;
        }
        public async Task<List<OrderHistoryDTO>> GetOrderHistoryAsync(int customerId)
        {
            
            var orders = await _orderRepo.GetOrdersByCustomerIdAsync(customerId);

            // Map từ List<OrderModel> sang List<OrderHistoryDTO>
            var orderHistoryDtos = orders.Select(order => new OrderHistoryDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status
            }).ToList();

            return orderHistoryDtos;
        }
        public async Task<List<OrderSummaryDTO>> GetRestaurantOrdersAsync( int restaurantId, string? statusFilter = null)
        {

            var orders = await _orderRepo.GetRestaurantOrdersAsync(restaurantId, statusFilter);

            var dtos = orders.Select(order => new OrderSummaryDTO
            {
                OrderId = order.OrderId,
                OrderCode = order.OrderCode,
                OrderDate = order.OrderDate,
               
                CustomerName = order.Customer?.User.FullName,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ItemCount = order.OrderDetails?.Count ?? 0 ,
                DroneId = order.DroneId
            }).ToList();

          
            return dtos;
        }


        public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatus)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null) return false;

            order.Status = newStatus;

            try
            {
                if (newStatus == "Delivering")
                {
                    var drone = await _droneService.AssignDroneToOrderAsync(order);
                    if (drone == null)
                    {
                        return false; // không có drone khả dụng
                    }
                    // order.Status và DroneId đã được set trong AssignDroneToOrderAsync
                }

                if (newStatus == "Completed")
                {
                    // FIX: reset drone + xoá CurrentOrderId
                    await _droneService.CompleteDeliveryAsync(orderId);
                }

                await _orderRepo.UpdateAsync(order);

                // gửi notification real-time
                await _orderNotifier.NotifyOrderStatusAsync(orderId, order.Status);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
