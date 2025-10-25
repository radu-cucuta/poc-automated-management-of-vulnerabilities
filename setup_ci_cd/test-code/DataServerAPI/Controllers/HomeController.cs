using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DataServerAPI.Controllers
{
    public class HomeController: Controller
    {
        [Authorize]
        [HttpGet("data")]
        public IActionResult Index()
        {
            string id = HttpContext.User.FindFirstValue("id");
            string email = HttpContext.User.FindFirstValue(ClaimTypes.Email);
            string nume = HttpContext.User.FindFirstValue(ClaimTypes.Name);

            
            return Ok();
        }
    }
}
