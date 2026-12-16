
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CooperativeManagementSystem.API.Controllers
{
    [Authorize(Policy = "Administration")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            return Ok(new
            {
                Message = "Welcome to the Administration Dashboard.",
                AccessLevel = "Administrator",
                AccessGranted = true
            });
        }
    }
}
