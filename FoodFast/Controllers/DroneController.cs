using FastFood.BLL.Drone;
using Microsoft.AspNetCore.Mvc;

namespace FastFood.UI.Controllers
{
    [Route("api/drone")]
    public class DroneController : Controller
    {
        private readonly IDroneService _droneService;

        public DroneController(IDroneService droneService)
        {
            _droneService = droneService;
        }

        [HttpPost("update-location")]
        public async Task<IActionResult> UpdateLocation(int droneId, double lat, double lng)
        {
            await _droneService.UpdateDroneLocationAsync(droneId, lat, lng);
            return Ok();
        }

    }
}
