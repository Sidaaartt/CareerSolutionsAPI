using System.ComponentModel.DataAnnotations;

namespace CareerSolutionsAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";

        public Employer? EmployerProfile { get; set; }
        public JobSeeker? JobSeekerProfile { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}