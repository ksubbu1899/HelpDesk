using Humanizer;
using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Title should not exceed 100 characters")]
        public string Title { get; set; }
        [MaxLength(500, ErrorMessage = "Title should not exceed 500 characters")]
        public string Description { get; set; }
        public string? Status { get; set; } = "Open"; // Open / In Progress / Resolved
        public string? Priority { get; set; } = "Medium"; // Low / Medium / High

        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public ICollection<Comments>? Comments { get; set; }

    }
}
