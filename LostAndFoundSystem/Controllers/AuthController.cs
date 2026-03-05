using Microsoft.AspNetCore.Mvc;
using LostAndFoundSystem.Models;
using LostAndFoundSystem.Services;

namespace LostAndFoundSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly StorageService _storage;

        public AuthController(StorageService storage)
        {
            _storage = storage;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (_storage.GetUserByUsername(user.Username) != null)
            {
                return BadRequest(new { message = "Username already exists" });
            }

            _storage.SaveUser(user);
            return Ok(new { message = "Registration successful" });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginRequest)
        {
            var user = _storage.GetUserByUsername(loginRequest.Username);
            if (user == null || user.Password != loginRequest.Password)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            // Simple login without JWT for now, returning user info
            return Ok(new { 
                id = user.Id, 
                username = user.Username, 
                fullName = user.FullName 
            });
        }
    }
}
