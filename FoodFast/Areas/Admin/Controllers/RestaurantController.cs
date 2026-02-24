using FastFood.BLL.Admin;
using FastFood.BLL.DTOS;
using Microsoft.AspNetCore.Mvc;
using System.Security.AccessControl;

namespace FastFood.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class RestaurantController : Controller
    {
        private readonly IAdminService _adminService;

        public RestaurantController(IAdminService adminService) { 
        _adminService = adminService;
        
        }
        public async Task<IActionResult> Index()
        {
            var restaurants = await _adminService.GetAllWithUsersAsync();
            return View(restaurants);
        }
        // GET: Admin/Restaurant/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Restaurant/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRestaurantDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            try
            {
                var restaurant = await _adminService.CreateRestaurantAsync(dto);
                TempData["SuccessMessage"] = "Tạo nhà hàng thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Lỗi khi tạo nhà hàng: {ex.Message}";
                return View(dto);
            }
        }
        // GET: Admin/Restaurant/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var restaurant = await _adminService.GetByIdAsync(id);
            if (restaurant == null)
            {
                return NotFound();
            }

            var dto = new RestaurantListDTO
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Address = restaurant.Address,
               PhoneNumber = restaurant.PhoneNumber,
                UserName = restaurant.UserName,
                Email = restaurant.Email
            };

            return View(dto);
        }

        // POST: Admin/Restaurant/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RestaurantListDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var success = await _adminService.UpdateRestaurantAsync(dto);
            if (!success)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nhà hàng để cập nhật.";
                return View(dto);
            }

            TempData["SuccessMessage"] = "Cập nhật nhà hàng thành công!";
            return RedirectToAction(nameof(Index));
        }
        // POST: Admin/Restaurant/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _adminService.DeleteRestaurantAsync(id);
            if (!success)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nhà hàng để xóa.";
            }
            else
            {
                TempData["SuccessMessage"] = "Xóa nhà hàng thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}   
