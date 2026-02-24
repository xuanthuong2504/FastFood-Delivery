using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FastFood.DAL.Models
{
        public  class DroneModel
    {
        [Key]
        public int Id { get; set; }
        public string DroneCode { get; set; }
        public string Status { get; set; }      
        public double BatteryLevel { get; set; } 

        // GPS
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int? CurrentOrderId { get; set; }
        public OrderModel CurrentOrder { get; set; }
    }
}
