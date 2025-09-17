using System.ComponentModel.DataAnnotations;
namespace CareerSolutionsAPI.Models
{
    public class RecommendedJob
    {
        [Key]
        public int RecommendedJobId { get; set; }
        public int JobSeekerId { get; set; }
        public int JobPostId { get; set; }
        public string JobTitle { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string Location { get; set; } = "";
        public string Industry { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime PostedDate { get; set; }

        public JobSeeker JobSeeker { get; set; } = null!;
        public JobPost JobPost { get; set; } = null!;
    }
}
