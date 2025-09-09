using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TourMgmtAPI.Services;
using TourMgmtAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace TourMgmtAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BusesController : ControllerBase
    {
        private readonly IBusService _busService;
        public BusesController(IBusService busService)
        {
            _busService = busService;
        }

        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bus>>> GetBuses()
        {
            var buses = await _busService.GetBuses();
            return Ok(buses);
        }
        [Authorize(Roles = "Admin,User")]
        [HttpGet("availability/{date}")]
        public async Task<ActionResult<IEnumerable<BusAvailability>>> GetBusesWithAvailability(string date)
        {
            if (!DateOnly.TryParse(date, out var dateOnly))
            {
                return BadRequest("Invalid date format. Use YYYY-MM-DD.");
            }

            var buses = await _busService.GetBusesWithAvailability(dateOnly);
            return Ok(buses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Bus?>> FindBusById(int id)
        {
            var bus =  await _busService.FindBusById(id);
            if(bus == null)
            {
                return NotFound();
            }
            return Ok(bus);
        }
        [HttpGet("name/{name}")]
        public async Task<ActionResult<IEnumerable<Bus>>> FindBusByName(string name)
        {
            var bus = await _busService.FindBusByName(name);
            if (bus == null)
            {
                return NotFound();
            }
            return Ok(bus);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBus(int id, Bus bus)
        {
            if(id != bus.BusId)
            {
                return BadRequest();
            }
            var result = await _busService.UpdateBus(id, bus);
            if(result <= 0)
            {
                return NotFound();
            }
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Bus>> AddBus(Bus bus)
        {
            var result = await _busService.AddBus(bus);
            if(result > 0)
            {
                return CreatedAtAction("FindBusById", new { id = bus.BusId }, bus);
            }
            return Problem("Entity could not be created.");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBus(int id)
        {
            var result = await _busService.DeleteBus(id);
            if(result <= 0)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
