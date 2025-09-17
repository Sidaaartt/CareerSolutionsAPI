using System.ComponentModel.DataAnnotations;
namespace CareerSolutionsAPI.Models
{
    public class JobPost
    {
        [Key]
        public int JobPostId { get; set; }
        public int EmployerId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Industry { get; set; } = "";
        public string Specialization { get; set; } = "";
        public string Location { get; set; } = "";
        public DateTime PostedDate { get; set; }

        public Employer Employer { get; set; } = null!;
        public ICollection<Application>? Applications { get; set; }
    }

}
