using Microsoft.AspNetCore.Mvc;

namespace TestApi.Controllers
{

[Route("api/[controller]")]
[ApiController]
    public class TestController: ControllerBase
    {
        [HttpGet]
        public IActionResult Hello()
        {
            return Ok("Welcome to connect to me");
        }
    }
}