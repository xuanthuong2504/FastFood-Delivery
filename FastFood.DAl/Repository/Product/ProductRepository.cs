using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace FastFood.DAL.Repository.Product
{
    public class ProductRepository :IProductRepository
    {
        private readonly DataContext _context;

        public ProductRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<ProductModel>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category) // Nếu có navigation property
                .ToListAsync();
        }
        public async Task<List<ProductModel>> GetByRestaurantAsync(int restaurantId)
        {
            return await _context.Products
                .Where(p => p.RestaurantId == restaurantId)
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
        }
        // Lấy sản phẩm theo ID
        public async Task<ProductModel?> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<ProductModel>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Products.Where(p => p.CategoryId == categoryId).OrderByDescending(p => p.Id).ToListAsync();
        }
        // Lấy tất cả danh mục
        public async Task<List<CategoryModel>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        public async Task<ProductModel?> GetBySlugAsync(string slug)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Slug == slug);
        }

        public async Task AddAsync(ProductModel product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ProductModel product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}
