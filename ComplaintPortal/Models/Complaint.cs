using System.ComponentModel.DataAnnotations;

namespace ComplaintPortal.Models
{
    public class Complaint
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        // "Academic", "Admin", "Facility", "Other"
        [Required]
        public string Category { get; set; } = string.Empty;

        // "Pending", "In Progress", "Resolved", "Rejected"
        public string Status { get; set; } = "Pending";

        public string? AdminResponse { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}