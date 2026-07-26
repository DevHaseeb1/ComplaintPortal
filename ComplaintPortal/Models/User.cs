using System.ComponentModel.DataAnnotations;

namespace ComplaintPortal.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // "Student" or "Admin"
        public string Role { get; set; } = "Student";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    }
}