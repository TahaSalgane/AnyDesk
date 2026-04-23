using HelpDeskSystem.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDeskSystem.Data.Entities
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; } = TicketPriority.Normal;
        public TicketStatus Status { get; set; } = TicketStatus.New;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; } = null!;

        [Required]
        public string ClientId { get; set; } = string.Empty;
        [ForeignKey("ClientId")]
        public virtual ApplicationUser Client { get; set; } = null!;

        public string? AgentId { get; set; }
        [ForeignKey("AgentId")]
        public virtual ApplicationUser? Agent { get; set; }

        public virtual ICollection<TicketMessage> Messages { get; set; } = new List<TicketMessage>();
    }
}
