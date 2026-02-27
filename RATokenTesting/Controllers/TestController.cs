using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace RATokenTesting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Public()
        {
                        return Ok("This is a public endpoint.");

        }
        [Authorize]
        [HttpGet("protected")]
        public IActionResult Protected()
        {
            return Ok("This is a protected endpoint. You are authenticated.");
        }

        [Authorize(Roles ="Admin")]
        [HttpGet("admin")]
        public IActionResult Admin()
        {
            return Ok("This is an admin endpoint. You are authenticated and have the Admin role.");
        }
    }
}
