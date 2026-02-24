using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FastFood.BLL.DTOS;
using FastFood.DAL.Models;


namespace FastFood.BLL.Cart
{
    public interface ICartService
    {
        Task<CartDTO> GetCartAsync();
        Task AddItemAsync(int productId);
        void IncreaseItem(int productId);
        void DecreaseItem(int productId);
        void RemoveItem(int productId);
        List<CartItemModel> GetCartItems();
        void ClearCart();
    }
}
