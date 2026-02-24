using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Models
{
    public class OrderDetailModel
    {
		[Key]
		public int OrderDetailId { get; set; }

		// ID đơn hàng
		public int OrderId { get; set; }

		// ID món ăn
		public int ProductId { get; set; }

		// Số lượng món ăn
		public int Quantity { get; set; }

		// Giá món ăn tại thời điểm đặt hàng
		public decimal Price { get; set; }

		// Tham chiếu đến đơn hàng
		[ForeignKey("OrderId")]
		public virtual OrderModel Order { get; set; }

		// Tham chiếu đến món ăn
		[ForeignKey("ProductId")]
		public virtual ProductModel Product { get; set; }
	}
}
