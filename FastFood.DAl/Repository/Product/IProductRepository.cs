using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Product
{
    public interface IProductRepository
    {
        Task<List<ProductModel>> GetAllAsync();
        Task<List<ProductModel>> GetByRestaurantAsync(int restaurantId);
        Task<ProductModel?> GetByIdAsync(int id); // Sửa lại tên phương thức cho nhất quán
        Task<List<ProductModel>> GetByCategoryIdAsync(int categoryId); // Sửa lại tên phương thức
        Task<List<CategoryModel>> GetAllCategoriesAsync();
        Task<ProductModel?> GetBySlugAsync(string slug); // Sửa lại tên phương thức
        Task AddAsync(ProductModel product); // Sửa lại tên phương thức
        Task UpdateAsync(ProductModel product); // Sửa lại tên phương thức
        Task DeleteAsync(int id); // Sửa lại tên phương thức
    }
}
