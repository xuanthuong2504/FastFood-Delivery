using FastFood.BLL.Admin;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CustomerController : Controller
    {
        private readonly IAdminService _adminService;
        public CustomerController(IAdminService adminService)
        {
            _adminService = adminService;
        }
        public async Task<IActionResult> Index()
        {
            var customers = await _adminService.GetAllCustomerAsync();
            return View(customers);
        }
    }
}
