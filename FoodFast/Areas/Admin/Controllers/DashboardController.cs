using FastFood.BLL.Admin;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly IAdminService _service;

        public DashboardController(IAdminService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var summary = await _service.GetSummaryAsync();

            return View(summary);
        }
        [HttpGet]
        public async Task<IActionResult> GetRestaurantRevenue(int restaurantId)
        {
            var result = await _service.GetRestaurantRevenueAsync(restaurantId);

            if (result == null)
                return NotFound();

            return Json(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllRestaurantsRevenue()
        {
            var result = await _service.GetAllRestaurantsRevenueAsync();
            return Json(result);
        }
    }
}
