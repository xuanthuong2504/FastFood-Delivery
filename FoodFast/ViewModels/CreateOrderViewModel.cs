using FastFood.BLL.DTOS;
using System.ComponentModel.DataAnnotations;

namespace FastFood.UI.ViewModels
{
    public class CreateOrderViewModel
    {
        // Các thuộc tính cho form
        public List<CartItemViewModel> CartItems { get; set; } = new();
        public decimal GrandTotal { get; set; }

        // Thông tin người dùng nhập
        
        [Display(Name = "Địa chỉ giao hàng")]
        public int SelectedAddressId { get; set; }  
        public List<AddressViewModel> AvailableAddresses { get; set; } = new();

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán.")]
        [Display(Name = "Phương thức thanh toán")]
        public string SelectedPaymentMethod { get; set; }

        [Display(Name = "Ghi chú (tùy chọn)")]
        public string? Note { get; set; }

        // Thông tin ẩn (Controller gán)
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }
       
    }
}
