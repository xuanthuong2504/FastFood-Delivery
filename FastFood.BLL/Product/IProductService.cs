using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Product
{
    public interface IProductService
    {
        Task<List<ProductDTO>> GetAllProductsAsync();
        Task<ProductDTO> GetProductByIdAsync(int id);
        Task<List<CategoryModel>> GetAllCategoriesAsync();
        Task<List<ProductDTO>> GetProductsByRestaurantAsync(int restaurantId);
        Task<(bool IsSuccess, string Message)> CreateProductAsync(ProductDTO productDto);
        Task<(bool IsSuccess, string Message)> UpdateProductAsync(ProductDTO dto);
        Task<(bool IsSuccess, string Message)> DeleteProductAsync(int id);
    }
}
