using System.ComponentModel.DataAnnotations;
using HelpDeskSystem.Data.Entities;

namespace HelpDeskSystem.Models.ViewModels
{
    public class CreateTicketViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required]
        public Enums.TicketPriority Priority { get; set; }

        public IEnumerable<Category>? Categories { get; set; }
    }

    public class TicketDetailsViewModel
    {
        public Ticket Ticket { get; set; } = null!;
        public string CurrentUserId { get; set; } = string.Empty;
    }

    public class AdminDashboardViewModel
    {
        public int TotalTickets { get; set; }
        public int NewTickets { get; set; }
        public int OpenTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public IEnumerable<Ticket> RecentTickets { get; set; } = new List<Ticket>();
    }
}
