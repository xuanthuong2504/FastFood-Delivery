using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Category
{
    public interface ICategoryService
    {
        Task<List<ProductDTO>> GetProductsByCategorySlugAsync(string slug);
        IEnumerable<CategoryModel> GetAlLCategories();
    }
}
