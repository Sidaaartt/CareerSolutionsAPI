using Microsoft.AspNetCore.Mvc;
using CareerSolutionsAPI.Data;
using CareerSolutionsAPI.Models;
using System.Linq;

namespace CareerSolutionsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployerController : ControllerBase
    {
        private readonly CareerDbContext _context;

        public EmployerController(CareerDbContext context)
        {
            _context = context;
        }

        // POST: api/employer/register
        [HttpPost("register")]
        public IActionResult RegisterEmployer([FromBody] EmployerRegisterRequest request)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Username == request.Username || u.Email == request.Email);
            if (existingUser != null)
                return BadRequest("Username or email already exists");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = request.Password,
                Role = "Employer"
            };
            _context.Users.Add(user);
            _context.SaveChanges();

            var employer = new Employer
            {
                UserId = user.UserId,
                CompanyName = request.CompanyName,
                ContactEmail = request.Email
            };
            _context.Employers.Add(employer);
            _context.SaveChanges();

            return Ok(new { Message = "Employer registered successfully", EmployerId = employer.EmployerId });
        }
    }

    public class EmployerRegisterRequest
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string CompanyName { get; set; }
    }
}
