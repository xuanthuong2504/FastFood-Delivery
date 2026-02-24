

using FastFood.BLL.Category;
using FastFood.DAL.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FastFood.Repository.Components
{
    public class CategoriesViewComponent : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        // THAY ĐỔI 2: Yêu cầu INTERFACE trong constructor
        public CategoriesViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public IViewComponentResult Invoke()
        {
            // Sử dụng biến đã được đổi tên cho nhất quán
            var categories = _categoryService.GetAlLCategories();
            return View(categories);
        }
    }
}
