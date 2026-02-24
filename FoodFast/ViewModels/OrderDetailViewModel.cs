namespace FastFood.UI.ViewModels
{
    public class OrderDetailViewModel
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }   // Mã đơn hàng (nếu có)
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }

        // Thông tin khách hàng
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }

        // Địa chỉ giao hàng
        public string ShippingAddress { get; set; }

        // Danh sách sản phẩm trong đơn hàng
        public List<OrderItemViewModel> Items { get; set; } = new List<OrderItemViewModel>();

        // Tổng tiền
        public decimal GrandTotal { get; set; }
    }
}
