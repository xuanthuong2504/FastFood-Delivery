using FastFood.BLL.Dashboard;
using FastFood.BLL.DTOS;
using FastFood.DAL.Migrations;
using FastFood.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Areas.Restaurant.Controllers
{
    [Area("Restaurant")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly UserManager<AppUserModel> _userManager;

        public DashboardController(IDashboardService dashboardService, UserManager<AppUserModel> userManager)
        {
            _dashboardService = dashboardService;
            _userManager = userManager;
        
        }
        public async Task<IActionResult> Index(DashboardFilterDTO filter)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            int restaurantId = user.RestaurantId ?? 0;

            var summary = await _dashboardService.GetSummaryAsync(filter, restaurantId);

            return View(summary);

           
        }
    }
}

