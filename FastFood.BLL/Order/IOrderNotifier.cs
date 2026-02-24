using FastFood.BLL.DTOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Order
{
    public interface IOrderNotifier
    {
        Task NotifyOrderStatusAsync(int orderId, string status);
        Task NotifyNewOrderAsync(OrderSummaryDTO order);
        Task NotifyOrderProgressAsync(int orderId, string message);
    }
}

