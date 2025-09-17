using System.ComponentModel.DataAnnotations;
namespace CareerSolutionsAPI.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }
        public int UserId { get; set; }
        public string Message { get; set; } = "";
        public DateTime CreatedDate { get; set; }
        public bool IsRead { get; set; }

        public User User { get; set; } = null!;
    }
}
