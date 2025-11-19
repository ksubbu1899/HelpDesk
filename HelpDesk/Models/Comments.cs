using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models
{
    public class Comments
    {
        public int Id { get; set; }
        [Required]
        public string Text { get; set; }
        public string Author { get; set; }
        public int TicketId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Ticket? Ticket { get; set; }
    }
}