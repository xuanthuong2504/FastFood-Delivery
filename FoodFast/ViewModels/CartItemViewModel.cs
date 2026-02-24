using FastFood.DAL.Models;

namespace FastFood.UI.ViewModels
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public decimal SubTotal => Quantity * Price;
        public int RestaurantId { get; set; }
    }
}
