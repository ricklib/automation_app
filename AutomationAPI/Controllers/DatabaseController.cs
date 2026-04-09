using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AutomationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        private readonly AutomationBE.DatabaseService _db;

        public DatabaseController(AutomationBE.DatabaseService db)
        {
            _db = db;
        }

        // GET api/database/time
        [HttpGet("time")]
        public async Task<IActionResult> GetServerTime()
        {
            var time = await _db.GetServerTimeAsync();
            if (time is null)
                return StatusCode(500, new { Error = "No response from database" });

            return Ok(new { ServerTime = time });
        }
    }
}