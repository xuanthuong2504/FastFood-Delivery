using FastFood.BLL.Account;
using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using FastFood.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var dto = new LoginDTO
            {
                Username = model.Username,
                Password = model.Password,
                RememberMe = model.RememberMe
            };

            var (success, message, redirectUrl) = await _accountService.LoginAsync(dto);

            if (success)
            {
                TempData["success"] = message;
                return Redirect(redirectUrl);
            }
            else
            {
                ModelState.AddModelError("", message);
                return View(model);
            }
        }
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = new SignupDTO
                {
                    Username = model.Username,
                    Email = model.Email,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber,
                    Password = model.Password
                };

                var (success, message) = await _accountService.RegisterAsync(dto);

                if (success)

                    return RedirectToAction("Login");

                ModelState.AddModelError("", message);
            }

            return View(model);
        }
        [HttpGet]
      
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();

            TempData["success"] = "Đăng xuất thành công!";
            return RedirectToAction("Index", "Home");
        }
    }
}
