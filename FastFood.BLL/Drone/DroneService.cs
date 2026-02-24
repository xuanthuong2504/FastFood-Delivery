using FastFood.BLL.Order;
using FastFood.DAL.Models;
using FastFood.DAL.Repository.Drone;
using FastFood.DAL.Repository.Order;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.BLL.Drone
{
    public class DroneService : IDroneService
    {
        private readonly IDroneRepository _droneRepo;
        private readonly IOrderRepository _orderRepo;
        private readonly IDroneNotifier _droneNotifier;
        private readonly IOrderNotifier _orderNotifier;
        private readonly ConcurrentDictionary<int, double> _totalDistance = new();
        private readonly ConcurrentDictionary<int, int> _progressState = new();
        public DroneService(IDroneRepository droneRepo, IOrderRepository orderRepo, IDroneNotifier droneNotifier,IOrderNotifier orderNotifier)
        {
            _droneRepo = droneRepo;
            _orderRepo = orderRepo;
            _droneNotifier = droneNotifier;
            _orderNotifier = orderNotifier;
        }

        // 1. Gán drone cho đơn hàng
        
        public async Task<DroneModel?> AssignDroneToOrderAsync(OrderModel order)
        {
            var drone = await _droneRepo.GetAvailableDroneAsync();
            if (drone == null)
            {
                Console.WriteLine("Không có drone khả dụng.");
                return null;
            }

            drone.Status = "InUse";
            drone.CurrentOrderId = order.OrderId;

            order.DroneId = drone.Id;
            order.Status = "Delivering";

            await _droneRepo.UpdateAsync(drone);
            await _orderRepo.UpdateAsync(order);

            Console.WriteLine($"Đã gán drone {drone.DroneCode} cho đơn hàng {order.OrderCode}");

            return drone;
        }

        


        // 2. Cập nhật vị trí drone (GPS)
        public async Task UpdateDroneLocationAsync(int droneId, double lat, double lng)
        {
            var drone = await _droneRepo.GetByIdAsync(droneId);
            if (drone == null) throw new Exception("Drone không tồn tại!");

            drone.Latitude = lat;
            drone.Longitude = lng;

            await _droneRepo.UpdateAsync(drone);
            await _droneNotifier.BroadcastLocationAsync(drone.Id, lat, lng);
            if (!drone.CurrentOrderId.HasValue) return;
            var orderId = drone.CurrentOrderId.Value;
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order?.ShippingAddress?.Latitude is null || order.ShippingAddress.Longitude is null) return;
            var destLat = order.ShippingAddress.Latitude.Value;
            var destLng = order.ShippingAddress.Longitude.Value;
            double remaining = CalculateDistance(lat, lng, destLat, destLng);
            if (!_totalDistance.TryGetValue(orderId, out var total) || total <= 0)
            {
                _totalDistance[orderId] = remaining;
                _progressState[orderId] = 0;
                total = remaining;
            }
            double traveled = Math.Max(0, total - remaining);
            double percent = total <= 0 ? 0 : (traveled / total) * 100.0;

            Console.WriteLine($"Drone {drone.DroneCode} tiến độ: {percent:F1}% (còn {remaining:F3} km)");

            // Thông báo 1/3
            if (_progressState.GetValueOrDefault(orderId) < 1 && percent >= 33.0)
            {
                _progressState[orderId] = 1;
                await _droneNotifier.BroadcastProgressAsync(orderId, 33);
                Console.WriteLine($"📣 Drone {drone.DroneCode} đã bay 1/3 quãng đường.");
            }

            // Thông báo 2/3
            if (_progressState.GetValueOrDefault(orderId) < 2 && percent >= 66.0)
            {
                _progressState[orderId] = 2;
                await _droneNotifier.BroadcastProgressAsync(orderId, 66);
                Console.WriteLine($"📣 Drone {drone.DroneCode} đã bay 2/3 quãng đường.");
            }

            // Đến nơi
            if (remaining <= 0.05 && order.Status == "Delivering")
            {
                _progressState[orderId] = 3;
                order.Status = "Drone Arrived";
                await _orderRepo.UpdateAsync(order);

                await _orderNotifier.NotifyOrderStatusAsync(order.OrderId, "Drone Arrived");
                Console.WriteLine($"📣 Drone {drone.DroneCode} đã đến đích.");
            }

        }

        // 3. Hoàn tất giao hàng
        public async Task<bool> CompleteDeliveryAsync(int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null || order.DroneId == null) return false;

            // Lưu lại droneId trước khi bị xóa
            int droneId = order.DroneId.Value;

            // 1. Reset drone trước
            var drone = await _droneRepo.GetByIdAsync(droneId);
            if (drone != null)
            {
                drone.Status = "Available";
                drone.CurrentOrderId = null;
                drone.Latitude = 10.762622;
                drone.Longitude = 106.682231;
                await _droneRepo.UpdateAsync(drone);
            }

            // 2. Reset order
            order.Status = "Completed";
            order.DroneId = null; // đặt null SAU KHI reset drone
            await _orderRepo.UpdateAsync(order);
            // Dọn dẹp dictionary
            _totalDistance.TryRemove(orderId, out _);
            _progressState.TryRemove(orderId, out _);
            return true;
        }

        // Hàm tính khoảng cách Haversine
        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; 
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);

            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; // khoảng cách km
        }

        private double ToRadians(double deg) => deg * (Math.PI / 180);
    }

}
