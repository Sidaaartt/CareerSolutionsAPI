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

            var user = _context.Users

                .FirstOrDefault(u => (u.Username == request.UsernameOrEmail || u.Email == request.UsernameOrEmail));

            if (user == null)

                return Unauthorized("User not found");

            if (user.Password != request.Password)

                return Unauthorized("Invalid password");

            // return role so frontend knows where to redirect

            return Ok(new

            {

                Token = "dummy-token",

                UserId = user.UserId,

                Username = user.Username,

                Role = user.Role

            });

        }

    }

    public class LoginRequest

    {

        public string UsernameOrEmail { get; set; }

        public string Password { get; set; }

    }

}

