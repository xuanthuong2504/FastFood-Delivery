namespace FastFood.UI.ViewModels
{
    public class OrderItemViewModel
    {
        public int ProductId { get; set; }          // ID sản phẩm
        public string ProductName { get; set; }     // Tên sản phẩm

        public int Quantity { get; set; }           // Số lượng
        public decimal UnitPrice { get; set; }      // Giá tại thời điểm đặt
        public decimal Total => UnitPrice * Quantity;
    }
}
