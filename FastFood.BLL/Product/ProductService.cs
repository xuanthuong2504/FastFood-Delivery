using FastFood.BLL.DTOS;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Product;


namespace FastFood.BLL.Product
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductDTO>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? string.Empty,
                Image = p.Image
            }).ToList();
        }
        public async Task<List<ProductDTO>> GetProductsByRestaurantAsync(int restaurantId)
        {
            var products = await _productRepository.GetByRestaurantAsync(restaurantId);
            return products.Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                CategoryId = p.CategoryId,
                CategoryName = p.Category?.Name ?? string.Empty,
                Image = p.Image,
                RestaurantId = p.RestaurantId,
              //  Discount = p.Discount
            }).ToList();
        }
        // Lấy sản phẩm theo ID
        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            // 1. Lấy Product Entity từ Data Access Layer (DAL)
            var product = await _productRepository.GetByIdAsync(id);

            
            if (product == null)
            {
             
                return null;
             
            }

            // 3. Ánh xạ (map) từ Product Entity sang ProductDTO
            var productDto = new ProductDTO
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                RestaurantId = product.RestaurantId,
                CategoryName = product.Category?.Name ?? string.Empty,
              //  Discount=product.Discount,
                Image = product.Image
            };

            return productDto;
        }


        // Lấy tất cả danh mục
        public async Task<List<CategoryModel>> GetAllCategoriesAsync()
        {
            try
            {
                return await _productRepository.GetAllCategoriesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách danh mục: " + ex.Message);
            }
        }
        // Thêm sản phẩm
        public async Task<(bool IsSuccess, string Message)> CreateProductAsync(ProductDTO productDto)
        {
            try
            {
                // Tạo slug từ tên
                productDto.Slug = productDto.Name.Replace(" ", "-");

                // Kiểm tra trùng slug
                var existingProduct = await _productRepository.GetBySlugAsync(productDto.Slug);
                if (existingProduct != null)
                {
                    return (false, "Sản phẩm đã có trong database");
                }
                //Map từ DTO sang Model 
                var productModel = new ProductModel
                {
                    Name = productDto.Name,
                    Description = productDto.Description,
                    Price = productDto.Price,
                    CategoryId = productDto.CategoryId,
                    RestaurantId = productDto.RestaurantId,
                    Slug = productDto.Slug,
                    Image = productDto.Image
                };
                // Gọi DAL để lưu
                await _productRepository.AddAsync(productModel);

                return (true, "Thêm sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi thêm sản phẩm: " + ex.Message);
            }
        }

        public async Task<(bool IsSuccess, string Message)> UpdateProductAsync(ProductDTO dto)
        {
            try
            {
                var existing = await  _productRepository.GetByIdAsync(dto.Id);
                if (existing == null)
                    return (false, "Không tìm thấy sản phẩm để cập nhật");

                existing.Name = dto.Name;
                existing.Description = dto.Description;
                existing.Price = dto.Price;
                existing.CategoryId = dto.CategoryId;
                existing.Image = dto.Image;
                existing.Slug = dto.Name.Replace(" ", "-");
                existing.RestaurantId = dto.RestaurantId;
               // existing.Discount=dto.Discount;
                await _productRepository.UpdateAsync(existing);
                return (true, "Cập nhật sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi khi cập nhật sản phẩm: {ex.Message}");
            }
        }

        // Xóa sản phẩm
        public async Task<(bool IsSuccess, string Message)> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return (false, "Không tìm thấy sản phẩm");
                }



                // Xóa sản phẩm
                await _productRepository.DeleteAsync(id);

                return (true, "Xóa sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi xóa sản phẩm: " + ex.Message);
            }
        }
       
       
    }
}
