using FastFood.BLL.DTOS;
using FastFood.BLL.Order;
using Microsoft.AspNetCore.SignalR;

namespace FastFood.UI.Hubs
{
    public class OrderNotifier : IOrderNotifier
    {
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderNotifier(IHubContext<OrderHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyOrderStatusAsync(int orderId, string status)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveOrderUpdate", orderId, status);
        }
        public async Task NotifyNewOrderAsync(OrderSummaryDTO order)
        {
           
            await _hubContext.Clients.All.SendAsync("ReceiveNewOrder", order);
        }
        public async Task SendDroneLocation(int droneId, double lat, double lng)
        {
            await _hubContext.Clients.All.SendAsync("DroneLocationUpdated", new
            {
                droneId,
                lat,
                lng
            });
        }
        public async Task NotifyOrderProgressAsync(int orderId, string message)
        {
            await _hubContext.Clients.All.SendAsync(
                "ReceiveOrderProgress",
                orderId,
                message
            );
        }
    }
}
