using FastFood.BLL.Drone;
using FastFood.BLL.DTOS;
using FastFood.BLL.Order;
using FastFood.DAL.Migrations;
using FastFood.DAL.Models;
using FastFood.UI.Hubs;
using FastFood.UI.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace FastFood.UI.Areas.Restaurant.Controllers
{
    [Area("Restaurant")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IDroneService _droneService;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly IHubContext<OrderHub> _hubContext;
        public OrderController(IOrderService orderService,
                                UserManager<AppUserModel> userManager,
                                IDroneService droneService,
                                IHubContext<OrderHub> hubContext)
        {
            _orderService = orderService;
            _userManager = userManager;
            _droneService = droneService;
            _hubContext = hubContext;
        }
        public async Task<IActionResult> Index(string statusFilter = null)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || user.RestaurantId == null)
                {
                    TempData["error"] = "Không xác định được nhà hàng.";
                    return RedirectToAction("Index", "Home");
                }

                int restaurantId = user.RestaurantId.Value;

                var orderDtos = await _orderService.GetRestaurantOrdersAsync(restaurantId, statusFilter);

                var viewModels = orderDtos.Select(dto => new OrderSummaryViewModel
                {
                    OrderId = dto.OrderId,
                    OrderCode = dto.OrderCode,
                    OrderDate = dto.OrderDate,
                    CustomerName = dto.CustomerName,
                    TotalAmount = dto.TotalAmount,
                    Status = dto.Status,
                    ItemCount = dto.ItemCount,
                    DroneId = dto.DroneId

                }).ToList();

                ViewBag.Statuses = new List<string> { "Pending", "Processing", "Delivering", "Completed", "Cancelled" };
                ViewBag.CurrentFilter = statusFilter;

                return View(viewModels);
            }
            catch (Exception)
            {
                TempData["error"] = "Không thể tải danh sách đơn hàng.";
                return View(new List<OrderSummaryViewModel>());
            }
        }


        // POST: Restaurant/Order/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatusAjax(int orderId, string newStatus)
        {
            if (string.IsNullOrEmpty(newStatus))
                return Json(new { success = false, message = "Trạng thái mới không hợp lệ" });

          
            int? droneId = null;
            double? destLat = null;  // THÊM
            double? destLng = null;  // THÊM

            bool success = await _orderService.UpdateOrderStatusAsync(orderId, newStatus);
            if (success && newStatus == "Delivering")
            {
                var order = await _orderService.GetOrderByIdAsync(orderId);

                if (order != null)
                {
                    // Lấy droneId
                    if (order.DroneId.HasValue)
                    {
                        droneId = order.DroneId.Value;
                        Console.WriteLine($"🔍 Order.DroneId = {droneId}");
                    }

                    // Lấy địa chỉ giao hàng
                    if (order.ShippingAddress?.Latitude != null && order.ShippingAddress?.Longitude != null)
                    {
                        destLat = order.ShippingAddress.Latitude.Value;
                        destLng = order.ShippingAddress.Longitude.Value;
                    }

                    Console.WriteLine($"✅ DroneId: {droneId}, Dest: ({destLat}, {destLng})");

                    // Gửi GPS đầu tiên
                    if (droneId.HasValue)
                    {
                        await _droneService.UpdateDroneLocationAsync(droneId.Value, 10.7769, 106.7009);
                    }
                }
            }
            // FIX: Nếu Completed thì phải reset drone
            if (success && newStatus == "Completed")
            {
                await _droneService.CompleteDeliveryAsync(orderId);
            }

            if (success)
                await _hubContext.Clients.All.SendAsync("ReceiveOrderUpdate", orderId, newStatus);

            return Json(new
            {
                success,
              
                droneId,
                destLat, 
                destLng,
                message = success ? $"Đã cập nhật trạng thái đơn hàng {orderId} thành {newStatus}" : "Cập nhật thất bại"
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteDeliveryAjax(int orderId)
        {
            if (orderId <= 0)
                return Json(new { success = false, message = "OrderId không hợp lệ" });

            bool success = await _droneService.CompleteDeliveryAsync(orderId);

            if (success)
                await _hubContext.Clients.All.SendAsync("ReceiveOrderUpdate", orderId, "Completed");

            return Json(new
            {
                success,
                message = success ? $"Đơn hàng {orderId} đã giao xong." : "Không thể hoàn tất đơn hàng."
            });
        }
       
    }
}