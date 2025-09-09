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
    public class TripsController : ControllerBase
    {
        private readonly ITripService _tripService;
        public TripsController(ITripService tripService)
        {
            _tripService = tripService;
        }
        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Trip>>> GetTrips()
        {
            var trips = await _tripService.GetTrips();
            return Ok(trips);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Trip?>> FindTripById(int id)
        {
            var trip = await _tripService.FindTripById(id);
            if (trip == null)
            {
                return NotFound();
            }
            return Ok(trip);
        }
        [HttpGet("name/{tripName}")]
        public async Task<ActionResult<Trip?>> FindTripByName(string tripName)
        {
            var trip = await _tripService.FindTripByName(tripName);
            if (trip == null)
            {
                return NotFound();
            }
            return Ok(trip);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrip(int id, Trip trip)
        {
            if (id != trip.TripId)
            {
                return BadRequest();
            }
            var result = await _tripService.UpdateTrip(id, trip);
            if (result <= 0)
            {
                return NotFound();
            }
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Trip>> AddTrip(Trip trip)
        {
            var result = await _tripService.AddTrip(trip);
            if (result > 0)
            {
                return CreatedAtAction("FindTripById", new { id = trip.TripId }, trip);
            }
            return Problem("Entity could not be created.");
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrip(int id)
        {
            var result = await _tripService.DeleteTrip(id);
            if (result <= 0)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
