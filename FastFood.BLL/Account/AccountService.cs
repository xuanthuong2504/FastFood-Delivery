using FastFood.BLL.Customer;
using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Account
{
    public class AccountService : IAccountService
    {
        private readonly SignInManager<AppUserModel> _signInManager;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly ICustomerService _customerService;

        public AccountService(SignInManager<AppUserModel> signInManager, UserManager<AppUserModel> userManager,ICustomerService customerService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _customerService = customerService;
        }

        public async Task<(bool Success, string Message, string RedirectUrl)> LoginAsync(LoginDTO dto)
        {
            var result = await _signInManager.PasswordSignInAsync(
                 dto.Username, dto.Password, dto.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByNameAsync(dto.Username);

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return (true, "Đăng nhập thành công!", "/Admin/Dashboard");

                if (await _userManager.IsInRoleAsync(user, "Restaurant"))
                    return (true, "Đăng nhập thành công!", "/Restaurant/Dashboard");

                return (true, "Đăng nhập thành công!", "/Home/Index");
            }
            else if (result.IsLockedOut)
            {
                return (false, "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.", "");
            }
            else
            {
                return (false, "Tên đăng nhập hoặc mật khẩu không đúng.", "");
            }
        }
        public async Task<(bool Success, string Message)> RegisterAsync(SignupDTO dto)
        {
            var user = new AppUserModel
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                var customerDto = new CustomerDTO
                {
                    UserId = user.Id
                   
                };

                await _customerService.CreateCustomerAsync(customerDto);
                await _signInManager.SignInAsync(user, isPersistent: false);

                return (true, "Đăng ký thành công");
            }

            string errorMsg = string.Join(", ", result.Errors.Select(e => e.Description));
            return (false, errorMsg);
        }
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
