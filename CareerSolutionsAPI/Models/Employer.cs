using System.ComponentModel.DataAnnotations;
namespace CareerSolutionsAPI.Models
{
    public class Employer
    {
        [Key]
        public int EmployerId { get; set; }
        public int UserId { get; set; }
        public string CompanyName { get; set; } = "";
        public string ContactEmail { get; set; } = "";

        public User User { get; set; } = null!;
        public ICollection<JobPost>? JobPosts { get; set; }
    }
}