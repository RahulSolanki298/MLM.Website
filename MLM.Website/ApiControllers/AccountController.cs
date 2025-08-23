using Microsoft.AspNetCore.Mvc;

namespace MLM.Website.ApiControllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public AccountController() { }

        [HttpGet]
        public IActionResult Index()
        {
            return Ok();
        }
    }
}
