using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FastFood.BLL.DTOS;

namespace FastFood.BLL.Account
{
   public interface IAccountService 
    {
        Task<(bool Success, string Message, string RedirectUrl)> LoginAsync(LoginDTO dto);
        Task<(bool Success, string Message)> RegisterAsync(SignupDTO dto);
        Task LogoutAsync();
    }
}
