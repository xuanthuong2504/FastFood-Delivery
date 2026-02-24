using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Category
{
    public interface ICategoryRepository
    {
        IEnumerable<CategoryModel> GetAll();
        Task<CategoryModel?> GetBySlugAsync(string slug);
    }
}
