using FastFood.BLL.DTOS;
using FastFood.DAL.Models;

using FastFood.DAL.Repository.Cart;
using FastFood.DAL.Repository.Product;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
namespace FastFood.BLL.Cart
{
    public class SessionCartService: ICartService
    {
        
        
            private readonly IProductRepository _productRepo;
            private readonly IHttpContextAccessor _httpContextAccessor;
            private const string CartKey = "Cart";

            public SessionCartService(IProductRepository productRepo, IHttpContextAccessor httpContextAccessor)
            {
                _productRepo = productRepo;
                _httpContextAccessor = httpContextAccessor;
            }

            private ISession Session => _httpContextAccessor.HttpContext.Session;

            public async Task<CartDTO> GetCartAsync()
            {
                var cartItems = GetCartFromSession();
                var cartDto = new CartDTO();

                foreach (var item in cartItems)
                {
                    var product = await _productRepo.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        // Map từ Model (lấy từ DAL) sang DTO
                        cartDto.Items.Add(new CartItemDTO
                        {
                            ProductId = item.ProductId,
                            ProductName = product.Name,
                            Quantity = item.Quantity,
                            Price = product.Price,
                            Image = product.Image,
                            RestaurantId = product.RestaurantId
                        });
                    }
                }
                cartDto.GrandTotal = cartDto.Items.Sum(item => item.Price * item.Quantity);
                return cartDto;
            }

        public async Task AddItemAsync(int productId)
        {
            var cart = GetCartFromSession();
            var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (cartItem == null)
            {
                var product = await _productRepo.GetByIdAsync(productId);
                if (product != null)
                {
                   
                    cart.Add(new CartItemModel(product));
                }
            }
            else
            {
                cartItem.Quantity++;
            }

            SaveCartToSession(cart);
        }


        public void IncreaseItem(int productId)
            {
                var cart = GetCartFromSession();
                var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);
                if (cartItem != null)
                {
                    cartItem.Quantity++;
                    SaveCartToSession(cart);
                }
            }

            public void DecreaseItem(int productId)
            {
                var cart = GetCartFromSession();
                var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);
                if (cartItem != null)
                {
                    if (cartItem.Quantity > 1)
                    {
                        cartItem.Quantity--;
                    }
                    else
                    {
                        cart.Remove(cartItem);
                    }
                    SaveCartToSession(cart);
                }
            }

            public void RemoveItem(int productId)
            {
                var cart = GetCartFromSession();
                cart.RemoveAll(p => p.ProductId == productId);
                SaveCartToSession(cart);
            }

            // --- Các phương thức helper private để xử lý Session ---
            private List<CartItemModel> GetCartFromSession()
            {
                var jsonCart = Session.GetString(CartKey);
                return jsonCart == null ? new List<CartItemModel>() : JsonSerializer.Deserialize<List<CartItemModel>>(jsonCart);
            }

            private void SaveCartToSession(List<CartItemModel> cart)
            {
                if (cart == null || cart.Count == 0)
                {
                    Session.Remove(CartKey);
                }
                else
                {
                    Session.SetString(CartKey, JsonSerializer.Serialize(cart));
                }
            }
        public List<CartItemModel> GetCartItems()
        {
            if (Session == null) return new List<CartItemModel>(); // Return empty list if no session
            return GetCartFromSession();
        }
        public void ClearCart()
        {
            if (Session == null) return; // Cannot clear if no session
            Session.Remove(CartKey);
        }
        public int GetCartItemCount()
        {
            if (Session == null) return 0; // Return 0 if no session
            return GetCartFromSession().Sum(item => item.Quantity);
        }
    }
    }
