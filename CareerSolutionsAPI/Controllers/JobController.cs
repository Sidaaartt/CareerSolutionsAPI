using Microsoft.AspNetCore.Mvc;
using CareerSolutionsAPI.Data;
using CareerSolutionsAPI.Models;
using System;
using System.Linq;

namespace CareerSolutionsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobController : ControllerBase
    {
        private readonly CareerDbContext _context;

        public JobController(CareerDbContext context)
        {
            _context = context;
        }

        // POST: api/job/post
        [HttpPost("post")]
        public IActionResult PostJob([FromBody] JobPostRequest request)
        {
            // Check if employer exists
            var employer = _context.Employers.FirstOrDefault(e => e.Id == request.EmployerId);
            if (employer == null)
                return BadRequest("Employer not found");

            // Create new job post
            var job = new JobPost
            {
                EmployerId = request.EmployerId,
                Title = request.Title,
                Description = request.Description,
                Industry = request.Industry,
                Specialization = request.Specialization,
                Location = request.Location,
                PostedDate = DateTime.Now
            };

            _context.JobPosts.Add(job);
            _context.SaveChanges();

            return Ok(new { Message = "Job posted successfully", JobId = job.Id });
        }

        // GET: api/job/employer/{id}
        [HttpGet("employer/{id}")]
        public IActionResult GetJobsByEmployer(int id)
        {
            var jobs = _context.JobPosts
                .Where(j => j.EmployerId == id)
                .Select(j => new
                {
                    j.Id,
                    j.Title,
                    j.Description,
                    j.Industry,
                    j.Specialization,
                    j.Location,
                    j.PostedDate
                })
                .ToList();

            if (jobs.Count == 0)
                return NotFound("No jobs found for this employer");

            return Ok(jobs);
        }
    }

    // request model for posting a job
    public class JobPostRequest
    {
        public int EmployerId { get; set; } // frontend must send this
        public string Title { get; set; }
        public string Description { get; set; }
        public string Industry { get; set; }
        public string Specialization { get; set; }
        public string Location { get; set; }
    }
}
