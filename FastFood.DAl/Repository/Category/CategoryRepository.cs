using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace FastFood.DAL.Repository.Category
{
	public class CategoryRepository : ICategoryRepository
    {
		private readonly DataContext _context;

		public CategoryRepository(DataContext context)
		{
			_context = context;
		}

		public IEnumerable<CategoryModel> GetAll()
		{
			return _context.Categories.ToList();
		}
        public async Task<CategoryModel?> GetBySlugAsync(string slug)
        {
            return await _context.Categories.FirstOrDefaultAsync(c => c.Slug == slug);
        }
    }
}
