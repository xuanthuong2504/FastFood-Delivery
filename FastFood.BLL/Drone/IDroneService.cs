using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Drone
{
    public interface IDroneService
    {
        Task<DroneModel> AssignDroneToOrderAsync(OrderModel order);
        Task<bool> CompleteDeliveryAsync(int orderid);
        Task UpdateDroneLocationAsync(int droneId, double lat, double lng);
    }
}
