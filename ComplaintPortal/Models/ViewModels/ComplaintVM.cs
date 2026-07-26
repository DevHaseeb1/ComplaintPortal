using System.ComponentModel.DataAnnotations;

namespace ComplaintPortal.Models.ViewModels
{
    public class ComplaintVM
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;
    }
}