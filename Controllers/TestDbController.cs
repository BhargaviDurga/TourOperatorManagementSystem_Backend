using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourMgmtAPI.Data;

namespace TourMgmtAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestDbController : ControllerBase
    {
        private readonly TourMgmtDbContext _context;
        public TestDbController(TourMgmtDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Get() 
        {
            try
            {
                var busCount = await _context.Buses.CountAsync();
                return Ok($"Number of Buses: {busCount}");
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Db connection failed: {ex.Message}");
            }
        }
    }
}
