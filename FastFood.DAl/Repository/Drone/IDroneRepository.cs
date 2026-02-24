using FastFood.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Drone
{
    public interface IDroneRepository
    {
        Task<DroneModel> GetAvailableDroneAsync();
        Task<DroneModel> GetByIdAsync(int id);
        Task UpdateAsync(DroneModel drone);
    }
}
