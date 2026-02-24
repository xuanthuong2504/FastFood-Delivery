using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.DTOS
{
    public class PaymentResponseModel
    {
        public string OrderDescription { get; set; } // [cite: 38]
        public string TransactionId { get; set; } // [cite: 39]
        public string OrderId { get; set; } // [cite: 40]
        public string PaymentMethod { get; set; } // [cite: 41]
        public string PaymentId { get; set; } // [cite: 42]
        public bool Success { get; set; } // [cite: 43]
        public string Token { get; set; } // [cite: 44]
        public string VnPayResponseCode { get; set; } // [cite: 45]
    }
}
