using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public  class OrderHistoryDTO
    {
        public int OrderId { get; set; } // ID nội bộ (có thể dùng để link đến chi tiết)
        public string OrderCode { get; set; } // Mã nghiệp vụ (hiển thị)
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        // Có thể thêm các trường khác nếu cần, ví dụ: tên nhà hàng
    }
}
