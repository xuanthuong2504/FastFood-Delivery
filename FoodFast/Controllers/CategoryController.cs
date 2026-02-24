using FastFood.BLL.Category;
using FastFood.DAL.Repository.Product;
using FastFood.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(string slug = "")
        {
            // 1. Controller gọi BLL và nhận về DTO
            var productDtos = await _categoryService.GetProductsByCategorySlugAsync(slug);

            if (productDtos == null || !productDtos.Any())
            {
                // Có thể chuyển hướng hoặc hiển thị một view "Không tìm thấy sản phẩm"
                return RedirectToAction("Index", "Home");
            }

            // 2. Map từ DTO sang ViewModel (trong trường hợp này chúng có thể giống nhau)
            // Việc map này đảm bảo UI không phụ thuộc vào DTO của BLL
            var productViewModels = productDtos.Select(dto => new ProductViewModel
            {
                Id = dto.Id,
                Name = dto.Name,
                Price = dto.Price,
                Image = dto.Image,
                Slug = dto.Slug,
                CategoryName = dto.CategoryName
            }).ToList();

            // 3. Gửi ViewModel cho View
            return View(productViewModels);
        }
    }
}
