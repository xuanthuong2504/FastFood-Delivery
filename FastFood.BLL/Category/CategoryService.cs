using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Category;
using FastFood.DAL.Repository.Product;

namespace FastFood.BLL.Category
{
	public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        // Yêu cầu các INTERFACE trong constructor
        public CategoryService(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }
        public IEnumerable<CategoryModel> GetAlLCategories()
        {
            // Gọi phương thức tương ứng từ Repository
            return _categoryRepository.GetAll();
        }
        public async Task<List<ProductDTO>> GetProductsByCategorySlugAsync(string slug)
        {
            var category = await _categoryRepository.GetBySlugAsync(slug);

            if (category == null)
            {
                return new List<ProductDTO>(); // Trả về danh sách rỗng
            }

            var products = await _productRepository.GetByCategoryIdAsync(category.Id);

            // Map từ List<ProductModel> sang List<ProductDTO>
            var productDtos = products.Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Image = p.Image,
                Slug = p.Slug,
                CategoryName = category.Name // Gán tên category
            }).ToList();

            return productDtos;
        }
    }
}
