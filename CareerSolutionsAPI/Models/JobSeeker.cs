
using System.ComponentModel.DataAnnotations;
namespace CareerSolutionsAPI.Models
{
    public class JobSeeker
    {
        [Key]
        public int JobSeekerId { get; set; }
        public int UserId { get; set; }   // FK to Userspublic string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Location { get; set; } = "";
        public string KeySkills { get; set; } = "";
        public string ExpertField { get; set; } = "";
        public string Summary { get; set; } = "";
        public string ResumeFilePath { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
        public ICollection<Application>? Applications { get; set; }
    }
}
