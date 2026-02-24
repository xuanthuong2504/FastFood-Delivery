using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class OrderConfirmationDTO
    {
        public int OrderId { get; set; } 
        public string OrderCode { get; set; } // Mã nghiệp vụ
        public decimal TotalAmount { get; set; }
        public string? PaymentRedirectUrl { get; set; }
    }
}
