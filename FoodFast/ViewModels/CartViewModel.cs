namespace FastFood.UI.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemViewModel> CartItems { get; set; } = new();
        public decimal GrandTotal { get; set; }
    }
}
