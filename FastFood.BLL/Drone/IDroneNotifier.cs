using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Drone
{
    public interface IDroneNotifier
    {
        Task BroadcastLocationAsync(int droneId, double lat, double lng);
        Task NotifyDroneArrivedAsync(int orderId);
        Task NotifyDeliveredAsync(int orderId);
        Task BroadcastProgressAsync(int orderId, int percent);
    }
}
