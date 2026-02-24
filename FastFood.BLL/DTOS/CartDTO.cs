using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class CartDTO
    {
        public List<CartItemDTO> Items { get; set; } = new();
        public decimal GrandTotal { get; set; }
    }
}
