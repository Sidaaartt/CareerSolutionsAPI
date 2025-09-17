using Microsoft.AspNetCore.Mvc;
using CareerSolutionsAPI.Data;
using CareerSolutionsAPI.Models;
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
            var employer = _context.Employers.FirstOrDefault(e => e.EmployerId == request.EmployerId);
            if (employer == null)
                return NotFound("Employer not found");

            var job = new JobPost
            {
                EmployerId = request.EmployerId,
                Title = request.Title,
                Description = request.Description,
                Industry = request.Industry,
                Specialization = request.Specialization,
                Location = request.Location,
                PostedDate = DateTime.UtcNow
            };

            _context.JobPosts.Add(job);
            _context.SaveChanges();

            return Ok(new { Message = "Job posted successfully", JobId = job.JobPostId });
        }

        // GET: api/job/employer/{employerId}
        [HttpGet("employer/{employerId}")]
        public IActionResult GetJobsByEmployer(int employerId)
        {
            var jobs = _context.JobPosts
                .Where(j => j.EmployerId == employerId)
                .Select(j => new
                {
                    j.JobPostId,
                    j.Title,
                    j.Description,
                    j.Industry,
                    j.Specialization,
                    j.Location,
                    j.PostedDate
                })
                .ToList();

            return Ok(jobs);
        }

        // PUT: api/job/update/{id}
        [HttpPut("update/{id}")]
        public IActionResult UpdateJob(int id, [FromBody] JobPostRequest request)
        {
            var job = _context.JobPosts.FirstOrDefault(j => j.JobPostId == id);
            if (job == null)
                return NotFound("Job not found");

            job.Title = request.Title;
            job.Description = request.Description;
            job.Industry = request.Industry;
            job.Specialization = request.Specialization;
            job.Location = request.Location;
            job.PostedDate = DateTime.UtcNow;

            _context.SaveChanges();

            return Ok(new { Message = "Job updated successfully" });
        }

        // DELETE: api/job/delete/{id}
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteJob(int id)
        {
            var job = _context.JobPosts.FirstOrDefault(j => j.JobPostId == id);
            if (job == null)
                return NotFound("Job not found");

            _context.JobPosts.Remove(job);
            _context.SaveChanges();

            return Ok(new { Message = "Job deleted successfully" });
        }
    }

    public class JobPostRequest
    {
        public int EmployerId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Industry { get; set; }
        public string Specialization { get; set; }
        public string Location { get; set; }
    }
}
