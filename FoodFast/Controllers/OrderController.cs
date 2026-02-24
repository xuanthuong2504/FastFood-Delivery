using FastFood.BLL.Address;
using FastFood.BLL.Cart;
using FastFood.BLL.Constants;
using FastFood.BLL.Customer;
using FastFood.BLL.DTOS;
using FastFood.BLL.Order;
using FastFood.DAL.Migrations;
using FastFood.DAL.Repository.Cart;
using FastFood.UI.Hubs;
using FastFood.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace FastFood.UI.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IAddressService _addressService;
        private readonly ICustomerService _customerService;
       
        public OrderController(IOrderService orderService, ICartService cartService, IAddressService addressService,ICustomerService customerService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _addressService=addressService;
            _customerService = customerService;
           
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var customerDTO = await _customerService.GetByUserIdAsync(userId);
            if (customerDTO == null)
            {
                TempData["error"] = "Không tìm thấy thông tin khách hàng.";
                return RedirectToAction("Index", "Home");
            }
            var customerId = customerDTO.Id;
            var addresses = await _addressService.GetAddressesByCustomerIdAsync(customerId);
            
            // 1. Lấy giỏ hàng từ CartService để hiển thị
            var cartDto = await _cartService.GetCartAsync();
            if (cartDto == null || cartDto.Items == null || !cartDto.Items.Any())
            {
                TempData["error"] = "Giỏ hàng của bạn đang trống. Vui lòng thêm sản phẩm trước khi thanh toán.";
                return RedirectToAction("Index", "Cart"); // Chuyển về trang giỏ hàng
            }
            int restaurantId = cartDto.Items.First().RestaurantId;
            // 2. Chuẩn bị ViewModel cho trang Checkout
            var checkoutViewModel = new CreateOrderViewModel // Sử dụng CreateOrderViewModel
            {
                AvailableAddresses = addresses.Select(a => new AddressViewModel
                {
                    Id = a.Id,
                    ReceiverName = a.ReceiverName,
                    FullAddress = a.FullAddress
                }).ToList(),
                // Map từ List<CartItemDTO> sang List<CartItemViewModel>
                CartItems = cartDto.Items.Select(dto => new CartItemViewModel
                {
                    ProductId = dto.ProductId,
                    ProductName = dto.ProductName,
                    Quantity = dto.Quantity,
                    Price = dto.Price,
                    Image = dto.Image,
                   RestaurantId = restaurantId
                }).ToList(),

                GrandTotal = cartDto.GrandTotal,

                // Lấy ID của người dùng đang đăng nhập từ Claims
                CustomerId = customerId,
                RestaurantId = restaurantId
            };

            return View(checkoutViewModel);
        }

        // POST: /Orders/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CreateOrderViewModel viewModel)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Tìm Customer theo UserId
            var customerDto = await _customerService.GetByUserIdAsync(userId);
            if (customerDto == null)
            {
                return RedirectToAction("Login", "Account"); // Nếu chưa có Customer thì yêu cầu đăng nhập lại
            }

            // Gán lại CustomerId vào ViewModel để đảm bảo đúng
            viewModel.CustomerId = customerDto.Id;

            // Kiểm tra xem dữ liệu form có hợp lệ không (dựa trên các [Required]...)
            if (!ModelState.IsValid)
            {
                // Lấy danh sách các lỗi cụ thể
                var errors = ModelState.Values
                                       .SelectMany(v => v.Errors)
                                       .Select(e => e.ErrorMessage)
                                       .ToList();

                // Tạo thông báo lỗi chi tiết hơn (tùy chọn)
                string specificErrors = string.Join("; ", errors);
                TempData["error"] = $"Thông tin không hợp lệ: {specificErrors}. Vui lòng kiểm tra lại.";
               
                // Nếu form không hợp lệ, phải tải lại thông tin giỏ hàng để hiển thị lại trang
                var cartDto = await _cartService.GetCartAsync();
                viewModel.CartItems = cartDto.Items.Select(dto => new CartItemViewModel
                {
                    ProductId = dto.ProductId,
                    ProductName = dto.ProductName,
                    Quantity = dto.Quantity,
                    Price = dto.Price,
                    Image = dto.Image,
                    RestaurantId=dto.RestaurantId
                }).ToList();
                viewModel.GrandTotal = cartDto.GrandTotal;
                return View(viewModel); // Trả về View với các lỗi validation
            }

            try
            {
                // 1. MAP TỪ VIEWMODEL SANG DTO để gửi cho BLL
                var dto = new CreateOrderDTO
                {
                    CustomerId = viewModel.CustomerId, // Lấy từ viewModel đã gán lại ở trên
                    ShippingAddressId = viewModel.SelectedAddressId,
                    RestaurantId = viewModel.RestaurantId,
                    Note = viewModel.Note,
                    PaymentMethod = viewModel.SelectedPaymentMethod

                };

                // 2. GỌI BLL (OrderService) ĐỂ XỬ LÝ TẠO ĐƠN HÀNG
                OrderConfirmationDTO confirmation = await _orderService.CreateOrderAsync(dto, HttpContext);
              
                // 3. XỬ LÝ KẾT QUẢ VÀ CHUYỂN HƯỚNG
                if (dto.PaymentMethod == PaymentMethodTypes.VNPAY)
                {
                    // Nếu là VNPAY, chuyển hướng đến cổng thanh toán
                    if (!string.IsNullOrEmpty(confirmation.PaymentRedirectUrl))
                    {
                        return Redirect(confirmation.PaymentRedirectUrl); 
                    }
                    // Xử lý lỗi nếu không có URL
                    TempData["error"] = "Lỗi khi tạo URL thanh toán VNPAY.";
                    return View(viewModel);
                }
                else // COD
                {
                    TempData["success"] = $"Đặt hàng COD thành công! Mã đơn hàng: {confirmation.OrderCode}";
                    return RedirectToAction("OrderConfirmation", new { id = confirmation.OrderCode });
                }
            }
            catch (Exception ex)
            {
                // Bắt các lỗi có thể xảy ra trong BLL (ví dụ: giỏ hàng trống, sản phẩm hết hàng...)
                TempData["error"] = $"Đã xảy ra lỗi khi đặt hàng: {ex.Message}";
               
                // Tải lại thông tin giỏ hàng và hiển thị lại trang Checkout
                var cartDto = await _cartService.GetCartAsync();
                viewModel.CartItems = cartDto.Items.Select(dto_ => new CartItemViewModel
                {
                    ProductId = dto_.ProductId,
                    ProductName = dto_.ProductName,
                    Quantity = dto_.Quantity,
                    Price = dto_.Price,
                    Image = dto_.Image
                }).ToList();
                viewModel.GrandTotal = cartDto.GrandTotal;
                return View(viewModel);
            }
        }
        [HttpGet]
        public async Task<IActionResult> PaymentCallback()
        {
            var response = await _orderService.ProcessVnpayPayment(Request.Query);

            if (response.Success)
            {
                TempData["success"] = $"Thanh toán đơn hàng {response.OrderId} thành công!";
                return RedirectToAction("OrderConfirmation", new { id = response.OrderId });
            }
            else
            {
                TempData["error"] = $"Thanh toán đơn hàng {response.OrderId} thất bại. Lỗi: {response.VnPayResponseCode}";
                return RedirectToAction("Index", "Cart"); 
            }
        }

        [HttpGet]
        public IActionResult OrderConfirmation(string id)
        {
            ViewBag.OrderCode = id;
            return View(); 
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            // Lấy UserId từ Claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Tìm Customer theo UserId
            var customerDto = await _customerService.GetByUserIdAsync(userId);
            if (customerDto == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy CustomerId thật từ DTO
            var customerId = customerDto.Id;

            // Gọi OrderService với CustomerId
            var orderHistoryDtos = await _orderService.GetOrderHistoryAsync(customerId);

            return View(orderHistoryDtos);
        }
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var viewModel = new OrderDetailViewModel
            {
                OrderId = order.OrderId,
                CustomerName = order.ShippingAddress?.ReceiverName, 
                ShippingAddress = order.ShippingAddress?.FullAddress,
                CustomerPhone = order.ShippingAddress?.Phonenumber,

                OrderDate = order.OrderDate,
                PaymentMethod = order.PaymentMethod,
                Status = order.Status,
                Items = order.OrderDetails.Select(i => new OrderItemViewModel
                {
                    ProductId = i.ProductId,
                    ProductName = i.Product?.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.Price
                }).ToList(),
                GrandTotal = order.OrderDetails.Sum(i => i.Price * i.Quantity)
            };

            return View(viewModel);
        }
    }
}
