using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyLiveProject_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Test1Controller : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Test1 endpoint is working!");
        }
        [Http[getbyid]
        public IActionResult Get()
        {
            return Ok("Test1 endpoint is working!");
        }
    }
}
