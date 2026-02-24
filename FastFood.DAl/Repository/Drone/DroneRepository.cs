using FastFood.DAL.Data;
using FastFood.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Repository.Drone
{
    public class DroneRepository : IDroneRepository
    {
        private readonly DataContext _context;

        public DroneRepository(DataContext context)
        {
            _context = context;
        }
        public async Task<DroneModel> GetAvailableDroneAsync()
        {
            return await _context.Drones
                .FirstOrDefaultAsync(d => d.Status == "Available" && d.BatteryLevel > 50);
        }

        public async Task<DroneModel> GetByIdAsync(int id)
        {
            return await _context.Drones.FindAsync(id);
        }

        public async Task UpdateAsync(DroneModel drone)
        {
            _context.Drones.Update(drone);
            await _context.SaveChangesAsync();
        }
    }
}
