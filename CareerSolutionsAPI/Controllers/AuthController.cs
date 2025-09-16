using Microsoft.AspNetCore.Mvc;
using CareerSolutionsAPI.Data;
using CareerSolutionsAPI.Models;
using System.Linq;

namespace CareerSolutionsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly CareerDbContext _context;

        public AuthController(CareerDbContext context)
        {
            _context = context;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // find user by username and check if they are Employer
            var user = _context.Users
                .FirstOrDefault(u => u.Username == request.Username && u.Role == "Employer");

            if (user == null)
                return Unauthorized("User not found or not an Employer");

            // for now, compare password directly (in real world: hash check)
            if (user.PasswordHash != request.Password)
                return Unauthorized("Invalid password");

            // return dummy token and user id (just so frontend can proceed)
            return Ok(new
            {
                Token = "dummy-token", // placeholder for now
                UserId = user.Id,
                Username = user.Username,
                Role = user.Role
            });
        }
    }

    // request model for login
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
