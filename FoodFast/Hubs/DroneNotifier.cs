using FastFood.UI.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Drone
{
    public class DroneNotifier : IDroneNotifier
    {
        private readonly IHubContext<OrderHub> _hubContext;

        public DroneNotifier(IHubContext<OrderHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task BroadcastLocationAsync(int droneId, double lat, double lng)
        {
            await _hubContext.Clients.All.SendAsync("DroneLocationUpdated", new
            {
                droneId = droneId,
                lat = lat,
                lng = lng
            });
        }
        public async Task NotifyDroneArrivedAsync(int orderId)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveOrderUpdate", orderId, "Drone Arrived");
        }

        // 3) Drone giao thành công → cập nhật đơn
        public async Task NotifyDeliveredAsync(int orderId)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveOrderUpdate", orderId, "Delivered");
        }
        public async Task BroadcastProgressAsync(int orderId, int percent)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveDroneProgress", orderId, percent);
        }
    }

}
