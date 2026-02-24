
using Microsoft.AspNetCore.Mvc;

using FastFood.BLL.Cart;
using FastFood.DAL.Data;
using FastFood.DAL.Models;

using FastFood.UI.ViewModels;

namespace FastFood.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Controller gọi BLL và nhận về DTO
            var cartDto = await _cartService.GetCartAsync();

            // 2. Map từ DTO sang ViewModel
            var cartViewModel = new CartViewModel
            {
                GrandTotal = cartDto.GrandTotal,
                CartItems = cartDto.Items.Select(dto => new CartItemViewModel
                {
                    ProductId = dto.ProductId,
                    ProductName = dto.ProductName,
                    Quantity = dto.Quantity,
                    Price = dto.Price,
                    Image = dto.Image
                }).ToList()
            };

            // 3. Gửi ViewModel cho View
            return View(cartViewModel);
        }

        public async Task<IActionResult> Add(int id)
        {
            await _cartService.AddItemAsync(id);
            TempData["success"] = "Đã thêm sản phẩm vào giỏ hàng!";
            // Quay lại trang trước đó
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public IActionResult Decrease(int id)
        {
            _cartService.DecreaseItem(id);
            TempData["success"] = "Đã cập nhật giỏ hàng!";
            return RedirectToAction("Index");
        }

        public IActionResult Increase(int id)
        {
            _cartService.IncreaseItem(id);
            TempData["success"] = "Đã cập nhật giỏ hàng!";
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            _cartService.RemoveItem(id);
            TempData["success"] = "Đã xóa sản phẩm khỏi giỏ hàng!";
            return RedirectToAction("Index");
        }
    }
}

