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
    public class TripMastersController : ControllerBase
    {
        private readonly ITripMasterService _tripMasterService;
        public TripMastersController(ITripMasterService tripMasterService)
        {
            _tripMasterService = tripMasterService;
        }
        [Authorize(Roles = "Admin,User")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TripMaster>>> GetTM()
        {
            var tripMasters = await _tripMasterService.GetTM();
            return Ok(tripMasters);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TripMaster?>> FindTMById(int id)
        {
            var tripMaster = await _tripMasterService.FindTMById(id);
            if (tripMaster == null)
            {
                return NotFound();
            }
            return Ok(tripMaster);
        }
        [HttpGet("name/{name}")]
        public async Task<ActionResult<TripMaster?>> FindTripMastersByName(string name)
        {
            var tripMaster = await _tripMasterService.FindTripMastersByName(name);
            if (tripMaster == null)
            {
                return NotFound();
            }
            return Ok(tripMaster);
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTM(int id, TripMaster tripMaster)
        {
            if (id != tripMaster.TripMasterId)
            {
                return BadRequest();
            }

            try
            {
                var result = await _tripMasterService.UpdateTM(id, tripMaster);
                if (result <= 0)
                {
                    return NotFound();
                }
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,User")]
        [HttpPost]
        public async Task<ActionResult<TripMaster>> AddTM(TripMaster tripMaster)
        {
            try
            {
                var result = await _tripMasterService.AddTM(tripMaster);
                if (result > 0)
                {
                    return CreatedAtAction("FindTMById", new { id = tripMaster.TripMasterId }, tripMaster);
                }
                return Problem("Entity could not be created.");
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,User")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTM(int id)
        {
            var result = await _tripMasterService.DeleteTM(id);
            if (result <= 0)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
